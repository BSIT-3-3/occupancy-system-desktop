using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class EmergencyService
    {
        private readonly ApiClient _apiClient;

        public EmergencyService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<List<EmergencyBroadcastModel>> GetBroadcastsAsync(string accessToken)
        {
            return _apiClient.GetAsync<List<EmergencyBroadcastModel>>("api/emergencies", accessToken);
        }

        public Task<EmergencyBroadcastModel> GetBroadcastAsync(int broadcastId, string accessToken)
        {
            return _apiClient.GetAsync<EmergencyBroadcastModel>("api/emergencies/" + broadcastId, accessToken);
        }

        public Task<EmergencyBroadcastModel> CreateBroadcastAsync(
            CreateEmergencyBroadcastRequest request, string accessToken)
        {
            return _apiClient.PostAsync<CreateEmergencyBroadcastRequest, EmergencyBroadcastModel>(
                "api/emergencies", request, accessToken);
        }
    }
}
