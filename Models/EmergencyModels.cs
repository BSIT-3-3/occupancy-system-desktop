using System;
using System.Collections.Generic;

namespace OccupancyMonitor.Models
{
    public sealed class EmergencyBroadcastList
    {
        public List<EmergencyBroadcastModel> items { get; set; }
        public int total { get; set; }
        public int limit { get; set; }
        public int offset { get; set; }
        public bool has_more { get; set; }
    }

    public sealed class EmergencyBroadcastModel
    {
        public int broadcast_id { get; set; }
        public string protocol_mode { get; set; }
        public string message_text { get; set; }
        public int? created_by { get; set; }
        public DateTimeOffset? created_at { get; set; }
        public string schedule_state { get; set; }
        public string lifecycle_status { get; set; }
        public int version { get; set; }
        public int? supersedes_broadcast_id { get; set; }
        public int? replacement_broadcast_id { get; set; }
        public bool correction_ready { get; set; }
        public int target_count { get; set; }
        public int unresolved_count { get; set; }
        public int released_count { get; set; }
        public int termination_pending_count { get; set; }
        public Dictionary<string, int> delivery_counts { get; set; }
        public List<string> available_actions { get; set; }
        public List<string> conflict_reasons { get; set; }
        public List<EmergencyTargetModel> targets { get; set; }
    }

    public sealed class EmergencyTargetModel
    {
        public int target_id { get; set; }
        public int room_id { get; set; }
        public string device_id { get; set; }
        public int version { get; set; }
        public string delivery_status { get; set; }
        public string reservation_state { get; set; }
        public string intent { get; set; }
        public string final_outcome { get; set; }
        public string termination_evidence { get; set; }
        public string status { get; set; }
        public List<string> available_actions { get; set; }
        public List<string> conflict_reasons { get; set; }
        public List<EmergencyCommandModel> commands { get; set; }
        public List<EmergencyAcknowledgmentModel> acknowledgments { get; set; }
    }

    public sealed class EmergencyCommandModel
    {
        public long command_id { get; set; }
        public string kind { get; set; }
        public string state { get; set; }
        public List<EmergencyAttemptModel> attempts { get; set; }
    }

    public sealed class EmergencyAttemptModel
    {
        public int ordinal { get; set; }
        public string tx { get; set; }
        public string ack { get; set; }
    }

    public sealed class EmergencyAcknowledgmentModel
    {
        public string method { get; set; }
        public int? administrator_id { get; set; }
        public DateTimeOffset? administrator_at { get; set; }
        public string reason { get; set; }
        public DateTimeOffset? received_at { get; set; }
    }

    public sealed class EmergencyEligibilityModel
    {
        public int room_id { get; set; }
        public string device_id { get; set; }
        public bool eligible { get; set; }
        public bool live_publication_enabled { get; set; }
        public List<string> conflict_reasons { get; set; }
    }

    public sealed class CreateEmergencyBroadcastRequest
    {
        public string message_text { get; set; }
        public List<int> target_room_ids { get; set; }
        public int? supersedes_broadcast_id { get; set; }
    }

    public sealed class EmergencyReasonRequest
    {
        public string reason { get; set; }
    }

    public sealed class EmergencyVersionedRequest
    {
        public string reason { get; set; }
        public int expected_version { get; set; }
    }
}
