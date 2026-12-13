using System;
using System.Collections.Generic;
using System.Text;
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

        public Task<EmergencyBroadcastList> GetBroadcastPageAsync(int limit, int offset)
        {
            if (limit < 1 || limit > 100 || offset < 0 || offset > 100000)
                throw new ArgumentOutOfRangeException(nameof(limit));
            return _apiClient.GetAsync<EmergencyBroadcastList>(
                "api/admin/em1/broadcasts?limit=" + limit + "&offset=" + offset);
        }

        public async Task<List<EmergencyBroadcastModel>> GetBroadcastsAsync(string accessToken)
        {
            var page = await GetBroadcastPageAsync(100, 0);
            return page?.items ?? new List<EmergencyBroadcastModel>();
        }

        public Task<EmergencyBroadcastModel> GetBroadcastAsync(int broadcastId, string accessToken)
        {
            return _apiClient.GetAsync<EmergencyBroadcastModel>(
                "api/admin/em1/broadcasts/" + broadcastId, accessToken);
        }

        public Task<EmergencyEligibilityModel> GetEligibilityAsync(int roomId)
        {
            return _apiClient.GetAsync<EmergencyEligibilityModel>(
                "api/admin/em1/rooms/" + roomId + "/eligibility");
        }

        public static int MessageBytes(string message)
        {
            return Encoding.UTF8.GetByteCount(message ?? string.Empty);
        }

        public Task<EmergencyBroadcastModel> CreateBroadcastAsync(
            CreateEmergencyBroadcastRequest request, string accessToken,
            string idempotencyKey = null)
        {
            if (request == null || MessageBytes(request.message_text) < 1 ||
                MessageBytes(request.message_text) > 60)
                throw new ArgumentException("Emergency message must contain 1–60 UTF-8 bytes.");
            if (request.target_room_ids == null || request.target_room_ids.Count == 0)
                throw new ArgumentException("Select at least one room.");
            return _apiClient.PostIdempotentAsync<CreateEmergencyBroadcastRequest, EmergencyBroadcastModel>(
                "api/admin/em1/simulator/broadcasts", request,
                idempotencyKey ?? Guid.NewGuid().ToString("N"));
        }

        private Task<object> ReasonAction(string path, string reason, string idempotencyKey)
        {
            return _apiClient.PostIdempotentAsync<EmergencyReasonRequest, object>(path,
                new EmergencyReasonRequest { reason = reason },
                idempotencyKey ?? Guid.NewGuid().ToString("N"));
        }

        private Task<object> VersionedAction(string path, string reason, int version,
            string idempotencyKey)
        {
            return _apiClient.PostIdempotentAsync<EmergencyVersionedRequest, object>(path,
                new EmergencyVersionedRequest { reason = reason, expected_version = version },
                idempotencyKey ?? Guid.NewGuid().ToString("N"));
        }

        public Task<object> ResolveAsync(int broadcastId, int targetId, string reason,
            string idempotencyKey = null)
        {
            return ReasonAction("api/admin/em1/broadcasts/" + broadcastId +
                "/targets/" + targetId + "/resolve", reason, idempotencyKey);
        }

        public Task<object> CancelAsync(int broadcastId, int targetId, string reason,
            string idempotencyKey = null)
        {
            return ReasonAction("api/admin/em1/broadcasts/" + broadcastId +
                "/targets/" + targetId + "/cancel", reason, idempotencyKey);
        }

        public Task<object> ResolveAllAsync(int broadcastId, string reason,
            string idempotencyKey = null)
        {
            return ReasonAction("api/admin/em1/broadcasts/" + broadcastId + "/resolve-all",
                reason, idempotencyKey);
        }

        public Task<object> HoldAsync(int broadcastId, int version, string reason,
            string idempotencyKey = null)
        {
            return VersionedAction("api/admin/em1/broadcasts/" + broadcastId + "/hold",
                reason, version, idempotencyKey);
        }

        public Task<object> ResumeAsync(int broadcastId, int version, string reason,
            string idempotencyKey = null)
        {
            return VersionedAction("api/admin/em1/broadcasts/" + broadcastId + "/resume",
                reason, version, idempotencyKey);
        }

        public Task<object> PrepareCorrectionAsync(int broadcastId, int version, string reason,
            string idempotencyKey = null)
        {
            return VersionedAction("api/admin/em1/broadcasts/" + broadcastId +
                "/prepare-correction", reason, version, idempotencyKey);
        }

        public Task<object> RecoverStopAsync(long commandId, string reason,
            string idempotencyKey = null)
        {
            return ReasonAction("api/admin/em1/commands/" + commandId + "/recover",
                reason, idempotencyKey);
        }
    }
}
