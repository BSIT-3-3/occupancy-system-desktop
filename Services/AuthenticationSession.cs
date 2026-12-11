using System;
using System.Threading;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    // One instance belongs to one authenticated MainForm. Tokens never leave memory.
    public sealed class AuthenticationSession : IAuthenticationSession
    {
        private readonly object _sync = new object();
        private readonly LoginService _loginService;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private readonly Timer _renewalTimer;
        private string _accessToken;
        private string _refreshToken;
        private DateTimeOffset _accessExpiresAt;
        private DateTimeOffset _refreshExpiresAt;
        private DateTimeOffset _sessionExpiresAt;
        private TimeSpan _renewalMargin;
        private Task<string> _refreshTask;
        private int _generation;
        private bool _ended;
        private bool _disposed;

        public AuthenticationSession(LoginService loginService, LoginResponse response)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
            if (response == null) throw new ArgumentNullException(nameof(response));
            Validate(response, null);
            _accessToken = response.access_token;
            _refreshToken = response.refresh_token;
            _accessExpiresAt = DateTimeOffset.UtcNow.AddSeconds(response.access_token_expires_in);
            _refreshExpiresAt = response.refresh_token_expires_at;
            _sessionExpiresAt = response.session_expires_at;
            _renewalMargin = Margin(response.access_token_expires_in);
            _renewalTimer = new Timer(RenewalTimerTick, null, Timeout.Infinite, Timeout.Infinite);
            lock (_sync) ScheduleRenewalLocked();
        }

        public event EventHandler TokenRenewed;
        public event EventHandler AuthenticationEnded;

        public bool IsActive
        {
            get { lock (_sync) return !_ended; }
        }

        public async Task<string> GetAccessTokenAsync()
        {
            Task<string> refresh = null;
            bool expired = false;
            lock (_sync)
            {
                ThrowIfEndedLocked();
                expired = DateTimeOffset.UtcNow >= _refreshExpiresAt ||
                    DateTimeOffset.UtcNow >= _sessionExpiresAt;
                if (!expired && _refreshTask != null && !_refreshTask.IsCompleted)
                    refresh = _refreshTask;
                else if (!expired && DateTimeOffset.UtcNow < _accessExpiresAt - _renewalMargin)
                    return _accessToken;
                else if (!expired) refresh = StartRefreshLocked();
            }
            if (expired)
            {
                EndSession();
                throw new AuthenticationSessionEndedException();
            }
            return await refresh.ConfigureAwait(false);
        }

        public async Task<AccessTokenSnapshot> GetAccessTokenSnapshotAsync()
        {
            await GetAccessTokenAsync().ConfigureAwait(false);
            lock (_sync)
            {
                ThrowIfEndedLocked();
                return new AccessTokenSnapshot(_accessToken, _generation);
            }
        }

        public async Task<string> RenewAfterUnauthorizedAsync(string rejectedAccessToken)
        {
            Task<string> refresh = null;
            bool changed;
            lock (_sync)
            {
                ThrowIfEndedLocked();
                changed = !string.Equals(_accessToken, rejectedAccessToken, StringComparison.Ordinal);
                if (!changed) refresh = StartRefreshLocked();
            }
            if (changed) return await GetAccessTokenAsync().ConfigureAwait(false);
            return await refresh.ConfigureAwait(false);
        }

        public string BeginLogout()
        {
            string latestValidToken;
            lock (_sync)
            {
                if (_ended) return null;
                _ended = true;
                _generation++;
                latestValidToken = DateTimeOffset.UtcNow < _accessExpiresAt ? _accessToken : null;
                _accessToken = null;
                _refreshToken = null;
                _renewalTimer.Change(Timeout.Infinite, Timeout.Infinite);
            }
            _lifetime.Cancel();
            return latestValidToken;
        }

        public void Invalidate()
        {
            EndSession();
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_disposed) return;
                _disposed = true;
            }
            BeginLogout();
            _renewalTimer.Dispose();
            _lifetime.Dispose();
        }

        private Task<string> StartRefreshLocked()
        {
            if (_refreshTask != null && !_refreshTask.IsCompleted) return _refreshTask;
            string refreshToken = _refreshToken;
            int generation = _generation;
            CancellationToken cancellation = _lifetime.Token;
            _refreshTask = Task.Run(() => RefreshCoreAsync(refreshToken, generation, cancellation));
            return _refreshTask;
        }

        private async Task<string> RefreshCoreAsync(string refreshToken, int generation,
            CancellationToken cancellation)
        {
            try
            {
                // A timeout after sending this request is ambiguous. Never replay it.
                TokenPairResponse response = await _loginService.RefreshAsync(refreshToken, cancellation)
                    .ConfigureAwait(false);
                Validate(response, _sessionExpiresAt);
                string renewedToken;
                lock (_sync)
                {
                    ThrowIfEndedLocked();
                    if (generation != _generation) throw new AuthenticationSessionEndedException();
                    _accessToken = response.access_token;
                    _refreshToken = response.refresh_token;
                    _generation++;
                    _accessExpiresAt = DateTimeOffset.UtcNow.AddSeconds(response.access_token_expires_in);
                    _refreshExpiresAt = response.refresh_token_expires_at;
                    _renewalMargin = Margin(response.access_token_expires_in);
                    renewedToken = _accessToken;
                    ScheduleRenewalLocked();
                }
                if (IsActive)
                {
                    RaiseSubscribersSafely(TokenRenewed);
                }
                return renewedToken;
            }
            catch (Exception)
            {
                EndSession();
                throw new AuthenticationSessionEndedException();
            }
        }

        private void RenewalTimerTick(object state)
        {
            _ = RenewInBackgroundAsync();
        }

        private async Task RenewInBackgroundAsync()
        {
            try { await GetAccessTokenAsync().ConfigureAwait(false); }
            catch (AuthenticationSessionEndedException) { }
        }

        private void ScheduleRenewalLocked()
        {
            if (_ended) return;
            TimeSpan wait = _accessExpiresAt - _renewalMargin - DateTimeOffset.UtcNow;
            long milliseconds = Math.Max(100, Math.Min(int.MaxValue, (long)wait.TotalMilliseconds));
            _renewalTimer.Change((int)milliseconds, Timeout.Infinite);
        }

        private static TimeSpan Margin(int lifetimeSeconds)
        {
            return TimeSpan.FromSeconds(Math.Min(60, Math.Max(0.1, lifetimeSeconds / 5.0)));
        }

        private static void Validate(TokenPairResponse response, DateTimeOffset? expectedSessionExpiry)
        {
            if (response == null || string.IsNullOrWhiteSpace(response.access_token) ||
                string.IsNullOrWhiteSpace(response.refresh_token) || response.access_token_expires_in <= 0 ||
                response.refresh_token_expires_at <= DateTimeOffset.UtcNow ||
                response.session_expires_at <= DateTimeOffset.UtcNow ||
                response.refresh_token_expires_at > response.session_expires_at ||
                expectedSessionExpiry.HasValue && response.session_expires_at != expectedSessionExpiry.Value)
                throw new AuthenticationSessionEndedException();
        }

        private void EndSession()
        {
            bool notify;
            lock (_sync)
            {
                notify = !_ended;
                if (!notify) return;
                _ended = true;
                _generation++;
                _accessToken = null;
                _refreshToken = null;
                _renewalTimer.Change(Timeout.Infinite, Timeout.Infinite);
            }
            _lifetime.Cancel();
            RaiseSubscribersSafely(AuthenticationEnded);
        }

        private void RaiseSubscribersSafely(EventHandler subscribers)
        {
            if (subscribers == null) return;
            foreach (EventHandler subscriber in subscribers.GetInvocationList())
            {
                try { subscriber(this, EventArgs.Empty); }
                catch (Exception) { /* One subscriber cannot block session cleanup or another subscriber. */ }
            }
        }

        private void ThrowIfEndedLocked()
        {
            if (_ended) throw new AuthenticationSessionEndedException();
        }
    }
}
