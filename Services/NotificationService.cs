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

        public Task<NotificationPageDto> GetNotificationsAfterAsync(int afterId, string accessToken)
        {
            if (afterId < 0) throw new ArgumentOutOfRangeException(nameof(afterId));
            return _apiClient.GetAsync<NotificationPageDto>(
                "api/notifications?limit=100&after_id=" + afterId, accessToken);
        }

        public Task<NotificationDto> GetNotificationAsync(int notificationId, string accessToken)
        {
            if (notificationId <= 0) throw new ArgumentOutOfRangeException(nameof(notificationId));
            return _apiClient.GetAsync<NotificationDto>(
                "api/notifications/" + notificationId, accessToken);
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

        public Task<NotificationClearResultDto> ClearAllAsync(string accessToken)
        {
            return _apiClient.DeleteAsync<NotificationClearResultDto>(
                "api/notifications", accessToken);
        }
    }
}
