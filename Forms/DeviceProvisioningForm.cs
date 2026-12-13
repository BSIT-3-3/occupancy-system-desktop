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
    public sealed class DeviceProvisioningForm : Form
    {
        private readonly DeviceService _service;
        private readonly string _deviceId;
        private readonly KryptonComboBox _kind;
        private readonly TextBox _details;
        private readonly Label _notice;
        private readonly Button _provision;
        private readonly Button _resume;
        private readonly Button _install;
        private readonly Button _activate;
        private readonly Button _rotate;
        private readonly Button _cancel;
        private readonly Button _revoke;
        private readonly Button _refresh;
        private readonly Timer _refreshTimer;
        private DeviceProvisioningStatus _status;
        private bool _busy;
        private bool _stale;
        private string _pendingAction;
        private string _pendingKey;

        public DeviceProvisioningForm(DeviceService service, string deviceId)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _deviceId = deviceId ?? throw new ArgumentNullException(nameof(deviceId));
            Text = "Device Provisioning — " + deviceId;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(760, 570);
            MinimumSize = new Size(680, 500);
            Font = new Font("Segoe UI", 9F);
            BackColor = Color.FromArgb(245, 248, 250);

            var title = new Label { Text = "Room Node provisioning", AutoSize = true,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 50, 61), Location = new Point(20, 16) };
            var kindLabel = new Label { Text = "Node kind", AutoSize = true,
                Location = new Point(22, 58) };
            _kind = new KryptonComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(95, 54), Size = new Size(160, 25) };
            _kind.Items.AddRange(new object[] { "SIMULATED", "PHYSICAL" });
            _kind.SelectedIndex = 0;
            _details = new TextBox { ReadOnly = true, Multiline = true, ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 9F), BackColor = Color.White,
                Location = new Point(20, 88), Size = new Size(700, 300),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            _notice = new Label { Text = "Loading authoritative provisioning status…",
                Location = new Point(20, 397), Size = new Size(700, 26),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor = Color.FromArgb(103, 118, 130) };
            var actions = new FlowLayoutPanel { Location = new Point(20, 426),
                Size = new Size(700, 90), WrapContents = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            _provision = AddButton(actions, "Provision Device", AppButtonType.Primary,
                async (sender, args) => await StartEnrollmentAsync());
            _resume = AddButton(actions, "Resume", AppButtonType.Secondary,
                async (sender, args) => await MutateAsync(() => _service.ResumeEnrollmentAsync(
                    _deviceId, _status.enrollment.enrollment_id)));
            _install = AddButton(actions, "Install on Simulator", AppButtonType.Primary,
                async (sender, args) => await InstallAsync());
            _activate = AddButton(actions, "Activate", AppButtonType.Primary,
                async (sender, args) => await ActivateAsync());
            _rotate = AddButton(actions, "Rotate Keys", AppButtonType.Secondary,
                async (sender, args) => await RotateAsync());
            _cancel = AddButton(actions, "Cancel Enrollment", AppButtonType.Secondary,
                async (sender, args) => await CancelAsync());
            _revoke = AddButton(actions, "Deactivate", AppButtonType.Danger,
                async (sender, args) => await DeactivateAsync());
            _refresh = AddButton(actions, "Refresh", AppButtonType.Secondary,
                async (sender, args) => await RefreshStatusAsync(true));
            Controls.AddRange(new Control[] { title, kindLabel, _kind, _details, _notice, actions });
            _refreshTimer = new Timer { Interval = 3000 };
            _refreshTimer.Tick += async (sender, args) => await RefreshStatusAsync(false);
            Load += async (sender, args) => {
                await RefreshStatusAsync(true);
                _refreshTimer.Start();
            };
            FormClosed += (sender, args) => _refreshTimer.Dispose();
            UpdateButtons();
        }

        private static Button AddButton(FlowLayoutPanel parent, string caption,
            AppButtonType style, EventHandler onClick)
        {
            var button = new Button { Text = caption, Width = 165, Height = 34,
                Margin = new Padding(0, 0, 8, 7) };
            AppButtonStyle.Apply(button, style);
            button.Click += onClick;
            parent.Controls.Add(button);
            return button;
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
                RenderStatus();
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
            if (!string.IsNullOrEmpty(_status.device_kind))
            {
                _kind.SelectedItem = _status.device_kind;
                _kind.Enabled = false;
            }
            else _kind.Enabled = true;
            var room = _status.room == null ? "Unavailable" :
                _status.room.room_number + " — " + _status.room.room_name;
            var checks = _status.verification ?? new DeviceVerificationStatus();
            _details.Text =
                "Device: " + _status.device_id + Environment.NewLine +
                "Room: " + room + Environment.NewLine +
                "Kind: " + (_status.device_kind ?? "Not selected") + Environment.NewLine +
                "Registration: " + _status.registration_status + Environment.NewLine +
                "Enrollment: " + (_status.enrollment_stage ?? "Not started") + Environment.NewLine +
                "Radio address: " + (_status.radio_address?.ToString() ?? "Not assigned") + Environment.NewLine +
                "Active HTTP version: " + (_status.active_http_version?.ToString() ?? "None") + Environment.NewLine +
                "Active radio key version: " + (_status.active_radio_key_version?.ToString() ?? "None") + Environment.NewLine +
                "Authenticated verification: HTTP " + (checks.http ? "Yes" : "No") +
                ", radio " + (checks.radio ? "Yes" : "No") + Environment.NewLine +
                "EM1 device eligibility: " + (_status.em1_eligible ? "Eligible" : "Not yet eligible") +
                Environment.NewLine + "Missing: " + JoinReasons(_status.missing_requirements) +
                Environment.NewLine + "Conflicts: " + JoinReasons(_status.conflict_reasons);
            _notice.Text = _status.device_kind == "PHYSICAL"
                ? "Physical onboarding and transmission remain disabled pending hardware qualification."
                : _status.enrollment_stage == "CONFIGURATION_ISSUED"
                    ? "Waiting for authenticated HTTP and radio proof from the running simulator."
                    : _status.enrollment_stage == "VERIFIED"
                        ? "Simulator proof verified. Administrator activation is required."
                        : _status.enrollment_stage == "ACTIVE"
                            ? "Active credentials are in use; EM1 eligibility is shown above."
                            : "Select an available action. Keys are never displayed here.";
        }

        private static string JoinReasons(System.Collections.Generic.List<string> values)
        {
            return values == null || values.Count == 0 ? "None" : string.Join(", ", values);
        }

        private void UpdateButtons()
        {
            var actions = _status?.available_actions;
            bool ready = !_busy && !_stale && actions != null;
            Func<string, bool> allowed = action => ready && actions.Contains(action);
            _provision.Enabled = allowed("ENROLL") && (_kind.SelectedItem as string) == "SIMULATED";
            _resume.Enabled = allowed("RESUME") && _status.enrollment != null;
            _install.Enabled = allowed("ISSUE_CONFIGURATION") && _status.enrollment != null;
            _activate.Enabled = allowed("ACTIVATE") && _status.enrollment != null;
            _rotate.Enabled = allowed("ROTATE");
            _cancel.Enabled = allowed("CANCEL") && _status.enrollment != null;
            _revoke.Enabled = allowed("REVOKE");
            _refresh.Enabled = !_busy;
        }

        private async Task StartEnrollmentAsync()
        {
            if (!Confirm("Provision this simulated Room Node? The simulator will receive private configuration after you select Install.")) return;
            var key = PendingKey("ENROLL");
            await MutateAsync(() => _service.StartEnrollmentAsync(_deviceId, "SIMULATED", key),
                              clearPendingOnSuccess: true);
        }

        private async Task InstallAsync()
        {
            if (!Confirm("Authorize local simulator configuration installation? Verification still requires the running node to prove possession.")) return;
            long enrollmentId = _status.enrollment.enrollment_id;
            await MutateAsync(() => _service.IssueConfigurationAsync(_deviceId, enrollmentId,
                "desktop-simulator-" + enrollmentId));
        }

        private async Task ActivateAsync()
        {
            if (!Confirm("Activate these verified simulated credentials?")) return;
            long enrollmentId = _status.enrollment.enrollment_id;
            await MutateAsync(() => _service.ActivateEnrollmentAsync(_deviceId, enrollmentId));
        }

        private async Task RotateAsync()
        {
            if (!Confirm("Stage new HTTP and radio keys? Current keys remain active until verification and activation.")) return;
            var key = PendingKey("ROTATE");
            await MutateAsync(() => _service.RotateCredentialsAsync(_deviceId, key),
                              clearPendingOnSuccess: true);
        }

        private async Task CancelAsync()
        {
            string reason = PromptReason("Cancel incomplete enrollment");
            if (reason == null) return;
            long enrollmentId = _status.enrollment.enrollment_id;
            await MutateAsync(() => _service.CancelEnrollmentAsync(_deviceId, enrollmentId, reason));
            _pendingAction = null;
            _pendingKey = null;
        }

        private async Task DeactivateAsync()
        {
            string reason = PromptReason("Deactivate device and revoke active credentials");
            if (reason == null) return;
            await MutateAsync(() => _service.RevokeCredentialsAsync(_deviceId, reason));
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

        private async Task MutateAsync(Func<Task> operation, bool clearPendingOnSuccess = false)
        {
            if (_busy || _stale) return;
            _busy = true;
            UpdateButtons();
            try
            {
                await operation();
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
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "Device Provisioning",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private string PromptReason(string title)
        {
            using (var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent,
                Size = new Size(430, 190), FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false, Font = Font })
            {
                var label = new Label { Text = "Reason or notes (required):", AutoSize = true,
                    Location = new Point(16, 18) };
                var input = new KryptonTextBox { Location = new Point(16, 47),
                    Size = new Size(385, 25), MaxLength = 500 };
                var ok = new Button { Text = "Continue", Location = new Point(214, 100),
                    Width = 90, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Cancel", Location = new Point(311, 100),
                    Width = 90, DialogResult = DialogResult.Cancel };
                AppButtonStyle.Apply(ok, AppButtonType.Primary);
                AppButtonStyle.Apply(cancel);
                dialog.Controls.AddRange(new Control[] { label, input, ok, cancel });
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                if (dialog.ShowDialog(this) != DialogResult.OK) return null;
                if (!string.IsNullOrWhiteSpace(input.Text)) return input.Text.Trim();
                MessageBox.Show(this, "Enter a reason before continuing.",
                    "Device Provisioning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }

        private void ShowError(Exception error)
        {
            if (error is AuthenticationSessionEndedException) return;
            var api = error as ApiException;
            string message = api == null ? error.Message : api.GetDisplayMessage();
            if (error is HttpRequestException && api == null)
                message = "The request outcome is uncertain. Refresh status before deliberately retrying; enrollment retries reuse the original operation key.";
            MessageBox.Show(this, message, "Device Provisioning",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
