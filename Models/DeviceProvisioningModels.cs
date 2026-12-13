using System;
using System.Collections.Generic;

namespace OccupancyMonitor.Models
{
    public sealed class DeviceProvisioningCapabilities
    {
        public bool enabled { get; set; }
        public string new_device_status { get; set; }
        public int simulated_capacity { get; set; }
        public bool physical_activation_enabled { get; set; }
    }

    public sealed class DeviceProvisioningStatus
    {
        public string device_id { get; set; }
        public DeviceRoomModel room { get; set; }
        public string registration_status { get; set; }
        public string device_kind { get; set; }
        public int? radio_address { get; set; }
        public int? radio_key_id { get; set; }
        public int? active_http_version { get; set; }
        public int? active_radio_key_version { get; set; }
        public string enrollment_stage { get; set; }
        public DeviceVerificationStatus verification { get; set; }
        public DeviceEnrollmentModel enrollment { get; set; }
        public List<string> missing_requirements { get; set; }
        public List<string> conflict_reasons { get; set; }
        public bool em1_eligible { get; set; }
        public List<string> available_actions { get; set; }
    }

    public sealed class DeviceVerificationStatus
    {
        public bool http { get; set; }
        public bool radio { get; set; }
    }

    public sealed class DeviceEnrollmentModel
    {
        public long enrollment_id { get; set; }
        public string device_id { get; set; }
        public string action { get; set; }
        public string device_kind { get; set; }
        public string stage { get; set; }
        public int radio_address { get; set; }
        public int radio_key_id { get; set; }
        public int http_version { get; set; }
        public DateTimeOffset? configuration_issued_at { get; set; }
        public DateTimeOffset? http_verified_at { get; set; }
        public DateTimeOffset? radio_verified_at { get; set; }
        public DateTimeOffset? verified_at { get; set; }
        public DateTimeOffset? activated_at { get; set; }
    }

    public sealed class DeviceEnrollmentRequest
    {
        public string device_kind { get; set; }
    }

    public sealed class DeviceConfigurationRequest
    {
        public string reference { get; set; }
    }

    public sealed class DeviceReasonRequest
    {
        public string reason { get; set; }
    }
}
