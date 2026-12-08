using System;
using System.Text.Json.Serialization;

namespace OccupancyMonitor.Models.Realtime
{
    public sealed class RealtimeEventEnvelope<TData>
    {
        [JsonPropertyName("event_id")]
        public string event_id { get; set; }

        [JsonPropertyName("schema_version")]
        public int schema_version { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTimeOffset timestamp { get; set; }

        [JsonPropertyName("data")]
        public TData data { get; set; }
    }
}
