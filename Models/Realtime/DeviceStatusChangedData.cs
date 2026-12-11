using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    /// <summary>
    /// Mirrors the data object published for a persisted device connectivity transition.
    /// </summary>
    public sealed class DeviceStatusChangedData
    {
        [JsonPropertyName("device_id")]
        public string device_id { get; set; }

        [JsonPropertyName("room_id")]
        public int room_id { get; set; }

        [JsonPropertyName("room_number")]
        public string room_number { get; set; }

        [JsonPropertyName("previous_status")]
        public string previous_status { get; set; }

        [JsonPropertyName("current_status")]
        public string current_status { get; set; }

        [JsonPropertyName("last_communication_at")]
        public DateTimeOffset? last_communication_at { get; set; }

        [JsonPropertyName("changed_at")]
        public DateTimeOffset changed_at { get; set; }

        [JsonPropertyName("reason")]
        public string reason { get; set; }

        [JsonPropertyName("device_status_id")]
        public int device_status_id { get; set; }
    }
}
