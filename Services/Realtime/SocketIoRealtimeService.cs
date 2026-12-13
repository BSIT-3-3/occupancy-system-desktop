using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services;
using SocketIOClient;
using SocketIOClient.Common;

namespace OccupancyMonitor.Services.Realtime
{
    public sealed class SocketIoRealtimeService : IRealtimeService
    {
        private const int MaxConnectionAttempts = 6;
        private const int MaxAuthenticationRecoveries = 1;
        private static readonly TimeSpan[] RetryDelays =
        {
            TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4),
            TimeSpan.FromSeconds(8), TimeSpan.FromSeconds(16), TimeSpan.FromSeconds(30)
        };

        private readonly Uri _serverUri;
        private readonly IAuthenticationSession _session;
        private readonly object _sync = new object();
        private readonly SemaphoreSlim _lifecycleGate = new SemaphoreSlim(1, 1);
        private SocketIO _client;
        private CancellationTokenSource _cancellation;
        private Task _connectionTask;
        private SynchronizationContext _uiContext;
        private int _connectionEpoch;
        private int _activeTokenGeneration = -1;
        private int _replacementRequestVersion;
        private bool _replacementWorkerRunning;
        private bool _started;
        private bool _stopping;
        private bool _hasEverConnected;
        private int _authenticationRecoveryAttempts;
        private RealtimeConnectionState _state = RealtimeConnectionState.Disconnected;
        private string _lastConnectionError;
        private bool _disposed;

        public SocketIoRealtimeService(Uri backendBaseUri, IAuthenticationSession session)
        {
            if (backendBaseUri == null) throw new ArgumentNullException("backendBaseUri");
            if (!backendBaseUri.IsAbsoluteUri) throw new ArgumentException("The backend URL must be absolute.", "backendBaseUri");
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _serverUri = backendBaseUri;
            _session.TokenRenewed += Session_TokenRenewed;
            _session.AuthenticationEnded += Session_AuthenticationEnded;
        }

        public RealtimeConnectionState State
        {
            get { lock (_sync) return _state; }
        }

        public bool IsConnected
        {
            get
            {
                lock (_sync) return !_disposed && !_stopping && _client != null && _client.Connected;
            }
        }

        public event EventHandler<RealtimeConnectionStateChangedEventArgs> StateChanged;
        public event EventHandler<RealtimeConnectionRestoredEventArgs> ConnectionRestored;
        public event EventHandler<RealtimeEventReceivedEventArgs<OccupancyChangedData>> OccupancyChanged;
        public event EventHandler<RealtimeEventReceivedEventArgs<AssistanceEventData>> AssistanceCreated;
        public event EventHandler<RealtimeEventReceivedEventArgs<AssistanceEventData>> AssistanceUpdated;
        public event EventHandler<RealtimeEventReceivedEventArgs<DeviceStatusChangedData>> DeviceStatusChanged;
        public event EventHandler<RealtimeEventReceivedEventArgs<NotificationCreatedData>> NotificationCreated;
        public event EventHandler<RealtimeEventReceivedEventArgs<EmergencyBroadcastUpdatedData>> EmergencyBroadcastUpdated;
        public event EventHandler<RealtimeEventReceivedEventArgs<EmergencyLifecycleUpdatedData>> EmergencyLifecycleUpdated;

        public async Task ConnectAsync()
        {
            lock (_sync)
            {
                ThrowIfDisposed();
                if (_stopping) return;
                _uiContext = SynchronizationContext.Current;
                _started = true;
            }
            await _lifecycleGate.WaitAsync().ConfigureAwait(false);
            try
            {
                lock (_sync)
                {
                    if (_disposed || _stopping || (_connectionTask != null && !_connectionTask.IsCompleted)) return;
                }
                await StopCurrentSupervisorAsync().ConfigureAwait(false);
                await StartSupervisorAsync().ConfigureAwait(false);
            }
            finally { _lifecycleGate.Release(); }
        }

        public async Task DisconnectAsync()
        {
            lock (_sync)
            {
                if (_disposed) return;
                _stopping = true;
                _connectionEpoch++;
                CancelSafely(_cancellation);
            }
            await _lifecycleGate.WaitAsync().ConfigureAwait(false);
            try
            {
                await StopCurrentSupervisorAsync().ConfigureAwait(false);
                SetState(RealtimeConnectionState.Disconnected, "Realtime connection stopped.");
            }
            finally { _lifecycleGate.Release(); }
        }

