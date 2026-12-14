using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models
{
    public sealed class DashboardSummaryDto
    {
        [JsonPropertyName("rooms")]
        public List<RoomModel> Rooms { get; set; }

        [JsonPropertyName("room_counts")]
        public DashboardRoomCountsDto RoomCounts { get; set; }

        [JsonPropertyName("assistance_counts")]
        public DashboardAssistanceCountsDto AssistanceCounts { get; set; }

        [JsonPropertyName("active_emergency_count")]
        public int? ActiveEmergencyCount { get; set; }

        [JsonPropertyName("generated_at")]
        public DateTimeOffset? GeneratedAt { get; set; }

        [JsonPropertyName("heartbeat_timeout_seconds")]
        public int? HeartbeatTimeoutSeconds { get; set; }
    }

    public sealed class DashboardRoomCountsDto
    {
        [JsonPropertyName("total_count")]
        public int? TotalCount { get; set; }

        [JsonPropertyName("active_count")]
        public int? ActiveCount { get; set; }

        [JsonPropertyName("available_count")]
        public int? AvailableCount { get; set; }

        [JsonPropertyName("occupied_count")]
        public int? OccupiedCount { get; set; }
    }

    public sealed class DashboardAssistanceCountsDto
    {
        [JsonPropertyName("active_count")]
        public int? ActiveCount { get; set; }
    }
}
