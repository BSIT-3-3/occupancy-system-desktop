using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public sealed partial class DeviceProvisioningForm : Form
    {
        private readonly DeviceService _service;
        private readonly string _deviceId;
        private readonly Timer _refreshTimer;
        private DeviceProvisioningStatus _status;
        private PhysicalConnectionStatus _connection;
        private bool _connectionUnavailable;
        private bool _busy;
        private bool _stale;
        private string _pendingAction;
        private string _pendingKey;

        public DeviceProvisioningForm()
        {
            InitializeComponent();
        }

        public DeviceProvisioningForm(DeviceService service, string deviceId) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _deviceId = deviceId ?? throw new ArgumentNullException(nameof(deviceId));
            Text = "Set Up Room Node - " + deviceId;
            _usbPorts.SelectedIndexChanged += (sender, args) => UpdateButtons();
            _provision.Click += async (sender, args) => await StartEnrollmentAsync();
            _resume.Click += async (sender, args) => await MutateAsync(() => _service.ResumeEnrollmentAsync(
                    _deviceId, _status.enrollment.enrollment_id));
            _usbInstall.Click += async (sender, args) => await InstallUsbAsync();
            _activate.Click += async (sender, args) => await ActivateAsync();
            _cancel.Click += async (sender, args) => await CancelAsync();
            _checkConnection.Click += async (sender, args) => await CheckConnectionAsync();
            _refreshTimer = new Timer { Interval = 3000 };
            _refreshTimer.Tick += async (sender, args) => await RefreshStatusAsync(false);
            Load += async (sender, args) => {
                await RefreshStatusAsync(true);
                _refreshTimer.Start();
            };
            FormClosed += (sender, args) => _refreshTimer.Dispose();
            UpdateButtons();
        }

        private async Task RefreshStatusAsync(bool showError)
        {
            if (_busy || IsDisposed || Disposing) return;
            _busy = true;
            UpdateButtons();
            try
            {
                _status = await _service.GetProvisioningStatusAsync(_deviceId);
                if (IsDisposed || Disposing) return;
                _stale = false;
                _connection = null;
                _connectionUnavailable = false;
                if (_status.device_kind == "PHYSICAL" && _status.enrollment_stage == "ACTIVE")
                {
                    try { _connection = await _service.GetPhysicalConnectionAsync(_deviceId); }
                    catch (Exception) { _connectionUnavailable = true; }
                    if (IsDisposed || Disposing) return;
                }
                RenderStatus();
                if (NeedsUsbSelection()) await RefreshPortsAsync();
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                _stale = true;
                _notice.Text = "Status refresh failed. Actions are paused until authoritative status returns.";
                if (showError) ShowError(error);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed && !Disposing) UpdateButtons();
            }
        }

        private void RenderStatus()
        {
            if (_status == null) return;
            var room = _status.room == null ? "Unavailable" :
                _status.room.room_number + " — " + _status.room.room_name;
            if (_status.device_kind == "SIMULATED")
            {
                _details.Text = "Room Node: " + _status.device_id + Environment.NewLine +
                    "Room: " + room + Environment.NewLine +
                    "Registration: " + RegistrationLabel(_status.registration_status) +
                    Environment.NewLine + "Setup: Existing test device";
                _notice.Text = "This existing test device is preserved. Physical setup is unavailable for this record.";
                return;
            }
            var checks = _status.verification ?? new DeviceVerificationStatus();
            _details.Text =
                "Room Node: " + _status.device_id + Environment.NewLine +
                "Room: " + room + Environment.NewLine +
                "Registration: " + RegistrationLabel(_status.registration_status) +
                    Environment.NewLine +
                "Setup: " + StageLabel(_status.enrollment_stage) + Environment.NewLine +
                "Room Node USB verification: " + (checks.radio ? "Complete" : "Pending") +
                    Environment.NewLine +
                "Gateway credential verification: " + (checks.http ? "Complete" : "Pending") +
                    Environment.NewLine +
                "Setup issues: " + JoinReasons(_status.conflict_reasons);
            if (_status.conflict_reasons != null && _status.conflict_reasons.Count > 0)
                _notice.Text = "Setup is blocked. Resolve the issue shown above before continuing.";
            else if (_status.enrollment_stage == "ACTIVE" &&
                (!_status.active_http_version.HasValue ||
                 !_status.active_radio_key_version.HasValue ||
                 _status.registration_status != "REGISTERED"))
                _notice.Text = "This Room Node's active setup is incomplete. Contact the system administrator before using it for emergency testing.";
            else if (_status.enrollment_stage == "ACTIVE")
                _notice.Text = _connectionUnavailable
                    ? "Credentials are activated, but connection status could not be checked. Retry when the backend is available."
                    : _connection == null
                        ? "Credentials are activated. Checking the Gateway connection and first Room Node heartbeat."
                        : _connection.manifest_conflict
                            ? "Private Gateway configuration conflicts with this device. Contact the system operator; do not set up the hardware again."
                            : !_connection.manifest_ready
                                ? "Private Gateway configuration is missing. Select Check Connection to restore the verified configuration."
                                : !_connection.gateway_reporting
                                    ? "Gateway Bridge is not reporting. Check that the USB Gateway is connected and its Bridge process is running."
                                    : !_connection.gateway_loaded
                                        ? "Gateway Bridge is running but has not loaded this Room Node. Select Check Connection and wait for the next refresh."
                                        : _connection.device_status != "ONLINE"
                                            ? "Gateway has loaded this Room Node. Waiting for its first radio status. Check node power, antenna, and LoRa connection."
                                            : "Room Node is online and reporting through the Gateway.";
            else if (!_status.physical_onboarding_enabled)
                _notice.Text = "Physical Room Node setup is not enabled on the backend.";
            else if (_status.enrollment_stage == "REQUESTED")
                _notice.Text = "Next: select Continue Setup to finish preparing this Room Node's credentials.";
            else if (_status.enrollment_stage == "STAGED")
                _notice.Text = "Connect your Room Node by USB, select its detected port, then select Set Up Device.";
            else if (_status.enrollment_stage == "CONFIGURATION_ISSUED")
                _notice.Text = checks.radio
                    ? "Verifying the Gateway connection. Keep the Gateway Bridge running with the shared private device folder. If this stays pending, ask the system operator to check the Bridge."
                    : "USB setup was interrupted. Select the same Room Node and Set Up Device to retry safely.";
            else if (_status.enrollment_stage == "VERIFIED")
                _notice.Text = "USB and Gateway verification are complete. Select Activate to finish setup.";
            else if (_status.enrollment_stage == "FAILED" || _status.enrollment_stage == "CANCELLED")
                _notice.Text = "The previous setup stopped. Select Provision Device if a new setup is available.";
            else
                _notice.Text = "Next: select Provision Device to prepare this physical Room Node.";
        }

        private static string RegistrationLabel(string value)
        {
            return value == "PENDING" ? "Awaiting setup"
                : value == "REGISTERED" ? "Registered"
                : value == "DEACTIVATED" ? "Deactivated" : value ?? "Unknown";
        }

        private static string StageLabel(string value)
        {
            return value == "REQUESTED" ? "Preparing credentials"
                : value == "STAGED" ? "Ready for USB setup"
                : value == "CONFIGURATION_ISSUED" ? "Verifying Gateway connection"
                : value == "VERIFIED" ? "Ready to activate"
                : value == "ACTIVE" ? "Active"
                : value == "FAILED" || value == "CANCELLED" ? "Stopped" : "Not started";
        }

        private static string JoinReasons(System.Collections.Generic.List<string> values)
        {
            return values == null || values.Count == 0 ? "None" : string.Join(", ", values);
        }

        private void UpdateButtons()
        {
            var actions = _status?.available_actions;
            bool physical = _status != null &&
                (_status.device_kind == null || _status.device_kind == "PHYSICAL");
            bool known = !_stale && physical && actions != null;
            Func<string, bool> allowed = action => known && actions.Contains(action);
            _provision.Visible = allowed("ENROLL") && _status.physical_onboarding_enabled;
            _resume.Visible = allowed("RESUME") && _status.enrollment != null;
            bool usb = NeedsUsbSelection() && known;
            _usbPrompt.Visible = usb;
            _usbPorts.Visible = usb;
            _usbPorts.Enabled = usb && !_busy;
            _usbInstall.Visible = usb;
            _activate.Visible = allowed("ACTIVATE") && _status.enrollment != null &&
                _status.verification?.http == true && _status.verification?.radio == true;
            _cancel.Visible = allowed("CANCEL") && _status.enrollment != null;
            _checkConnection.Visible = known && _status.enrollment_stage == "ACTIVE" &&
                (_connection == null || !_connection.manifest_ready ||
                 !_connection.gateway_loaded || _connection.device_status != "ONLINE");
            foreach (var button in new[] {
                _provision, _resume, _usbInstall, _activate, _cancel, _checkConnection })
                button.Enabled = !_busy && button.Visible;
            _usbInstall.Enabled = !_busy && usb && _usbPorts.SelectedItem is PhysicalUsbPort;
        }

        private bool NeedsUsbSelection()
        {
            return _status?.device_kind == "PHYSICAL" &&
                (_status.enrollment_stage == "STAGED" ||
                 _status.enrollment_stage == "CONFIGURATION_ISSUED" &&
                 _status.verification?.http != true);
        }

        private async Task RefreshPortsAsync()
        {
            string selected = (_usbPorts.SelectedItem as PhysicalUsbPort)?.port;
            try
            {
                var response = await _service.GetPhysicalUsbPortsAsync();
                if (IsDisposed || Disposing) return;
                _usbPorts.Items.Clear();
                foreach (var item in response?.ports ?? new System.Collections.Generic.List<PhysicalUsbPort>())
                    _usbPorts.Items.Add(item);
                foreach (PhysicalUsbPort item in _usbPorts.Items)
                    if (item.port == selected) { _usbPorts.SelectedItem = item; break; }
                if (_usbPorts.Items.Count == 1 && _usbPorts.SelectedIndex < 0)
                    _usbPorts.SelectedIndex = 0;
                if (_usbPorts.Items.Count == 0)
                    _notice.Text = "Connect your Room Node by USB. Check its cable and driver if no device appears.";
            }
            catch (Exception error)
            {
                if (!IsDisposed && !Disposing)
                    _notice.Text = "USB device detection failed: " + error.Message;
            }
        }

        private async Task InstallUsbAsync()
        {
            var port = _usbPorts.SelectedItem as PhysicalUsbPort;
            if (_busy || _stale || !NeedsUsbSelection() || port == null) return;
            if (!Confirm("Install this Room Node's private configuration on " + port.DisplayName +
                "? Check the connected hardware before continuing.")) return;
            _busy = true;
            _notice.Text = "Setting up device. Keep the USB cable connected...";
            UpdateButtons();
            try
            {
                var result = await _service.InstallPhysicalUsbAsync(_deviceId, port.port);
                if (!IsDisposed && !Disposing)
                    _notice.Text = result.radio_verified
                        ? "Room Node verified. Waiting for Gateway verification."
                        : "Room Node setup is incomplete. Check its status before retrying.";
            }
            catch (Exception error)
            {
                if (!IsDisposed && !Disposing) ShowError(error);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed && !Disposing) UpdateButtons();
            }
            await RefreshStatusAsync(false);
        }

        private async Task StartEnrollmentAsync()
        {
            if (_status == null || !_status.physical_onboarding_enabled ||
                _status.device_kind == "SIMULATED") return;
            if (!Confirm("Prepare credentials for this physical Room Node? You will install them through USB; no key is shown in the desktop.")) return;
            var key = PendingKey("ENROLL");
            await MutateAsync(() => _service.StartEnrollmentAsync(_deviceId, "PHYSICAL", key),
                              clearPendingOnSuccess: true);
        }

        private async Task ActivateAsync()
        {
            if (!Confirm("Activate these verified device credentials?")) return;
            long enrollmentId = _status.enrollment.enrollment_id;
            if (await MutateAsync(() => _service.ActivateEnrollmentAsync(_deviceId, enrollmentId))
                && !IsDisposed && !Disposing)
                MessageBox.Show(this, "Credentials activated. The Room Node will show online after its first verified heartbeat.", "Room Node Setup",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task CheckConnectionAsync()
        {
            if (_busy || _stale || _status?.enrollment_stage != "ACTIVE") return;
            _busy = true;
            _notice.Text = "Checking the Gateway and Room Node connection...";
            UpdateButtons();
            try
            {
                _connection = await _service.EnsurePhysicalGatewayAsync(_deviceId);
                _connectionUnavailable = false;
                if (!IsDisposed && !Disposing) RenderStatus();
            }
            catch (Exception error)
            {
                if (!IsDisposed && !Disposing) ShowError(error);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed && !Disposing) UpdateButtons();
            }
            await RefreshStatusAsync(false);
        }


        private async Task CancelAsync()
        {
            string reason = PromptReason("Cancel Room Node setup");
            if (reason == null) return;
            long enrollmentId = _status.enrollment.enrollment_id;
            await MutateAsync(() => _service.CancelEnrollmentAsync(_deviceId, enrollmentId, reason));
            _pendingAction = null;
            _pendingKey = null;
        }


        private string PendingKey(string action)
        {
            if (_pendingAction != action || string.IsNullOrEmpty(_pendingKey))
            {
                _pendingAction = action;
                _pendingKey = Guid.NewGuid().ToString("N");
            }
            return _pendingKey;
        }

        private async Task<bool> MutateAsync(Func<Task> operation, bool clearPendingOnSuccess = false)
        {
            if (_busy || _stale) return false;
            _busy = true;
            UpdateButtons();
            bool success = false;
            try
            {
                await operation();
                success = true;
                if (clearPendingOnSuccess)
                {
                    _pendingAction = null;
                    _pendingKey = null;
                }
            }
            catch (Exception error)
            {
                if (!IsDisposed && !Disposing) ShowError(error);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed && !Disposing) UpdateButtons();
            }
            await RefreshStatusAsync(false);
            return success;
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Room Node Setup",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private string PromptReason(string title)
        {
            using (var dialog = new ActionReasonForm(title,
                "Provide a reason for this Room Node setup change.", "Continue", true, false))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return null;
                return dialog.Reason;
            }
        }

        private void ShowError(Exception error)
        {
            if (error is AuthenticationSessionEndedException) return;
            var api = error as ApiException;
            string message = api == null ? error.Message : api.GetDisplayMessage();
            if (error is HttpRequestException && api == null)
                message = "The request outcome is uncertain. Refresh status before deliberately retrying; enrollment retries reuse the original operation key.";
            MessageBox.Show(this, message, "Room Node Setup",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
