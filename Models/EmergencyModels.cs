using System;
using System.Collections.Generic;

namespace OccupancyMonitor.Models
{
    // Matches the administrator emergency-broadcast routes in the Flask API.
    public sealed class EmergencyBroadcastModel
    {
        public int broadcast_id { get; set; }
        public string message_text { get; set; }
        public int? created_by { get; set; }
        public DateTimeOffset? created_at { get; set; }
        public List<EmergencyTargetModel> targets { get; set; }
    }

    public sealed class EmergencyTargetModel
    {
        public int target_id { get; set; }
        public int room_id { get; set; }
        public string recipient_device_id { get; set; }
        public string delivery_status { get; set; }
        public DateTimeOffset? dispatched_at { get; set; }
        public DateTimeOffset? acknowledged_at { get; set; }
        public string failure_reason { get; set; }
    }

    public sealed class CreateEmergencyBroadcastRequest
    {
        public string message_text { get; set; }
        public List<int> target_room_ids { get; set; }
        public bool confirmed { get; set; }
    }
}
