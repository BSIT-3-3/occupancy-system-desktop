using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OccupancyMonitor.Models;

namespace OccupancyMonitor.Services
{
    public sealed class DeviceService
    {
        private readonly ApiClient _apiClient;

        public DeviceService(ApiClient apiClient)
        {
            _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
        }

        public Task<List<DeviceModel>> GetDevicesAsync(string accessToken)
        {
            return _apiClient.GetAsync<List<DeviceModel>>("devices", accessToken);
        }

        public Task<List<RoomModel>> GetAvailableRoomsAsync(string accessToken)
        {
            return _apiClient.GetAsync<List<RoomModel>>("devices/available-rooms", accessToken);
        }

        public Task<DeviceModel> GetDeviceAsync(string deviceId, string accessToken)
        {
            return _apiClient.GetAsync<DeviceModel>("devices/" + Uri.EscapeDataString(deviceId), accessToken);
        }

        public Task<DeviceModel> CreateDeviceAsync(DeviceCreateRequest request, string accessToken)
        {
            if (string.IsNullOrEmpty(request.device_kind))
            {
                return _apiClient.PostAsync<object, DeviceModel>("devices", new {
                    request.device_id, request.device_code, request.device_name, request.room_id
                }, accessToken);
            }
            return _apiClient.PostAsync<DeviceCreateRequest, DeviceModel>("devices", request, accessToken);
        }

        public Task<DeviceProvisioningCapabilities> GetProvisioningCapabilitiesAsync()
        {
            return _apiClient.GetAsync<DeviceProvisioningCapabilities>("devices/provisioning-capabilities");
        }

        public Task<DeviceModel> UpdateDeviceAsync(string deviceId, DeviceUpdateRequest request, string accessToken)
        {
            return _apiClient.PutAsync<DeviceUpdateRequest, DeviceModel>("devices/" + Uri.EscapeDataString(deviceId), request, accessToken);
        }

        public Task<DeviceModel> UpdateDeviceWithStatusAsync(string deviceId, DeviceUpdateWithStatusRequest request, string accessToken)
        {
            return _apiClient.PutAsync<DeviceUpdateWithStatusRequest, DeviceModel>("devices/" + Uri.EscapeDataString(deviceId), request, accessToken);
        }

        public Task<DeviceDeactivationResponse> DeactivateDeviceAsync(string deviceId, string accessToken)
        {
            return _apiClient.DeleteAsync<DeviceDeactivationResponse>("devices/" + Uri.EscapeDataString(deviceId), accessToken);
        }

        private static string ProvisioningPath(string deviceId)
        {
            return "devices/" + Uri.EscapeDataString(deviceId);
        }

        private static string EnrollmentPath(string deviceId, long enrollmentId)
        {
            return ProvisioningPath(deviceId) + "/enrollments/" + enrollmentId;
        }

        public Task<DeviceProvisioningStatus> GetProvisioningStatusAsync(string deviceId)
        {
            return _apiClient.GetAsync<DeviceProvisioningStatus>(ProvisioningPath(deviceId) + "/provisioning");
        }

        public Task<PhysicalUsbPortsResponse> GetPhysicalUsbPortsAsync()
        {
            return _apiClient.GetAsync<PhysicalUsbPortsResponse>("devices/physical-usb-ports");
        }

        public Task<PhysicalUsbInstallResponse> InstallPhysicalUsbAsync(string deviceId, string port)
        {
            return _apiClient.PostAsync<object, PhysicalUsbInstallResponse>(
                ProvisioningPath(deviceId) + "/physical-usb-install", new { port });
        }

        public Task<PhysicalConnectionStatus> GetPhysicalConnectionAsync(string deviceId)
        {
            return _apiClient.GetAsync<PhysicalConnectionStatus>(
                ProvisioningPath(deviceId) + "/physical-connection");
        }

        public Task<PhysicalConnectionStatus> EnsurePhysicalGatewayAsync(string deviceId)
        {
            return _apiClient.PostAsync<object, PhysicalConnectionStatus>(
                ProvisioningPath(deviceId) + "/physical-gateway/ensure", new { });
        }

        public Task<DeviceEnrollmentModel> StartEnrollmentAsync(string deviceId, string kind, string key)
        {
            return _apiClient.PostIdempotentAsync<DeviceEnrollmentRequest, DeviceEnrollmentModel>(
                ProvisioningPath(deviceId) + "/enrollments",
                new DeviceEnrollmentRequest { device_kind = kind }, key);
        }

        public Task<DeviceEnrollmentModel> ResumeEnrollmentAsync(string deviceId, long enrollmentId)
        {
            return _apiClient.PostAsync<object, DeviceEnrollmentModel>(
                EnrollmentPath(deviceId, enrollmentId) + "/resume", new { });
        }

        public Task<DeviceEnrollmentModel> IssueConfigurationAsync(
            string deviceId, long enrollmentId, string reference)
        {
            return _apiClient.PostAsync<DeviceConfigurationRequest, DeviceEnrollmentModel>(
                EnrollmentPath(deviceId, enrollmentId) + "/configuration",
                new DeviceConfigurationRequest { reference = reference });
        }

        public Task<DeviceEnrollmentModel> ActivateEnrollmentAsync(string deviceId, long enrollmentId)
        {
            return _apiClient.PostAsync<object, DeviceEnrollmentModel>(
                EnrollmentPath(deviceId, enrollmentId) + "/activate", new { });
        }

        public Task<DeviceEnrollmentModel> RotateCredentialsAsync(string deviceId, string key)
        {
            return _apiClient.PostIdempotentAsync<object, DeviceEnrollmentModel>(
                ProvisioningPath(deviceId) + "/credentials/rotate", new { }, key);
        }

        public Task<DeviceEnrollmentModel> CancelEnrollmentAsync(
            string deviceId, long enrollmentId, string reason)
        {
            return _apiClient.PostAsync<DeviceReasonRequest, DeviceEnrollmentModel>(
                EnrollmentPath(deviceId, enrollmentId) + "/cancel",
                new DeviceReasonRequest { reason = reason });
        }

        public Task<object> RevokeCredentialsAsync(string deviceId, string reason)
        {
            return _apiClient.PostAsync<DeviceReasonRequest, object>(
                ProvisioningPath(deviceId) + "/credentials/revoke",
                new DeviceReasonRequest { reason = reason });
        }
    }
}
