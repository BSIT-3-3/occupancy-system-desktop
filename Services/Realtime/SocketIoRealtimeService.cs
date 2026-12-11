using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using OccupancyMonitor.Models.Realtime;
using SocketIOClient;
using SocketIOClient.Common;

namespace OccupancyMonitor.Services.Realtime
{
    public sealed class SocketIoRealtimeService : IRealtimeService
    {
        private const int MaxConnectionAttempts = 6;
        private static readonly TimeSpan[] RetryDelays =
        {
            TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4),
            TimeSpan.FromSeconds(8), TimeSpan.FromSeconds(16), TimeSpan.FromSeconds(30)
        };

        private readonly Uri _serverUri;
        private readonly object _sync = new object();
        private SocketIO _client;
        private CancellationTokenSource _cancellation;
        private Task _connectionTask;
        private SynchronizationContext _uiContext;
        private string _accessToken;
        private DateTimeOffset? _tokenExpiresAt;
        private RealtimeConnectionState _state = RealtimeConnectionState.Disconnected;
        private string _lastConnectionError;
        private bool _disposed;

        public SocketIoRealtimeService(Uri backendBaseUri)
        {
            if (backendBaseUri == null) throw new ArgumentNullException("backendBaseUri");
            if (!backendBaseUri.IsAbsoluteUri) throw new ArgumentException("The backend URL must be absolute.", "backendBaseUri");
            _serverUri = backendBaseUri;
        }

        public RealtimeConnectionState State
        {
            get { lock (_sync) return _state; }
        }

        public bool IsConnected
        {
            get
            {
                lock (_sync) return _client != null && _client.Connected;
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

        public Task ConnectAsync(string accessToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken)) throw new ArgumentException("An access token is required.", "accessToken");

            lock (_sync)
            {
                ThrowIfDisposed();
                if (_connectionTask != null && !_connectionTask.IsCompleted) return Task.CompletedTask;

                _accessToken = accessToken;
                _tokenExpiresAt = ReadTokenExpiration(accessToken);
                _uiContext = SynchronizationContext.Current;
                _cancellation = new CancellationTokenSource();
                var cancellationToken = _cancellation.Token;
                _connectionTask = Task.Run(() => RunConnectionLoopAsync(cancellationToken));
            }

            return Task.CompletedTask;
        }

        public async Task DisconnectAsync()
        {
            CancellationTokenSource cancellation;
            SocketIO client;
            Task connectionTask;
            lock (_sync)
            {
                if (_disposed) return;
                cancellation = _cancellation;
                client = _client;
                connectionTask = _connectionTask;
                if (cancellation != null) cancellation.Cancel();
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
                _accessToken = null;
                _tokenExpiresAt = null;
            }
            if (cancellation != null) cancellation.Dispose();
            SetState(RealtimeConnectionState.Disconnected, "Realtime connection stopped.");
        }

        public void Dispose()
        {
            SocketIO client;
            CancellationTokenSource cancellation;
            lock (_sync)
            {
                if (_disposed) return;
                _disposed = true;
                client = _client;
                cancellation = _cancellation;
                if (cancellation != null) cancellation.Cancel();
                _accessToken = null;
                _tokenExpiresAt = null;
            }

            if (client != null)
            {
                try { client.Dispose(); }
                catch (Exception error) { Trace.TraceInformation("Realtime client disposal ended with {0}.", error.GetType().Name); }
            }
            if (cancellation != null) cancellation.Dispose();
            SetState(RealtimeConnectionState.Disconnected, "Realtime connection disposed.");
        }

