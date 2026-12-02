using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class DeviceMonitoringService
    {
        private readonly ApiClient _apiClient;

        public DeviceMonitoringService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<DeviceMonitoringSummary> GetSummaryAsync(string accessToken)
        {
            return _apiClient.GetAsync<DeviceMonitoringSummary>(
                "api/device-monitoring/summary", accessToken);
        }

        public Task<List<DeviceMonitoringStatusModel>> GetDeviceStatusesAsync(string accessToken)
        {
            return _apiClient.GetAsync<List<DeviceMonitoringStatusModel>>(
                "api/device-monitoring/devices/status", accessToken);
        }

        public Task<DeviceMonitoringStatusModel> GetDeviceStatusAsync(string deviceId, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentException("Device ID is required.", nameof(deviceId));
            return _apiClient.GetAsync<DeviceMonitoringStatusModel>(
                "api/device-monitoring/devices/" + Uri.EscapeDataString(deviceId) + "/status", accessToken);
        }

        public Task<DeviceModel> GetDeviceDetailsAsync(string deviceId, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentException("Device ID is required.", nameof(deviceId));
            return _apiClient.GetAsync<DeviceModel>("devices/" + Uri.EscapeDataString(deviceId), accessToken);
        }

        public Task<List<DeviceStatusHistoryModel>> GetDeviceHistoryAsync(string deviceId, string accessToken)
        {
            if (string.IsNullOrWhiteSpace(deviceId)) throw new ArgumentException("Device ID is required.", nameof(deviceId));
            return _apiClient.GetAsync<List<DeviceStatusHistoryModel>>(
                "api/device-monitoring/devices/" + Uri.EscapeDataString(deviceId) + "/history?limit=500", accessToken);
        }
    }
}
