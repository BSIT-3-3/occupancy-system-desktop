using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models
{
    public sealed class NotificationPageDto
    {
        [JsonPropertyName("items")]
        public List<NotificationDto> Items { get; set; }
    }

    public sealed class NotificationDto
    {
        [JsonPropertyName("notification_id")]
        public int Id { get; set; }

        [JsonPropertyName("notification_type")]
        public string Type { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }
    }
}