        private async Task RunConnectionLoopAsync(CancellationToken cancellationToken)
        {
            int attempts = 0;
            bool hasConnected = false;
            try
            {
                while (!cancellationToken.IsCancellationRequested && attempts < MaxConnectionAttempts)
                {
                    if (!HasUsableToken())
                    {
                        SetState(RealtimeConnectionState.AuthenticationRequired, "The login session has expired. Sign in again to receive live updates.");
                        return;
                    }

                    if (attempts > 0)
                    {
                        SetState(RealtimeConnectionState.Reconnecting, "Reconnecting to live updates.");
                        await Task.Delay(RetryDelays[Math.Min(attempts - 1, RetryDelays.Length - 1)], cancellationToken).ConfigureAwait(false);
                        if (!HasUsableToken())
                        {
                            SetState(RealtimeConnectionState.AuthenticationRequired, "The login session has expired. Sign in again to receive live updates.");
                            return;
                        }
                    }
                    else
                    {
                        SetState(RealtimeConnectionState.Connecting, "Connecting to live updates.");
                    }
                    Trace.TraceInformation("Realtime connection attempt {0} to {1}.",
                        attempts + 1, _serverUri.GetLeftPart(UriPartial.Authority));

                    SocketIO client = CreateClient();
                    var disconnected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                    client.OnDisconnected += (sender, reason) =>
                    {
                        Trace.TraceInformation("Realtime Socket.IO transport disconnected: {0}.",
                            SafeDiagnostic(reason == null ? "unspecified" : reason.ToString()));
                        disconnected.TrySetResult(true);
                    };
                    client.OnError += (sender, message) =>
                    {
                        lock (_sync) _lastConnectionError = message;
                        Trace.TraceWarning("Realtime client reported an error: {0}.", SafeDiagnostic(message));
                    };
                    RegisterEventHandlers(client);
                    lock (_sync)
                    {
                        if (cancellationToken.IsCancellationRequested || _disposed)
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
                        if (connected)
                        {
                            bool wasReconnect = hasConnected;
                            hasConnected = true;
                            SetState(RealtimeConnectionState.Connected, "Connected to live updates.");
                            Trace.TraceInformation("Realtime Socket.IO connection accepted.");
                            Raise(ConnectionRestored, new RealtimeConnectionRestoredEventArgs(wasReconnect));
                            DateTimeOffset expiry;
                            lock (_sync) expiry = _tokenExpiresAt.Value;
                            TimeSpan untilExpiry = expiry - DateTimeOffset.UtcNow;
                            Task expiryTask = Task.Delay(untilExpiry > TimeSpan.Zero ? untilExpiry : TimeSpan.Zero, cancellationToken);
                            Task stopTask = Task.Delay(Timeout.Infinite, cancellationToken);
                            Task completed = await Task.WhenAny(disconnected.Task, expiryTask, stopTask).ConfigureAwait(false);
                            if (completed == expiryTask && !cancellationToken.IsCancellationRequested)
                            {
                                try { await client.DisconnectAsync().ConfigureAwait(false); }
                                catch (Exception error) { Trace.TraceInformation("Expired realtime session closed with {0}.", error.GetType().Name); }
                                SetState(RealtimeConnectionState.AuthenticationRequired, "The login session has expired. Sign in again to receive live updates.");
                                return;
                            }
                        }
                        else
                        {
                            failure = GetLastConnectionError();
                        }
                    }
                    catch (Exception error)
                    {
                        failure = GetLastConnectionError() ?? error.Message;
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

                    if (cancellationToken.IsCancellationRequested) return;
                    if (IsAuthenticationRejection(failure))
                    {
                        Trace.TraceWarning("Realtime connection rejected by authentication.");
                        SetState(RealtimeConnectionState.AuthenticationRequired, "The server rejected this login session. Sign in again to receive live updates.");
                        return;
                    }

                    attempts++;
                    if (connected) SetState(RealtimeConnectionState.Reconnecting, "The live connection was interrupted.");
                    else Trace.TraceWarning("Realtime connection attempt {0} failed. Details are omitted to protect session data.", attempts);
                }

                if (!cancellationToken.IsCancellationRequested)
                    SetState(RealtimeConnectionState.Stopped, "Could not reconnect to live updates. Sign in again or restart the application.");
            }
            catch (OperationCanceledException)
            {
                // Normal logout or application shutdown.
            }
            catch (Exception error)
            {
                Trace.TraceError("Realtime connection supervisor failed with {0}.", error.GetType().Name);
                SetState(RealtimeConnectionState.Faulted, "Live updates are unavailable.");
            }
        }

        private SocketIO CreateClient()
        {
            string token;
            lock (_sync) token = _accessToken;
            return new SocketIO(_serverUri, new SocketIOOptions
            {
                Auth = new Dictionary<string, string> { { "access_token", token } },
                Transport = TransportProtocol.WebSocket,
                Reconnection = false,
                ConnectionTimeout = TimeSpan.FromSeconds(10)
            });
        }

        private void RegisterEventHandlers(SocketIO client)
        {
            client.On(RealtimeEventNames.OccupancyChanged, response =>
            {
                try
                {
                    RealtimeEventEnvelope<OccupancyChangedData> envelope = response.GetValue<RealtimeEventEnvelope<OccupancyChangedData>>(0);
                    Trace.TraceInformation("Realtime event received and deserialized: {0}.", RealtimeEventNames.OccupancyChanged);
                    Raise(OccupancyChanged, new RealtimeEventReceivedEventArgs<OccupancyChangedData>(envelope));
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
                    Raise(AssistanceCreated, new RealtimeEventReceivedEventArgs<AssistanceEventData>(envelope));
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
                    Raise(AssistanceUpdated, new RealtimeEventReceivedEventArgs<AssistanceEventData>(envelope));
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
                        new RealtimeEventReceivedEventArgs<DeviceStatusChangedData>(envelope));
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
                        new RealtimeEventReceivedEventArgs<NotificationCreatedData>(envelope));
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
                        new RealtimeEventReceivedEventArgs<EmergencyBroadcastUpdatedData>(envelope));
                }
                catch (Exception error)
                {
                    Trace.TraceWarning("Could not deserialize realtime event {0}: {1}.",
                        RealtimeEventNames.EmergencyBroadcastUpdated, error.GetType().Name);
                }
                return Task.CompletedTask;
            });
        }

        private bool HasUsableToken()
        {
            lock (_sync) return !_disposed && !string.IsNullOrWhiteSpace(_accessToken) &&
                _tokenExpiresAt.HasValue && _tokenExpiresAt.Value > DateTimeOffset.UtcNow.AddSeconds(15);
        }

        private static DateTimeOffset? ReadTokenExpiration(string token)
        {
            try
            {
                string[] parts = token.Split('.');
                if (parts.Length != 3) return null;
                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }
                using (JsonDocument document = JsonDocument.Parse(Convert.FromBase64String(payload)))
                {
                    JsonElement expiration;
                    if (!document.RootElement.TryGetProperty("exp", out expiration) || expiration.ValueKind != JsonValueKind.Number)
                        return null;
                    return DateTimeOffset.FromUnixTimeSeconds(expiration.GetInt64());
                }
            }
            catch (Exception error) when (error is FormatException || error is JsonException || error is ArgumentOutOfRangeException)
            {
                return null;
            }
        }

        private string GetLastConnectionError()
        {
            lock (_sync) return _lastConnectionError;
        }

        private static bool IsAuthenticationRejection(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return false;
            string text = message.ToLowerInvariant();
            return text.Contains("reject") || text.Contains("unauthor") || text.Contains("forbidden") ||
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

        private void Raise<TEventArgs>(EventHandler<TEventArgs> handler, TEventArgs args) where TEventArgs : EventArgs
        {
            if (handler == null) return;
            SynchronizationContext context;
            lock (_sync) context = _uiContext;
            Action invoke = () =>
            {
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
            else context.Post(_ => invoke(), null);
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
    }
}
