using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class NotificationCreatedData
    {
        [JsonPropertyName("notification_id")]
        public int notification_id { get; set; }

        [JsonPropertyName("notification_type")]
        public string notification_type { get; set; }

        [JsonPropertyName("room_id")]
        public int? room_id { get; set; }

        [JsonPropertyName("message")]
        public string message { get; set; }

        [JsonPropertyName("created_at")]
        public DateTimeOffset? created_at { get; set; }

        [JsonPropertyName("source_type")]
        public string source_type { get; set; }

        [JsonPropertyName("source_id")]
        public int source_id { get; set; }
    }
}
