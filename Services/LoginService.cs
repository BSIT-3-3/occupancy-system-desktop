using System;
using System.Threading;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public class LoginService
    {
        private readonly ApiClient _apiClient;

        public LoginService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return _apiClient.PostAsync<LoginRequest, LoginResponse>("api/auth/login", request);
        }

        public Task<RegistrationResponse> RegisterAsync(RegistrationRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            return _apiClient.PostAsync<RegistrationRequest, RegistrationResponse>(
                "api/auth/register", request);
        }

        public Task<TokenPairResponse> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                throw new ArgumentException("A refresh token is required.", nameof(refreshToken));
            return _apiClient.PostAsync<TokenPairResponse>("api/auth/refresh", refreshToken, cancellationToken);
        }

        public Task LogoutAsync(string accessToken, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
                throw new ArgumentException("An access token is required.", nameof(accessToken));
            return _apiClient.PostAsync<object>("api/auth/logout", accessToken, cancellationToken);
        }
    }
}
