using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models
{
    public sealed class NotificationPageDto
    {
        [JsonPropertyName("items")]
        public List<NotificationDto> Items { get; set; }

        [JsonPropertyName("next_cursor")]
        public int? NextCursor { get; set; }

        [JsonPropertyName("unread_count")]
        public int? UnreadCount { get; set; }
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

        [JsonPropertyName("is_read")]
        public bool? IsRead { get; set; }
    }

    public sealed class NotificationReadResultDto
    {
        [JsonPropertyName("notification_id")]
        public int Id { get; set; }

        [JsonPropertyName("is_read")]
        public bool? IsRead { get; set; }

        [JsonPropertyName("unread_count")]
        public int? UnreadCount { get; set; }
    }

    public sealed class NotificationClearResultDto
    {
        [JsonPropertyName("cleared_count")]
        public int? ClearedCount { get; set; }

        [JsonPropertyName("cleared_through_id")]
        public int? ClearedThroughId { get; set; }
    }
}
