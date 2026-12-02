using System;

namespace OccupancyMonitor.Models
{
    /// <summary>
    /// Mirrors one item returned by GET /api/device-monitoring/devices/status.
    /// </summary>
    public sealed class DeviceMonitoringStatusModel
    {
        public string device_id { get; set; }
        public string device_code { get; set; }
        public string device_name { get; set; }
        public string registration_status { get; set; }
        public string current_status { get; set; }
        public DateTimeOffset? last_communication_at { get; set; }
        public DeviceMonitoringRoomModel room { get; set; }
    }

    public sealed class DeviceMonitoringRoomModel
    {
        public int room_id { get; set; }
        public string room_number { get; set; }
        public string room_name { get; set; }
        public bool is_active { get; set; }
    }

    public sealed class DeviceStatusHistoryModel
    {
        public int device_status_id { get; set; }
        public string device_id { get; set; }
        public string previous_status { get; set; }
        public string new_status { get; set; }
        public DateTimeOffset? changed_at { get; set; }
        public string reason { get; set; }
    }
}
