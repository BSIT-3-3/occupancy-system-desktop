using System;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public class DashboardService
    {
        private readonly ApiClient _apiClient;

        public DashboardService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<DashboardSummaryDto> GetSummaryAsync(string accessToken)
        {
            return _apiClient.GetAsync<DashboardSummaryDto>(
                "api/dashboard/summary", accessToken);
        }

        public Task<NotificationPageDto> GetRecentNotificationsAsync(string accessToken)
        {
            return _apiClient.GetAsync<NotificationPageDto>(
                "api/notifications?limit=5", accessToken);
        }
    }
}
