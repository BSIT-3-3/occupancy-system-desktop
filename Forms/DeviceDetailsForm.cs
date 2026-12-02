using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public partial class DeviceDetailsForm : Form
    {
        private DeviceMonitoringService _service;
        private string _accessToken;
        private string _deviceId;

        public DeviceDetailsForm()
        {
            InitializeComponent();
        }

        public DeviceDetailsForm(DeviceMonitoringService service, string accessToken, string deviceId) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _accessToken = accessToken;
            _deviceId = deviceId ?? throw new ArgumentNullException(nameof(deviceId));
        }

        private async void DeviceDetailsForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || _service == null) return;
            await LoadDetailsAsync();
        }

        private async Task LoadDetailsAsync()
        {
            lblState.Text = "Loading device details...";
            try
            {
                Task<DeviceModel> detailTask = _service.GetDeviceDetailsAsync(_deviceId, _accessToken);
                Task<DeviceMonitoringStatusModel> statusTask = _service.GetDeviceStatusAsync(_deviceId, _accessToken);
                await Task.WhenAll(detailTask, statusTask);
                if (IsDisposed || Disposing) return;
                DeviceModel detail = detailTask.Result;
                DeviceMonitoringStatusModel status = statusTask.Result;
                if (detail == null || status == null || detail.device_id != _deviceId || status.device_id != _deviceId)
                    throw new InvalidOperationException("The device response is incomplete.");

                lblName.Text = string.IsNullOrWhiteSpace(detail.device_name) ? "Unnamed device" : detail.device_name;
                lblId.Text = detail.device_id;
                lblCode.Text = detail.device_code ?? "—";
                lblRoom.Text = detail.room == null ? "Unassigned" :
                    string.Join(" - ", new[] { detail.room.room_number, detail.room.room_name }
                        .Where(part => !string.IsNullOrWhiteSpace(part)));
                lblRegistration.Text = detail.registration_status ?? "Unknown";
                lblConnectivity.Text = status.current_status ?? "Unknown";
                lblConnectivity.ForeColor = string.Equals(status.current_status, "ONLINE", StringComparison.OrdinalIgnoreCase)
                    ? AppUiPalette.Green : string.Equals(status.current_status, "OFFLINE", StringComparison.OrdinalIgnoreCase)
                    ? AppUiPalette.Red : AppUiPalette.Muted;
                lblLastCommunication.Text = status.last_communication_at.HasValue
                    ? status.last_communication_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "Never";
                lblRegistered.Text = detail.registered_at.HasValue
                    ? detail.registered_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "Unknown";
                lblState.Text = "Current device information";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                lblState.Text = "Device details unavailable: " + error.Message;
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