        private async Task StopCurrentSupervisorAsync()
        {
            CancellationTokenSource cancellation;
            SocketIO client;
            Task connectionTask;
            lock (_sync)
            {
                _connectionEpoch++;
                cancellation = _cancellation;
                client = _client;
                connectionTask = _connectionTask;
                _activeTokenGeneration = -1;
                CancelSafely(cancellation);
            }
            if (client != null)
            {
                try { await client.DisconnectAsync().ConfigureAwait(false); }
                catch (Exception error) { Trace.TraceInformation("Realtime disconnect ended with {0}.", error.GetType().Name); }
            }
            if (connectionTask != null)
            {
                try { await connectionTask.ConfigureAwait(false); }
                catch (OperationCanceledException) { }
                catch (Exception error) { Trace.TraceInformation("Realtime shutdown ended with {0}.", error.GetType().Name); }
            }
            lock (_sync)
            {
                if (ReferenceEquals(_cancellation, cancellation)) _cancellation = null;
                if (_connectionTask == connectionTask) _connectionTask = null;
            }
            if (cancellation != null) cancellation.Dispose();
        }

        private async Task StartSupervisorAsync()
        {
            AccessTokenSnapshot snapshot = await _session.GetAccessTokenSnapshotAsync().ConfigureAwait(false);
            lock (_sync)
            {
                if (_disposed || _stopping || !_session.IsActive) return;
                int epoch = ++_connectionEpoch;
                _activeTokenGeneration = snapshot.Generation;
                _cancellation = new CancellationTokenSource();
                CancellationToken cancellationToken = _cancellation.Token;
                _connectionTask = Task.Run(() => RunConnectionLoopAsync(epoch, snapshot, cancellationToken));
            }
        }

        private void Session_TokenRenewed(object sender, EventArgs args)
        {
            RequestReplacement();
        }

        private void RequestReplacement()
        {
            lock (_sync)
            {
                if (_disposed || _stopping || !_started || !_session.IsActive) return;
                _replacementRequestVersion++;
                if (_replacementWorkerRunning) return;
                _replacementWorkerRunning = true;
            }
            _ = ReplaceConnectionAsync();
        }

        private async Task ReplaceConnectionAsync()
        {
            int observedVersion = 0;
            bool cleared = false;
            try
            {
                while (true)
                {
                    lock (_sync) observedVersion = _replacementRequestVersion;
                    await _lifecycleGate.WaitAsync().ConfigureAwait(false);
                    try
                    {
                        AccessTokenSnapshot snapshot = await _session.GetAccessTokenSnapshotAsync().ConfigureAwait(false);
                        bool needsReplacement;
                        lock (_sync)
                        {
                            if (_disposed || _stopping) return;
                            needsReplacement = _connectionTask == null || _connectionTask.IsCompleted ||
                                _activeTokenGeneration != snapshot.Generation;
                        }
                        if (needsReplacement)
                        {
                            await StopCurrentSupervisorAsync().ConfigureAwait(false);
                            int replacementEpoch;
                            lock (_sync) replacementEpoch = _connectionEpoch;
                            SetStateForEpoch(replacementEpoch, RealtimeConnectionState.Reconnecting,
                                "Renewing live connection authentication.");
                            await StartSupervisorAsync().ConfigureAwait(false);
                        }
                    }
                    finally { _lifecycleGate.Release(); }
                    lock (_sync)
                    {
                        if (_disposed || _stopping || observedVersion == _replacementRequestVersion)
                        {
                            _replacementWorkerRunning = false;
                            cleared = true;
                            return;
                        }
                    }
                }
            }
            catch (AuthenticationSessionEndedException) { }
            catch (Exception error)
            {
                Trace.TraceWarning("Realtime connection replacement failed with {0}.", error.GetType().Name);
                int failedEpoch;
                lock (_sync) failedEpoch = _connectionEpoch;
                SetStateForEpoch(failedEpoch, RealtimeConnectionState.Faulted,
                    "Live updates are unavailable.");
            }
            finally
            {
                if (!cleared)
                {
                    bool restart;
                    lock (_sync)
                    {
                        _replacementWorkerRunning = false;
                        restart = !_disposed && !_stopping && _session.IsActive &&
                            observedVersion != _replacementRequestVersion;
                        if (restart) _replacementWorkerRunning = true;
                    }
                    if (restart) _ = ReplaceConnectionAsync();
                }
            }
        }

