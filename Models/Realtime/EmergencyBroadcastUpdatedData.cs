using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class EmergencyBroadcastUpdatedData
    {
        [JsonPropertyName("broadcast_id")]
        public int broadcast_id { get; set; }

        [JsonPropertyName("target_id")]
        public int target_id { get; set; }

        [JsonPropertyName("room_id")]
        public int room_id { get; set; }

        [JsonPropertyName("device_id")]
        public string device_id { get; set; }

        [JsonPropertyName("previous_status")]
        public string previous_status { get; set; }

        [JsonPropertyName("current_status")]
        public string current_status { get; set; }

        [JsonPropertyName("dispatched_at")]
        public DateTimeOffset? dispatched_at { get; set; }

        [JsonPropertyName("acknowledged_at")]
        public DateTimeOffset? acknowledged_at { get; set; }

        [JsonPropertyName("changed_at")]
        public DateTimeOffset changed_at { get; set; }

        [JsonPropertyName("delivery_progress")]
        public EmergencyDeliveryProgressData delivery_progress { get; set; }
    }

    public sealed class EmergencyDeliveryProgressData
    {
        [JsonPropertyName("total_targets")]
        public int total_targets { get; set; }

        [JsonPropertyName("pending")]
        public int pending { get; set; }

        [JsonPropertyName("dispatched")]
        public int dispatched { get; set; }

        [JsonPropertyName("acknowledged")]
        public int acknowledged { get; set; }

        [JsonPropertyName("failed")]
        public int failed { get; set; }
    }
}
