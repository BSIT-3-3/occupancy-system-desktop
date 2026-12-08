using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class AssistanceEventData
    {
        [JsonPropertyName("assistance_request_id")]
        public int assistance_request_id { get; set; }

        [JsonPropertyName("room_id")]
        public int room_id { get; set; }

        [JsonPropertyName("room_number")]
        public string room_number { get; set; }

        [JsonPropertyName("device_id")]
        public string device_id { get; set; }

        [JsonPropertyName("status")]
        public string status { get; set; }

        [JsonPropertyName("previous_status")]
        public string previous_status { get; set; }

        [JsonPropertyName("requested_at")]
        public DateTimeOffset? requested_at { get; set; }

        [JsonPropertyName("acknowledged_at")]
        public DateTimeOffset? acknowledged_at { get; set; }

        [JsonPropertyName("resolved_at")]
        public DateTimeOffset? resolved_at { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTimeOffset? updated_at { get; set; }
    }
}