        private void Session_AuthenticationEnded(object sender, EventArgs args)
        {
            lock (_sync)
            {
                if (_disposed) return;
                _stopping = true;
                _connectionEpoch++;
                CancelSafely(_cancellation);
            }
            _ = DisconnectAfterSessionEndAsync();
        }

        private async Task DisconnectAfterSessionEndAsync()
        {
            try { await DisconnectAsync().ConfigureAwait(false); }
            catch (Exception error)
            {
                Trace.TraceWarning("Realtime session-end cleanup failed with {0}.", error.GetType().Name);
            }
        }

        public void Dispose()
        {
            SocketIO client;
            CancellationTokenSource cancellation;
            Task connectionTask;
            lock (_sync)
            {
                if (_disposed) return;
                _disposed = true;
                _stopping = true;
                _connectionEpoch++;
                client = _client;
                cancellation = _cancellation;
                connectionTask = _connectionTask;
                CancelSafely(cancellation);
            }

            _session.TokenRenewed -= Session_TokenRenewed;
            _session.AuthenticationEnded -= Session_AuthenticationEnded;

            if (client != null)
            {
                try { client.Dispose(); }
                catch (Exception error) { Trace.TraceInformation("Realtime client disposal ended with {0}.", error.GetType().Name); }
            }
            if (cancellation != null)
            {
                if (connectionTask != null && !connectionTask.IsCompleted)
                    connectionTask.ContinueWith(_ => cancellation.Dispose(), TaskScheduler.Default);
                else cancellation.Dispose();
            }
            SetState(RealtimeConnectionState.Disconnected, "Realtime connection disposed.");
        }

