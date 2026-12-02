using System;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class NotificationService
    {
        private readonly ApiClient _apiClient;

        public NotificationService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<NotificationPageDto> GetNotificationsAsync(string accessToken)
        {
            return _apiClient.GetAsync<NotificationPageDto>(
                "api/notifications?limit=100", accessToken);
        }

        public Task<NotificationReadResultDto> MarkReadAsync(int notificationId, string accessToken)
        {
            if (notificationId <= 0) throw new ArgumentOutOfRangeException(nameof(notificationId));
            return _apiClient.PostAsync<object, NotificationReadResultDto>(
                "api/notifications/" + notificationId + "/read", new object(), accessToken);
        }

        public Task<object> DeleteNotificationAsync(int notificationId, string accessToken)
        {
            if (notificationId <= 0) throw new ArgumentOutOfRangeException(nameof(notificationId));
            return _apiClient.DeleteAsync<object>(
                "api/notifications/" + notificationId, accessToken);
        }
    }
}
