using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthenticationSession _session;
        private static readonly JsonSerializerOptions JsonOptions =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        public ApiClient(HttpClient httpClient) : this(httpClient, null) { }

        private ApiClient(HttpClient httpClient, IAuthenticationSession session)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _session = session;
        }

        public System.Uri BaseAddress { get { return _httpClient.BaseAddress; } }

        public ApiClient CreateForSession(IAuthenticationSession session)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (_session != null)
                throw new InvalidOperationException("Only an unauthenticated client can create a session client.");
            return new ApiClient(_httpClient, session);
        }

        public Task<TResponse> GetAsync<TResponse>(string path, string accessToken = null)
        {
            return SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Get, path),
                accessToken, true, CancellationToken.None);
        }

        public Task<TResponse> PostAsync<TRequest, TResponse>(string path, TRequest body, string accessToken = null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            return SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Post, path)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            }, accessToken, false, CancellationToken.None);
        }

        public Task<TResponse> PostIdempotentAsync<TRequest, TResponse>(
            string path, TRequest body, string idempotencyKey)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
                throw new ArgumentException("An idempotency key is required.", nameof(idempotencyKey));
            var json = JsonSerializer.Serialize(body, JsonOptions);
            return SendAsync<TResponse>(() =>
            {
                var request = new HttpRequestMessage(HttpMethod.Post, path)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                request.Headers.Add("Idempotency-Key", idempotencyKey);
                return request;
            }, null, true, CancellationToken.None);
        }

        public Task<TResponse> PostAsync<TResponse>(string path, string accessToken,
            CancellationToken cancellationToken)
        {
            // Only LoginService uses this overload for refresh and logout.
            return SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Post, path),
                accessToken, false, cancellationToken);
        }

        public Task<TResponse> PutAsync<TRequest, TResponse>(string path, TRequest body, string accessToken = null)
        {
            var json = JsonSerializer.Serialize(body, JsonOptions);
            return SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Put, path)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            }, accessToken, false, CancellationToken.None);
        }

        public Task<TResponse> DeleteAsync<TResponse>(string path, string accessToken = null)
        {
            return SendAsync<TResponse>(() => new HttpRequestMessage(HttpMethod.Delete, path),
                accessToken, false, CancellationToken.None);
        }

        private async Task<TResponse> SendAsync<TResponse>(Func<HttpRequestMessage> createRequest,
            string explicitToken, bool canReplay, CancellationToken cancellationToken)
        {
            if (_session != null && !string.IsNullOrWhiteSpace(explicitToken))
                throw new InvalidOperationException("Session requests must use the current session token.");
            string token = _session == null ? explicitToken :
                await _session.GetAccessTokenAsync().ConfigureAwait(false);
            using (var response = await SendOnceAsync(createRequest, token, cancellationToken)
                .ConfigureAwait(false))
            {
                if (_session != null && response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    string renewed = await _session.RenewAfterUnauthorizedAsync(token)
                        .ConfigureAwait(false);
                    if (canReplay)
                    {
                        using (var retry = await SendOnceAsync(createRequest, renewed, cancellationToken)
                            .ConfigureAwait(false))
                        {
                            if (retry.StatusCode == HttpStatusCode.Unauthorized)
                            {
                                _session.Invalidate();
                                throw new AuthenticationSessionEndedException();
                            }
                            return await ReadResponseAsync<TResponse>(retry).ConfigureAwait(false);
                        }
                    }
                }
                return await ReadResponseAsync<TResponse>(response).ConfigureAwait(false);
            }
        }

        private async Task<HttpResponseMessage> SendOnceAsync(Func<HttpRequestMessage> createRequest,
            string token, CancellationToken cancellationToken)
        {
            using (var request = createRequest())
            {
                if (!string.IsNullOrWhiteSpace(token))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                return await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            }
        }

        private static async Task<TResponse> ReadResponseAsync<TResponse>(HttpResponseMessage response)
        {
            var body = response.Content == null ? string.Empty :
                await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiException(response.StatusCode, body);
            }

            if (string.IsNullOrWhiteSpace(body))
            {
                return default(TResponse);
            }

            try
            {
                return JsonSerializer.Deserialize<TResponse>(body, JsonOptions);
            }
            catch (JsonException error)
            {
                throw new ApiResponseDeserializationException(response.StatusCode, body, error);
            }
        }
    }

    public sealed class ApiException : HttpRequestException
    {
        public HttpStatusCode StatusCode { get; private set; }
        public string ResponseBody { get; private set; }

        public ApiException(HttpStatusCode statusCode, string responseBody)
            : base("The server returned HTTP " + (int)statusCode + ".")
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }

        public string GetDisplayMessage()
        {
            if (!string.IsNullOrWhiteSpace(ResponseBody))
            {
                try
                {
                    var response = JsonSerializer.Deserialize<ErrorResponse>(ResponseBody,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (!string.IsNullOrWhiteSpace(response?.error)) return response.error;
                }
                catch (JsonException)
                {
                    // Use the HTTP status message when the body is not a known API error response.
                }
            }

            return Message;
        }
    }

    public sealed class ApiResponseDeserializationException : Exception
    {
        public HttpStatusCode StatusCode { get; private set; }
        public string ResponseBody { get; private set; }

        public ApiResponseDeserializationException(
            HttpStatusCode statusCode,
            string responseBody,
            JsonException innerException)
            : base("The server response could not be parsed as the expected JSON model.", innerException)
        {
            StatusCode = statusCode;
            ResponseBody = responseBody;
        }
    }
}