        private async Task RunConnectionLoopAsync(int epoch, AccessTokenSnapshot initialToken,
            CancellationToken cancellationToken)
        {
            int attempts = 0;
            bool firstAttempt = true;
            try
            {
                while (IsCurrent(epoch) && !cancellationToken.IsCancellationRequested &&
                    attempts < MaxConnectionAttempts)
                {
                    if (attempts > 0)
                    {
                        SetStateForEpoch(epoch, RealtimeConnectionState.Reconnecting, "Reconnecting to live updates.");
                        await Task.Delay(RetryDelays[Math.Min(attempts - 1, RetryDelays.Length - 1)], cancellationToken).ConfigureAwait(false);
                    }
                    else
                    {
                        SetStateForEpoch(epoch, RealtimeConnectionState.Connecting, "Connecting to live updates.");
                    }
                    AccessTokenSnapshot token = firstAttempt ? initialToken :
                        await _session.GetAccessTokenSnapshotAsync().ConfigureAwait(false);
                    firstAttempt = false;
                    lock (_sync)
                    {
                        if (!IsCurrentLocked(epoch)) return;
                        _activeTokenGeneration = token.Generation;
                    }
                    Trace.TraceInformation("Realtime connection attempt {0} to {1}.",
                        attempts + 1, _serverUri.GetLeftPart(UriPartial.Authority));

                    SocketIO client = CreateClient(token.Token);
                    var disconnected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    client.OnDisconnected += (sender, reason) =>
                    {
                        if (IsCurrent(epoch, client))
                            Trace.TraceInformation("Realtime Socket.IO transport disconnected: {0}.",
                                SafeDiagnostic(reason == null ? "unspecified" : reason.ToString()));
                        disconnected.TrySetResult(true);
                    };
                    client.OnError += (sender, message) =>
                    {
                        lock (_sync)
                        {
                            if (!IsCurrentLocked(epoch) || !ReferenceEquals(_client, client)) return;
                            _lastConnectionError = message;
                        }
                        Trace.TraceWarning("Realtime client reported an error: {0}.", SafeDiagnostic(message));
                    };
                    RegisterEventHandlers(client, epoch);
                    lock (_sync)
                    {
                        if (cancellationToken.IsCancellationRequested || !IsCurrentLocked(epoch))
                        {
                            client.Dispose();
                            return;
                        }
                        _client = client;
                        _lastConnectionError = null;
                    }

                    bool connected = false;
                    string failure = null;
                    try
                    {
                        await client.ConnectAsync().ConfigureAwait(false);
                        connected = client.Connected;
                        if (connected && IsCurrent(epoch, client))
                        {
                            bool wasReconnect;
                            lock (_sync)
                            {
                                if (!IsCurrentLocked(epoch)) return;
                                wasReconnect = _hasEverConnected;
                                _hasEverConnected = true;
                                _authenticationRecoveryAttempts = 0;
                            }
                            SetStateForEpoch(epoch, RealtimeConnectionState.Connected, "Connected to live updates.");
                            Trace.TraceInformation("Realtime Socket.IO connection accepted.");
                            Raise(ConnectionRestored, new RealtimeConnectionRestoredEventArgs(wasReconnect), epoch, client);
                            Task stopTask = Task.Delay(Timeout.Infinite, cancellationToken);
                            await Task.WhenAny(disconnected.Task, stopTask).ConfigureAwait(false);
                            attempts = 0;
                        }
                        else
                        {
                            failure = GetLastConnectionError(epoch);
                        }
                    }
                    catch (Exception error)
                    {
                        failure = GetLastConnectionError(epoch) ?? error.Message;
                        Trace.TraceWarning("Realtime connection attempt failed: {0}.",
                            DescribeException(error));
                    }
                    finally
                    {
                        lock (_sync)
                        {
                            if (ReferenceEquals(_client, client)) _client = null;
                        }
                        try { client.Dispose(); }
                        catch (Exception error) { Trace.TraceInformation("Realtime client cleanup ended with {0}.", error.GetType().Name); }
                    }

                    if (cancellationToken.IsCancellationRequested || !IsCurrent(epoch)) return;
                    if (IsAuthenticationRejection(failure))
                    {
                        AccessTokenSnapshot latest = await _session.GetAccessTokenSnapshotAsync()
                            .ConfigureAwait(false);
                        if (latest.Generation != token.Generation)
                        {
                            RequestReplacement();
                            return;
                        }
                        bool mayRenew;
                        lock (_sync)
                        {
                            if (!IsCurrentLocked(epoch)) return;
                            mayRenew = _authenticationRecoveryAttempts < MaxAuthenticationRecoveries;
                            if (mayRenew) _authenticationRecoveryAttempts++;
                        }
                        if (!mayRenew)
                        {
                            SetStateForEpoch(epoch, RealtimeConnectionState.Stopped,
                                "Live connection authentication was rejected. REST updates remain available.");
                            return;
                        }
                        Trace.TraceWarning("Realtime connection rejected by authentication; checking the shared session.");
                        await _session.RenewAfterUnauthorizedAsync(token.Token).ConfigureAwait(false);
                        RequestReplacement();
                        return;
                    }

                    attempts++;
                    if (connected) SetStateForEpoch(epoch, RealtimeConnectionState.Reconnecting, "The live connection was interrupted.");
                    else Trace.TraceWarning("Realtime connection attempt {0} failed. Details are omitted to protect session data.", attempts);
                }

                if (IsCurrent(epoch) && !cancellationToken.IsCancellationRequested)
                    SetStateForEpoch(epoch, RealtimeConnectionState.Stopped, "Could not reconnect to live updates. REST synchronization remains available.");
            }
            catch (OperationCanceledException)
            {
                // Normal logout or application shutdown.
            }
            catch (AuthenticationSessionEndedException)
            {
                SetStateForEpoch(epoch, RealtimeConnectionState.AuthenticationRequired,
                    "The login session has ended. Sign in again to receive live updates.");
            }
            catch (Exception error)
            {
                Trace.TraceError("Realtime connection supervisor failed with {0}.", error.GetType().Name);
                SetStateForEpoch(epoch, RealtimeConnectionState.Faulted, "Live updates are unavailable.");
            }
        }

        private SocketIO CreateClient(string token)
        {
            return new SocketIO(_serverUri, new SocketIOOptions
            {
                Auth = new Dictionary<string, string> { { "access_token", token } },
                Transport = TransportProtocol.WebSocket,
                Reconnection = false,
                ConnectionTimeout = TimeSpan.FromSeconds(10)
            });
        }

