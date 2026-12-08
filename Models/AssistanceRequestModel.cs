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
        public string admin_notes { get; set; }
    }

    public sealed class AssistanceStatusUpdateRequest
    {
        public string status { get; set; }
    }

    public sealed class AssistanceAdminNotesUpdateRequest
    {
        public string admin_notes { get; set; }
    }

    public sealed class AssistanceDeleteResponse
    {
        public string message { get; set; }
        public int assistance_request_id { get; set; }
    }
}
