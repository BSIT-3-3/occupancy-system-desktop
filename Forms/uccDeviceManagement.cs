using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class uccDeviceManagement : UserControl
    {
        private readonly DeviceService _deviceService;
        private readonly RoomService _roomService;
        private readonly DeviceMonitoringService _monitoringService;
        private readonly IRealtimeService _realtimeService;
        private readonly List<DeviceModel> _devices = new List<DeviceModel>();
        private readonly List<RoomModel> _rooms = new List<RoomModel>();
        private readonly List<RoomModel> _availableRooms = new List<RoomModel>();
        private readonly ClientGridSort<DeviceManagementRow> _sort;
        private DeviceFormMode _mode = DeviceFormMode.View;
        private bool _isBusy;
        private bool _refreshDeferred;
        private string _selectionBeforeEdit;
        private bool _provisioningEnabled;
        private bool _physicalOnboardingEnabled;
        private bool _roomAssignmentLocked;

        private enum DeviceFormMode { View, Add, Edit }
        public bool HasOpenEditor => _mode != DeviceFormMode.View;

        public uccDeviceManagement()
        {
            InitializeComponent();
            _detailsButton.Click += btnDetails_Click;
            _provisioningButton.Click += btnProvisioning_Click;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1080, 660);
            dgvDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _pager.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            foreach (Control control in Controls)
            {
                if (control.Left >= 750 && control != dgvDevices)
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
        }

        public uccDeviceManagement(DeviceService deviceService, RoomService roomService,
            DeviceMonitoringService monitoringService = null,
            IRealtimeService realtimeService = null) : this()
        {
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _sort = new ClientGridSort<DeviceManagementRow>(dgvDevices, () => ApplyFilters(resetPage: true));




            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _monitoringService = monitoringService;
            _realtimeService = realtimeService;

            txtDeviceId.MaxLength = 20;
            txtDeviceCode.MaxLength = 50;
            txtDeviceName.MaxLength = 50;
            dgvDevices.AutoGenerateColumns = true;
            dgvDevices.ReadOnly = true;
            dtpCreatedAt.ShowCheckBox = true;
            cbStatusFilter.Items.AddRange(new object[] {
                "All devices", "Awaiting setup", "Registered", "Deactivated" });
            cbStatusFilter.SelectedIndex = 0;

            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;
            txtSearch.TextChanged += filterControls_Changed;
            cbStatusFilter.SelectedIndexChanged += filterControls_Changed;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnAdd.Text = "Add Device";
            btnEdit.Text = "Edit Device";
            btnDelete.Text = "Deactivate";
            UpdateControlStates();
        }

        private async void uccDeviceManagement_Load(object sender, EventArgs e)
        {
            if (_deviceService == null) return;
            await LoadDataAsync();
        }

        public async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        private async Task<bool> LoadDataAsync(string selectDeviceId = null,
            bool allowEditing = false, bool showErrors = true)
        {
            if (_isBusy || (_mode != DeviceFormMode.View && !allowEditing))
            {
                _refreshDeferred = true;
                return false;
            }
            selectDeviceId = selectDeviceId ?? SelectedDevice?.device_id;
            _isBusy = true;
            UpdateControlStates();
            try
            {
                var rooms = await _roomService.GetRoomsAsync(null);
                var devices = await _deviceService.GetDevicesAsync(null);
                var availableRooms = await _deviceService.GetAvailableRoomsAsync(null);
                var capabilities = await _deviceService.GetProvisioningCapabilitiesAsync();
                _provisioningEnabled = capabilities?.enabled == true;
                _physicalOnboardingEnabled = capabilities?.physical_activation_enabled == true;
                _rooms.Clear();
                _rooms.AddRange(rooms ?? new List<RoomModel>());
                _devices.Clear();
                _devices.AddRange(devices ?? new List<DeviceModel>());
                _availableRooms.Clear();
                _availableRooms.AddRange(availableRooms ?? new List<RoomModel>());
                BindRoomChoices();
                _mode = DeviceFormMode.View;
                _roomAssignmentLocked = false;
                ApplyFilters(selectDeviceId);
                _refreshDeferred = false;
                return true;
            }
            catch (Exception ex)
            {
                if (showErrors) ShowError(ex);
                return false;
            }
            finally
            {
                _isBusy = false;
                UpdateControlStates();
            }
        }

        private void BindRoomChoices(bool onlyEligible = false, string currentDeviceId = null)
        {
            IEnumerable<RoomModel> rooms = onlyEligible ? _availableRooms : _rooms;
            if (onlyEligible)
            {
                var currentDevice = string.IsNullOrWhiteSpace(currentDeviceId)
                    ? null
                    : _devices.FirstOrDefault(device =>
                        string.Equals(device.device_id, currentDeviceId, StringComparison.Ordinal));
                if (currentDevice?.room != null)
                {
                    var currentRoom = _rooms.FirstOrDefault(room => room.room_id == currentDevice.room_id);
                    if (currentRoom != null && !rooms.Any(room => room.room_id == currentRoom.room_id))
                    {
                        rooms = rooms.Concat(new[] { currentRoom });
                    }
                }
            }

            var choices = rooms
                .OrderBy(room => room.room_number, StringComparer.OrdinalIgnoreCase)
                .ThenBy(room => room.room_id)
                .Select(room => new RoomChoice
                {
                    RoomId = room.room_id,
                    DisplayName = room.room_number + " - " + room.room_name
                }).ToList();
            cbRoom.DataSource = null;
            cbRoom.DisplayMember = nameof(RoomChoice.DisplayName);
            cbRoom.ValueMember = nameof(RoomChoice.RoomId);
            cbRoom.DataSource = choices;
            cbRoom.SelectedIndex = -1;
        }

        private void ApplyFilters(string selectDeviceId = null, bool resetPage = false)
        {
            var search = txtSearch.Text.Trim();
            var statusFilter = cbStatusFilter.SelectedItem as string;
            string statusValue = statusFilter == "Awaiting setup" ? "PENDING"
                : statusFilter == "Registered" ? "REGISTERED"
                : statusFilter == "Deactivated" ? "DEACTIVATED" : null;
            var rows = _devices.Where(device =>
                    ((string.IsNullOrWhiteSpace(search) ||
                        Contains(device.device_id, search) ||
                        Contains(device.device_code, search) ||
                        Contains(device.device_name, search) ||
                        Contains(device.room?.room_number, search) ||
                        Contains(device.room?.room_name, search)) &&
                    (statusValue == null || string.Equals(device.registration_status,
                        statusValue, StringComparison.OrdinalIgnoreCase))))
                .Select(ToGridRow)
                .ToList();
            rows = _sort.Sort(rows);

            _pager.SetTotalItems(rows.Count, resetPage);
            if (!string.IsNullOrWhiteSpace(selectDeviceId))
            {
                int selectedIndex = rows.FindIndex(row =>
                    string.Equals(row.DeviceId, selectDeviceId, StringComparison.Ordinal));
                _pager.ShowItemAt(selectedIndex);
            }
            rows = rows.Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize).ToList();

            dgvDevices.SelectionChanged -= dgvDevices_SelectionChanged;
            dgvDevices.DataSource = null;
            dgvDevices.DataSource = rows;
            ConfigureGridColumns();
            _sort.ApplySortGlyph();
            dgvDevices.ClearSelection();
            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;
            ClearFields();
            if (!string.IsNullOrWhiteSpace(selectDeviceId))
            {
                foreach (DataGridViewRow row in dgvDevices.Rows)
                {
                    var item = row.DataBoundItem as DeviceManagementRow;
                    if (item == null || !string.Equals(item.DeviceId, selectDeviceId, StringComparison.Ordinal)) continue;
                    row.Selected = true;
                    if (row.Cells.Count > 0) dgvDevices.CurrentCell = row.Cells[0];
                    break;
                }
            }
            UpdateControlStates();
        }

        private static DeviceManagementRow ToGridRow(DeviceModel device)
        {
            return new DeviceManagementRow
            {
                DeviceId = device.device_id,
                DeviceCode = device.device_code,
                DeviceName = device.device_name ?? string.Empty,
                Room = device.room == null
                    ? device.room_id.ToString(CultureInfo.InvariantCulture) + " (Room unavailable)"
                    : device.room.room_number + " - " + device.room.room_name +
                        (device.room.is_active ? string.Empty : " (Inactive)"),
                RegistrationStatus = DisplayStatus(device.registration_status),
                RegisteredAt = device.registered_at.HasValue
                    ? device.registered_at.Value.ToLocalTime().ToString("g", CultureInfo.CurrentCulture)
                    : "—"
            };
        }

        private void ConfigureGridColumns()
        {
            if (dgvDevices.Columns.Count == 0) return;
            dgvDevices.Columns[nameof(DeviceManagementRow.DeviceId)].HeaderText = "Device ID";
            dgvDevices.Columns[nameof(DeviceManagementRow.DeviceCode)].HeaderText = "Device Code";
            dgvDevices.Columns[nameof(DeviceManagementRow.DeviceName)].HeaderText = "Device Name";
            dgvDevices.Columns[nameof(DeviceManagementRow.Room)].HeaderText = "Room";
            dgvDevices.Columns[nameof(DeviceManagementRow.RegistrationStatus)].HeaderText = "Status";
            dgvDevices.Columns[nameof(DeviceManagementRow.RegisteredAt)].HeaderText = "Registered At";
        }

        private static bool Contains(string value, string term)
        {
            return !string.IsNullOrEmpty(value) && value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string DisplayStatus(string status)
        {
            return status == "PENDING" ? "Awaiting setup"
                : status == "REGISTERED" ? "Registered"
                : status == "DEACTIVATED" ? "Deactivated" : status ?? "Unknown";
        }

        private DeviceModel SelectedDevice
        {
            get
            {
                var row = dgvDevices.SelectedRows.Count == 0
                    ? null
                    : dgvDevices.SelectedRows[0].DataBoundItem as DeviceManagementRow;
                return row == null ? null : _devices.FirstOrDefault(device => device.device_id == row.DeviceId);
            }
        }

        private void dgvDevices_SelectionChanged(object sender, EventArgs e)
        {
            if (_mode != DeviceFormMode.View) return;
            var selected = SelectedDevice;
            if (selected == null) ClearFields();
            else ShowDevice(selected);
            UpdateControlStates();
        }

        private void ShowDevice(DeviceModel device)
        {
            txtDeviceId.Text = device.device_id;
            txtDeviceCode.Text = device.device_code;
            txtDeviceName.Text = device.device_name ?? string.Empty;
            SetDisplayStatus(device.registration_status);
            if (device.registered_at.HasValue)
            {
                dtpCreatedAt.Value = device.registered_at.Value.LocalDateTime;
                dtpCreatedAt.Checked = true;
            }
            else
            {
                dtpCreatedAt.Checked = false;
            }
            cbRoom.SelectedValue = device.room_id;
        }

        private void SetDisplayStatus(string status)
        {
            cbStatus.Items.Clear();
            cbStatus.Items.Add(DisplayStatus(status));
            cbStatus.SelectedIndex = 0;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (_isBusy || !await LoadDataAsync()) return;
            if (!_provisioningEnabled || !_physicalOnboardingEnabled)
            {
                ShowValidationError("Physical Room Node setup is not enabled on the backend.");
                return;
            }
            _selectionBeforeEdit = SelectedDevice?.device_id;
            BindRoomChoices(onlyEligible: true);
            dgvDevices.ClearSelection();
            ClearFields();
            cbStatus.Items.Clear();
            cbStatus.Items.Add("Awaiting setup");
            cbStatus.SelectedIndex = 0;
            _mode = DeviceFormMode.Add;
            UpdateControlStates();
            txtDeviceId.Focus();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            var selected = SelectedDevice;
            if (_isBusy || selected == null) return;
            var deviceId = selected.device_id;
            if (!await LoadDataAsync(deviceId)) return;
            selected = _devices.FirstOrDefault(device => string.Equals(device.device_id, deviceId, StringComparison.Ordinal));
            if (selected == null)
            {
                MessageBox.Show(this, "The selected device is no longer available. Refresh the list and try again.",
                    "Device Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var setup = _provisioningEnabled
                    ? await _deviceService.GetProvisioningStatusAsync(deviceId) : null;
                _roomAssignmentLocked = !string.IsNullOrEmpty(setup?.device_kind);
            }
            catch (Exception error)
            {
                ShowError(error);
                return;
            }
            _selectionBeforeEdit = deviceId;
            BindRoomChoices(onlyEligible: true, currentDeviceId: deviceId);
            ShowDevice(selected);
            _mode = DeviceFormMode.Edit;
            UpdateControlStates();
            txtDeviceCode.Focus();
        }


        private bool ValidateForm()
        {
            if (_mode == DeviceFormMode.Add && string.IsNullOrWhiteSpace(txtDeviceId.Text))
            {
                ShowValidationError("Device ID is required.");
                txtDeviceId.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtDeviceCode.Text))
            {
                ShowValidationError("Device code is required.");
                txtDeviceCode.Focus();
                return false;
            }
            if (cbRoom.SelectedValue == null || !(cbRoom.SelectedValue is int))
            {
                ShowValidationError("Select an active room for this device.");
                cbRoom.Focus();
                return false;
            }
            return true;
        }

        private void ShowValidationError(string message)
        {
            MessageBox.Show(this, message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


        private void ClearFields()
        {
            txtDeviceId.Clear();
            txtDeviceCode.Clear();
            txtDeviceName.Clear();
            cbStatus.Items.Clear();
            dtpCreatedAt.Checked = false;
            cbRoom.SelectedIndex = -1;
        }

        private void filterControls_Changed(object sender, EventArgs e)
        {
            if (_mode == DeviceFormMode.View) ApplyFilters(resetPage: true);
        }

        private void UpdateControlStates()
        {
            var editing = _mode != DeviceFormMode.View;
            var selected = SelectedDevice != null;
            var busy = _isBusy;
            dgvDevices.Enabled = !busy && !editing;
            txtSearch.Enabled = !busy && !editing;
            cbStatusFilter.Enabled = !busy && !editing;
            _pager.Enabled = !busy && !editing;
            btnAdd.Visible = !editing;
            btnAdd.Enabled = !busy && !editing && _provisioningEnabled && _physicalOnboardingEnabled;
            btnEdit.Visible = !editing && selected;
            btnEdit.Enabled = !busy && !editing && selected;
            _detailsButton.Visible = !editing && selected && _monitoringService != null;
            _detailsButton.Enabled = !busy && !editing && selected;
            bool canDeactivate = selected &&
                string.Equals(SelectedDevice?.registration_status, "REGISTERED",
                    StringComparison.OrdinalIgnoreCase);
            btnDelete.Visible = !editing && canDeactivate;
            btnDelete.Enabled = !busy && !editing && selected &&
                canDeactivate;
            _provisioningButton.Enabled = !busy && !editing && selected && _provisioningEnabled;
            _provisioningButton.Visible = !editing && selected && _provisioningEnabled &&
                !string.Equals(SelectedDevice?.registration_status, "DEACTIVATED",
                    StringComparison.OrdinalIgnoreCase);
            _provisioningButton.Text = string.Equals(SelectedDevice?.registration_status,
                "REGISTERED", StringComparison.OrdinalIgnoreCase)
                ? "Check Connection" : "Set Up Device";
            btnSave.Visible = editing;
            btnCancel.Visible = editing;
            btnSave.Enabled = !busy && editing;
            btnCancel.Enabled = !busy && editing;
            lblPageDescription.Text = _mode == DeviceFormMode.Add
                ? "Choose the room now. Its assignment is fixed after registration."
                : _mode == DeviceFormMode.Edit && _roomAssignmentLocked
                    ? "Room assignment is fixed for this device. Update its name or code here."
                    : "Register and manage Room Node devices.";
            txtDeviceId.Enabled = !busy && _mode == DeviceFormMode.Add;
            txtDeviceCode.Enabled = !busy && editing;
            txtDeviceName.Enabled = !busy && editing;
            cbRoom.Enabled = !busy && editing && !_roomAssignmentLocked;
            cbStatus.Enabled = false;
            label4.Visible = !editing;
            dtpCreatedAt.Visible = !editing;
            dtpCreatedAt.Enabled = false;
        }

        private void ShowError(Exception exception)
        {
            if (exception is AuthenticationSessionEndedException || IsDisposed || Disposing) return;
            var apiException = exception as ApiException;
            var message = apiException != null ? apiException.GetDisplayMessage() : exception.Message;
            MessageBox.Show(this, message, "Device Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private sealed class RoomChoice
        {
            public int RoomId { get; set; }
            public string DisplayName { get; set; }
        }

        private async void btnDelete_Click_1(object sender, EventArgs e)
        {
            var selected = SelectedDevice;
            if (_isBusy || selected == null) return;
            _isBusy = true;
            UpdateControlStates();
            try
            {
                DeviceProvisioningStatus setup = null;
                if (_provisioningEnabled)
                    setup = await _deviceService.GetProvisioningStatusAsync(selected.device_id);
                if (setup != null && new[] {
                    "REQUESTED", "STAGED", "CONFIGURATION_ISSUED", "VERIFIED" }
                    .Contains(setup.enrollment_stage))
                {
                    MessageBox.Show(this, "Finish or cancel the current setup before deactivating this device.",
                        "Device Management", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (setup != null && string.IsNullOrEmpty(setup.device_kind) &&
                    (setup.active_http_version.HasValue || setup.active_radio_key_version.HasValue))
                {
                    MessageBox.Show(this, "This device has credentials without a setup profile. Contact the system administrator before deactivation.",
                        "Device Management", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string reason = null;
                if (setup != null && !string.IsNullOrEmpty(setup.device_kind))
                {
                    reason = PromptDeactivationReason();
                    if (reason == null) return;
                }
                else if (MessageBox.Show(this,
                        "Deactivate device " + selected.device_id + "? Its history will be preserved.",
                        "Confirm deactivation", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes) return;
                if (reason == null)
                    await _deviceService.DeactivateDeviceAsync(selected.device_id, null);
                else
                    await _deviceService.RevokeCredentialsAsync(selected.device_id, reason);
                _isBusy = false;
                bool refreshed = await LoadDataAsync(selected.device_id, showErrors: false);
                MessageBox.Show(this, refreshed ? "Device deactivated successfully." :
                    "Device deactivated, but the list could not be refreshed. Reopen this page to reload it.",
                    "Device Management", MessageBoxButtons.OK, refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                _isBusy = false;
                UpdateControlStates();
            }
        }

        private string PromptDeactivationReason()
        {
            using (var dialog = new ActionReasonForm("Deactivate Room Node",
                "This device will stop reporting until it is activated again.",
                "Deactivate", true, true))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return null;
                return dialog.Reason;
            }
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            var selected = SelectedDevice;
            if (_isBusy || selected == null || _monitoringService == null) return;
            using (var dialog = new DeviceDetailsForm(
                _monitoringService, selected.device_id, _realtimeService))
                dialog.ShowDialog(this);
        }

        private async void btnSave_Click_1(object sender, EventArgs e)
        {
            if (_isBusy || !ValidateForm()) return;
            var roomId = (int)cbRoom.SelectedValue;
            bool creating = _mode == DeviceFormMode.Add;
            string savedDeviceId = creating ? txtDeviceId.Text.Trim() : SelectedDevice?.device_id;
            _isBusy = true;
            UpdateControlStates();
            bool saved = false;
            try
            {
                if (_mode == DeviceFormMode.Add)
                {
                    var request = new DeviceCreateRequest
                    {
                        device_id = txtDeviceId.Text.Trim(),
                        device_code = txtDeviceCode.Text.Trim(),
                        device_name = txtDeviceName.Text.Trim(),
                        room_id = roomId,
                        device_kind = "PHYSICAL"
                    };
                    await _deviceService.CreateDeviceAsync(request, null);
                    saved = true;
                }
                else if (_mode == DeviceFormMode.Edit)
                {
                    var selected = SelectedDevice;
                    if (selected == null) return;
                    var request = new DeviceUpdateRequest
                    {
                        device_code = txtDeviceCode.Text.Trim(),
                        device_name = txtDeviceName.Text.Trim(),
                        room_id = roomId
                    };
                    await _deviceService.UpdateDeviceAsync(selected.device_id, request, null);
                    saved = true;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                _isBusy = false;
                UpdateControlStates();
            }
            if (!saved || IsDisposed || Disposing) return;
            _mode = DeviceFormMode.View;
            bool refreshed = await LoadDataAsync(savedDeviceId, showErrors: false);
            string message = refreshed ?
                (creating ? "Room Node added. Select Set Up Device to provision it."
                    : "Device updated successfully.") :
                "Device saved, but the list could not be refreshed. Reopen this page to reload it.";
            MessageBox.Show(this, message, "Device Management", MessageBoxButtons.OK,
                refreshed ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private async void btnCancel_Click_1(object sender, EventArgs e)
        {
            if (_isBusy || _mode == DeviceFormMode.View) return;
            _mode = DeviceFormMode.View;
            if (_refreshDeferred)
            {
                if (!await LoadDataAsync(_selectionBeforeEdit)) ApplyFilters(_selectionBeforeEdit);
                return;
            }
            ApplyFilters(_selectionBeforeEdit);
            UpdateControlStates();
        }

        private async void btnProvisioning_Click(object sender, EventArgs e)
        {
            var selected = SelectedDevice;
            if (_isBusy || !_provisioningEnabled || selected == null) return;
            using (var dialog = new DeviceProvisioningForm(_deviceService, selected.device_id))
            {
                dialog.ShowDialog(this);
            }
            if (!IsDisposed && !Disposing)
                await LoadDataAsync(selected.device_id, showErrors: false);
        }
    }
}
