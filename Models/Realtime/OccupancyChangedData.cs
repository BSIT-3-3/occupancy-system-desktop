using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class OccupancyChangedData
    {
        [JsonPropertyName("room_id")]
        public int room_id { get; set; }

        [JsonPropertyName("room_number")]
        public string room_number { get; set; }

        [JsonPropertyName("device_id")]
        public string device_id { get; set; }

        [JsonPropertyName("previous_occupancy_status")]
        public string previous_occupancy_status { get; set; }

        [JsonPropertyName("current_occupancy_status")]
        public string current_occupancy_status { get; set; }

        [JsonPropertyName("occupancy_event_id")]
        public int occupancy_event_id { get; set; }

        [JsonPropertyName("last_occupancy_update")]
        public DateTimeOffset? last_occupancy_update { get; set; }
    }
}
