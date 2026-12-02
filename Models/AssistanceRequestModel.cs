using System;

namespace OccupancyMonitor.Models
{
    // Matches request_to_dict() in the existing assistance API.
    public sealed class AssistanceRequestModel
    {
        public int assistance_request_id { get; set; }
        public int room_id { get; set; }
        public string device_id { get; set; }
        public string status { get; set; }
        public DateTimeOffset? requested_at { get; set; }
        public DateTimeOffset? acknowledged_at { get; set; }
        public DateTimeOffset? resolved_at { get; set; }
        public string remarks { get; set; }
    }

    public sealed class AssistanceStatusUpdateRequest
    {
        public string status { get; set; }
    }
}
