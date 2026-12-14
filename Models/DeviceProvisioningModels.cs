using System;
using System.Collections.Generic;

namespace OccupancyMonitor.Models
{
    public sealed class DeviceProvisioningCapabilities
    {
        public bool enabled { get; set; }
        public string new_device_status { get; set; }
        public bool physical_activation_enabled { get; set; }
    }

    public sealed class DeviceProvisioningStatus
    {
        public string device_id { get; set; }
        public DeviceRoomModel room { get; set; }
        public string registration_status { get; set; }
        public string device_kind { get; set; }
        public bool physical_onboarding_enabled { get; set; }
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

    public sealed class PhysicalUsbPortsResponse
    {
        public List<PhysicalUsbPort> ports { get; set; }
    }

    public sealed class PhysicalUsbPort
    {
        public string port { get; set; }
        public string description { get; set; }
        public string DisplayName => port + " - " + description;
    }

    public sealed class PhysicalUsbInstallResponse
    {
        public string device_id { get; set; }
        public long enrollment_id { get; set; }
        public bool radio_verified { get; set; }
        public bool gateway_configuration_ready { get; set; }
        public string next_step { get; set; }
    }

    public sealed class PhysicalConnectionStatus
    {
        public string device_id { get; set; }
        public bool manifest_ready { get; set; }
        public bool manifest_conflict { get; set; }
        public bool gateway_reporting { get; set; }
        public bool gateway_loaded { get; set; }
        public string device_status { get; set; }
        public DateTimeOffset? last_communication_at { get; set; }
    }
}
