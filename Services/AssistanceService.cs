using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class AssistanceService
    {
        private readonly ApiClient _apiClient;

        public AssistanceService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<List<AssistanceRequestModel>> GetRequestsAsync(string accessToken)
        {
            return _apiClient.GetAsync<List<AssistanceRequestModel>>(
                "assistance-requests", accessToken);
        }

        public Task<AssistanceRequestModel> GetRequestAsync(int requestId, string accessToken)
        {
            return _apiClient.GetAsync<AssistanceRequestModel>(
                "assistance-requests/" + requestId, accessToken);
        }

        public Task<AssistanceRequestModel> UpdateStatusAsync(
            int requestId, string status, string accessToken)
        {
            if (status != "ACKNOWLEDGED" && status != "RESOLVED")
                throw new ArgumentException("Unsupported assistance status.", nameof(status));
            return _apiClient.PutAsync<AssistanceStatusUpdateRequest, AssistanceRequestModel>(
                "assistance-requests/" + requestId,
                new AssistanceStatusUpdateRequest { status = status }, accessToken);
        }
    }
}
