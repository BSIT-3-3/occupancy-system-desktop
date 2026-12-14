using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services.Realtime;

namespace OccupancyMonitor.Forms
{
    public partial class DeviceDetailsForm : Form
    {
        private DeviceMonitoringService _service;
        private string _deviceId;
        private IRealtimeService _realtimeService;
        private bool _loading;
        private bool _reloadPending;

        public DeviceDetailsForm()
        {
            InitializeComponent();
            Text = "Room Node Details";
            lblTitle.Text = "Room Node Details";
        }

        public DeviceDetailsForm(DeviceMonitoringService service, string deviceId,
            IRealtimeService realtimeService = null) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _deviceId = deviceId ?? throw new ArgumentNullException(nameof(deviceId));
            _realtimeService = realtimeService;
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged += RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
                FormClosed += (sender, args) =>
                {
                    _realtimeService.DeviceStatusChanged -= RealtimeService_DeviceStatusChanged;
                    _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                };
            }
        }

        private async void DeviceDetailsForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || _service == null) return;
            await LoadDetailsAsync();
        }

        private async Task LoadDetailsAsync()
        {
            if (_loading)
            {
                _reloadPending = true;
                return;
            }
            _loading = true;
            try
            {
                do
                {
                    _reloadPending = false;
                    await LoadDetailsOnceAsync();
                }
                while (_reloadPending && !IsDisposed && !Disposing);
            }
            finally { _loading = false; }
        }

        private async Task LoadDetailsOnceAsync()
        {
            lblState.Text = "Loading device details...";
            try
            {
                Task<DeviceModel> detailTask = _service.GetDeviceDetailsAsync(_deviceId, null);
                Task<DeviceMonitoringStatusModel> statusTask = _service.GetDeviceStatusAsync(_deviceId, null);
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
                lblRegistration.Text = detail.registration_status == "PENDING" ? "Awaiting setup"
                    : detail.registration_status == "REGISTERED" ? "Registered"
                    : detail.registration_status == "DEACTIVATED" ? "Deactivated"
                    : detail.registration_status ?? "Unknown";
                lblConnectivity.Text = status.current_status ?? "Unknown";
                lblConnectivity.ForeColor = string.Equals(status.current_status, "ONLINE", StringComparison.OrdinalIgnoreCase)
                    ? AppUiPalette.Green : string.Equals(status.current_status, "OFFLINE", StringComparison.OrdinalIgnoreCase)
                    ? AppUiPalette.Red : AppUiPalette.Muted;
                lblLastCommunication.Text = status.last_communication_at.HasValue
                    ? status.last_communication_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "Never";
                lblRegistered.Text = detail.registered_at.HasValue
                    ? detail.registered_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "Unknown";
                lblState.Text = "Current Room Node information";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                lblState.Text = "Device details unavailable: " + error.Message;
            }
        }

        private void RealtimeService_DeviceStatusChanged(object sender,
            RealtimeEventReceivedEventArgs<DeviceStatusChangedData> args)
        {
            if (args?.Envelope?.data == null || !string.Equals(
                args.Envelope.data.device_id, _deviceId, StringComparison.OrdinalIgnoreCase)) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<object, RealtimeEventReceivedEventArgs<DeviceStatusChangedData>>(RealtimeService_DeviceStatusChanged), sender, args); }
                catch (InvalidOperationException) { }
                return;
            }
            Trace.TraceInformation("Device details received a connectivity transition for its device.");
            _ = LoadDetailsAsync();
        }

        private void RealtimeService_ConnectionRestored(object sender, RealtimeConnectionRestoredEventArgs args)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<object, RealtimeConnectionRestoredEventArgs>(RealtimeService_ConnectionRestored), sender, args); }
                catch (InvalidOperationException) { }
                return;
            }
            _ = LoadDetailsAsync();
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