        private void RegisterEventHandlers(SocketIO client, int epoch)
        {
            client.On(RealtimeEventNames.OccupancyChanged, response =>
            {
                try
                {
                    RealtimeEventEnvelope<OccupancyChangedData> envelope = response.GetValue<RealtimeEventEnvelope<OccupancyChangedData>>(0);
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.", RealtimeEventNames.OccupancyChanged);
                    Raise(OccupancyChanged, new RealtimeEventReceivedEventArgs<OccupancyChangedData>(envelope), epoch, client);
                }
                catch (Exception error) { Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.", RealtimeEventNames.OccupancyChanged, error.GetType().Name); }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.AssistanceCreated, response =>
            {
                try
                {
                    RealtimeEventEnvelope<AssistanceEventData> envelope = response.GetValue<RealtimeEventEnvelope<AssistanceEventData>>(0);
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.", RealtimeEventNames.AssistanceCreated);
                    Raise(AssistanceCreated, new RealtimeEventReceivedEventArgs<AssistanceEventData>(envelope), epoch, client);
                }
                catch (Exception error) { Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.", RealtimeEventNames.AssistanceCreated, error.GetType().Name); }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.AssistanceUpdated, response =>
            {
                try
                {
                    RealtimeEventEnvelope<AssistanceEventData> envelope = response.GetValue<RealtimeEventEnvelope<AssistanceEventData>>(0);
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.", RealtimeEventNames.AssistanceUpdated);
                    Raise(AssistanceUpdated, new RealtimeEventReceivedEventArgs<AssistanceEventData>(envelope), epoch, client);
                }
                catch (Exception error) { Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.", RealtimeEventNames.AssistanceUpdated, error.GetType().Name); }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.DeviceStatusChanged, response =>
            {
                try
                {
                    RealtimeEventEnvelope<DeviceStatusChangedData> envelope =
                        response.GetValue<RealtimeEventEnvelope<DeviceStatusChangedData>>(0);
                    if (envelope == null || envelope.data == null ||
                        string.IsNullOrWhiteSpace(envelope.data.device_id))
                        throw new JsonException("Device status event payload is incomplete.");
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.", RealtimeEventNames.DeviceStatusChanged);
                    Raise(DeviceStatusChanged,
                        new RealtimeEventReceivedEventArgs<DeviceStatusChangedData>(envelope), epoch, client);
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.",
                        RealtimeEventNames.DeviceStatusChanged, error.GetType().Name);
                }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.NotificationCreated, response =>
            {
                try
                {
                    RealtimeEventEnvelope<NotificationCreatedData> envelope =
                        response.GetValue<RealtimeEventEnvelope<NotificationCreatedData>>(0);
                    if (envelope == null || envelope.data == null ||
                        envelope.data.notification_id <= 0 ||
                        string.IsNullOrWhiteSpace(envelope.data.notification_type))
                        throw new JsonException("Notification event payload is incomplete.");
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.",
                        RealtimeEventNames.NotificationCreated);
                    Raise(NotificationCreated,
                        new RealtimeEventReceivedEventArgs<NotificationCreatedData>(envelope), epoch, client);
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.",
                        RealtimeEventNames.NotificationCreated, error.GetType().Name);
                }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.EmergencyBroadcastUpdated, response =>
            {
                try
                {
                    RealtimeEventEnvelope<EmergencyBroadcastUpdatedData> envelope =
                        response.GetValue<RealtimeEventEnvelope<EmergencyBroadcastUpdatedData>>(0);
                    EmergencyBroadcastUpdatedData data = envelope == null ? null : envelope.data;
                    if (data == null || data.broadcast_id <= 0 || data.target_id <= 0 ||
                        data.room_id <= 0 || string.IsNullOrWhiteSpace(data.current_status) ||
                        data.delivery_progress == null)
                        throw new JsonException("Emergency broadcast event payload is incomplete.");
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.",
                        RealtimeEventNames.EmergencyBroadcastUpdated);
                    Raise(EmergencyBroadcastUpdated,
                        new RealtimeEventReceivedEventArgs<EmergencyBroadcastUpdatedData>(envelope), epoch, client);
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.",
                        RealtimeEventNames.EmergencyBroadcastUpdated, error.GetType().Name);
                }
                return Task.CompletedTask;
            });
            client.On(RealtimeEventNames.EmergencyLifecycleUpdated, response =>
            {
                try
                {
                    RealtimeEventEnvelope<EmergencyLifecycleUpdatedData> envelope =
                        response.GetValue<RealtimeEventEnvelope<EmergencyLifecycleUpdatedData>>(0);
                    if (envelope?.data == null || envelope.data.broadcast_id <= 0)
                        throw new JsonException("Emergency lifecycle event payload is incomplete.");
                    Raise(EmergencyLifecycleUpdated,
                        new RealtimeEventReceivedEventArgs<EmergencyLifecycleUpdatedData>(envelope), epoch, client);
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.",
                        RealtimeEventNames.EmergencyLifecycleUpdated, error.GetType().Name);
                }
                return Task.CompletedTask;
            });
        }

        private bool IsCurrent(int epoch, SocketIO client = null)
        {
            lock (_sync) return IsCurrentLocked(epoch) &&
                (client == null || ReferenceEquals(_client, client));
        }

        private bool IsCurrentLocked(int epoch)
        {
            return !_disposed && !_stopping && _connectionEpoch == epoch;
        }

        private string GetLastConnectionError(int epoch)
        {
            lock (_sync) return IsCurrentLocked(epoch) ? _lastConnectionError : null;
        }

        private static bool IsAuthenticationRejection(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            string text = message.ToLowerInvariant();
            return text.Contains("connection rejected by server") || text.Contains("unauthor") || text.Contains("forbidden") ||
                text.Contains("invalid token") || text.Contains("expired token") || text.Contains("401") || text.Contains("403");
        }

        private void SetState(RealtimeConnectionState state, string message)
        {
            lock (_sync)
            {
                if (_state == state) return;
                _state = state;
            }
            Raise(StateChanged, new RealtimeConnectionStateChangedEventArgs(state, message));
        }

        private void SetStateForEpoch(int epoch, RealtimeConnectionState state, string message)
        {
            lock (_sync)
            {
                if (!IsCurrentLocked(epoch) || _state == state) return;
                _state = state;
            }
            Raise(StateChanged, new RealtimeConnectionStateChangedEventArgs(state, message), epoch);
        }

        private void Raise<TEventArgs>(EventHandler<TEventArgs> handler, TEventArgs args,
            int epoch = -1, SocketIO client = null) where TEventArgs : EventArgs
        {
            if (handler == null) return;
            if (epoch >= 0 && !IsCurrent(epoch, client)) return;
            SynchronizationContext context;
            lock (_sync) context = _uiContext;
            Action invoke = () =>
            {
                if (epoch >= 0 && !IsCurrent(epoch, client)) return;
                Trace.TraceInformation("Invoking {0} realtime subscriber(s) on synchronization context {1}.",
                    handler.GetInvocationList().Length,
                    context == null ? "none" : context.GetType().Name);
                foreach (EventHandler<TEventArgs> subscriber in handler.GetInvocationList())
                {
                    try { subscriber(this, args); }
                    catch (Exception error) { Trace.TraceError("Realtime event subscriber failed with {0}.", error.GetType().Name); }
                }
            };
            if (context == null) invoke();
            else
            {
                try { context.Post(_ => invoke(), null); }
                catch (Exception error) when (error is InvalidOperationException || error is ObjectDisposedException)
                {
                    Trace.TraceInformation("Realtime UI dispatch ended with {0}.", error.GetType().Name);
                }
            }
        }

        private static string SafeDiagnostic(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return "no detail provided";
            string safe = Regex.Replace(message,
                "[A-Za-z0-9_-]{20,}\\.[A-Za-z0-9_-]{10,}\\.[A-Za-z0-9_-]{20,}",
                "[REDACTED_JWT]");
            safe = Regex.Replace(safe,
                "(?i)(access_token|refresh_token|authorization|device_key|api_key)(\\s*[=:]\\s*|\\\"\\s*:\\s*\\\")[^&\\s,\\\"]+",
                "$1=[REDACTED]");
            return safe.Length > 400 ? safe.Substring(0, 400) : safe;
        }

        private static string DescribeException(Exception error)
        {
            var details = new List<string>();
            for (Exception current = error; current != null && details.Count < 4; current = current.InnerException)
                details.Add(current.GetType().Name + ": " + SafeDiagnostic(current.Message));
            return string.Join(" -> ", details);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(GetType().Name);
        }

        private static void CancelSafely(CancellationTokenSource cancellation)
        {
            if (cancellation == null) return;
            try { cancellation.Cancel(); }
            catch (ObjectDisposedException) { }
        }
    }
}
