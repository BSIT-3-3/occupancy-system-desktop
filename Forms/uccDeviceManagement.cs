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
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class uccDeviceManagement : UserControl
    {
        private readonly DeviceService _deviceService;
        private readonly RoomService _roomService;
        private readonly List<DeviceModel> _devices = new List<DeviceModel>();
        private readonly List<RoomModel> _rooms = new List<RoomModel>();
        private readonly List<RoomModel> _availableRooms = new List<RoomModel>();
        private readonly ClientGridSort<DeviceManagementRow> _sort;
        private DeviceFormMode _mode = DeviceFormMode.View;
        private bool _isBusy;
        private bool _refreshDeferred;
        private string _selectionBeforeEdit;
        private bool _provisioningEnabled;
        private readonly KryptonComboBox _kindSelector;
        private readonly Label _kindLabel;
        private readonly Button _provisioningButton;

        private enum DeviceFormMode { View, Add, Edit }
        public bool HasOpenEditor => _mode != DeviceFormMode.View;

        public uccDeviceManagement()
        {
            InitializeComponent();
            _kindLabel = new Label { Text = "Node Kind:", AutoSize = true,
                Location = new Point(752, 296), Visible = false };
            _kindSelector = new KryptonComboBox { DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(831, 294), Size = new Size(165, 23), Visible = false };
            _kindSelector.Items.AddRange(new object[] { "SIMULATED", "PHYSICAL" });
            _kindSelector.SelectedIndex = 0;
            _kindSelector.SelectedIndexChanged += (sender, args) => UpdateControlStates();
            _provisioningButton = new Button { Text = "Provisioning…",
                Location = new Point(757, 552), Size = new Size(276, 36) };
            AppButtonStyle.Apply(_provisioningButton, AppButtonType.Secondary);
            _provisioningButton.Click += btnProvisioning_Click;
            Controls.Add(_kindLabel);
            Controls.Add(_kindSelector);
            Controls.Add(_provisioningButton);
            AutoScroll = true;
            AutoScrollMinSize = new Size(1080, 630);
            dgvDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _pager.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            foreach (Control control in Controls)
            {
                if (control.Left >= 750 && control != dgvDevices)
                    control.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
        }

        public uccDeviceManagement(DeviceService deviceService, RoomService roomService) : this()
        {
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _sort = new ClientGridSort<DeviceManagementRow>(dgvDevices, () => ApplyFilters(resetPage: true));




            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));

            txtDeviceId.MaxLength = 20;
            txtDeviceCode.MaxLength = 50;
            txtDeviceName.MaxLength = 50;
            dgvDevices.AutoGenerateColumns = true;
            dgvDevices.ReadOnly = true;
            dtpCreatedAt.ShowCheckBox = true;
            cbStatusFilter.Items.AddRange(new object[] { "All Statuses", "PENDING", "REGISTERED", "DEACTIVATED" });
            cbStatusFilter.SelectedIndex = 0;

            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;
            txtSearch.TextChanged += filterControls_Changed;
            cbStatusFilter.SelectedIndexChanged += filterControls_Changed;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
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
                _rooms.Clear();
                _rooms.AddRange(rooms ?? new List<RoomModel>());
                _devices.Clear();
                _devices.AddRange(devices ?? new List<DeviceModel>());
                _availableRooms.Clear();
                _availableRooms.AddRange(availableRooms ?? new List<RoomModel>());
                BindRoomChoices();
                _mode = DeviceFormMode.View;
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
                if (currentDevice?.room != null && currentDevice.room.is_active)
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
            var rows = _devices.Where(device =>
                    ((string.IsNullOrWhiteSpace(search) ||
                        Contains(device.device_id, search) ||
                        Contains(device.device_code, search) ||
                        Contains(device.device_name, search) ||
                        Contains(device.room?.room_number, search) ||
                        Contains(device.room?.room_name, search)) &&
                    (string.IsNullOrWhiteSpace(statusFilter) || statusFilter == "All Statuses" ||
                        string.Equals(device.registration_status, statusFilter, StringComparison.OrdinalIgnoreCase))))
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
                RegistrationStatus = device.registration_status,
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
            cbStatus.Items.AddRange(new object[] { "PENDING", "REGISTERED", "DEACTIVATED" });
            cbStatus.SelectedItem = status;
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (_isBusy || !await LoadDataAsync()) return;
            _selectionBeforeEdit = SelectedDevice?.device_id;
            BindRoomChoices(onlyEligible: true);
            dgvDevices.ClearSelection();
            ClearFields();
            cbStatus.Items.Clear();
            cbStatus.Items.Add(_provisioningEnabled ? "PENDING" : "REGISTERED");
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
            _selectionBeforeEdit = deviceId;
            BindRoomChoices(onlyEligible: true, currentDeviceId: deviceId);
            ShowDevice(selected);
            cbStatus.Items.Clear();
            cbStatus.Items.AddRange(new object[] {
                "Keep current (" + selected.registration_status + ")", "PENDING", "DEACTIVATED" });
            cbStatus.SelectedIndex = 0;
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
            _kindSelector.SelectedIndex = 0;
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
            btnAdd.Enabled = !busy && !editing;
            btnEdit.Enabled = !busy && !editing && selected;
            btnDelete.Enabled = !busy && !editing && selected &&
                !string.Equals(SelectedDevice?.registration_status, "DEACTIVATED", StringComparison.OrdinalIgnoreCase);
            _provisioningButton.Enabled = !busy && !editing && selected && _provisioningEnabled;
            _provisioningButton.Visible = _provisioningEnabled;
            btnSave.Enabled = !busy && editing;
            btnCancel.Enabled = !busy && editing;
            txtDeviceId.Enabled = !busy && _mode == DeviceFormMode.Add;
            txtDeviceCode.Enabled = !busy && editing;
            txtDeviceName.Enabled = !busy && editing;
            cbRoom.Enabled = !busy && editing;
            cbStatus.Enabled = !busy && _mode == DeviceFormMode.Edit;
            bool choosingKind = _provisioningEnabled && _mode == DeviceFormMode.Add;
            _kindLabel.Visible = choosingKind;
            _kindSelector.Visible = choosingKind;
            _kindSelector.Enabled = choosingKind && !busy;
            label4.Visible = !choosingKind;
            dtpCreatedAt.Visible = !choosingKind;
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
            if (MessageBox.Show(this, "Deactivate device " + selected.device_id + "? Its history will be preserved.",
                    "Confirm deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _isBusy = true;
            UpdateControlStates();
            try
            {
                await _deviceService.DeactivateDeviceAsync(selected.device_id, null);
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
                        device_kind = _provisioningEnabled ? _kindSelector.SelectedItem as string : null
                    };
                    await _deviceService.CreateDeviceAsync(request, null);
                    saved = true;
                }
                else if (_mode == DeviceFormMode.Edit)
                {
                    var selected = SelectedDevice;
                    if (selected == null) return;
                    var status = cbStatus.SelectedItem as string;
                    if (status == "PENDING" || status == "DEACTIVATED")
                    {
                        var requestWithStatus = new DeviceUpdateWithStatusRequest
                        {
                            device_code = txtDeviceCode.Text.Trim(),
                            device_name = txtDeviceName.Text.Trim(),
                            room_id = roomId,
                            registration_status = status
                        };
                        await _deviceService.UpdateDeviceWithStatusAsync(selected.device_id, requestWithStatus, null);
                    }
                    else
                    {
                        var request = new DeviceUpdateRequest
                        {
                            device_code = txtDeviceCode.Text.Trim(),
                            device_name = txtDeviceName.Text.Trim(),
                            room_id = roomId
                        };
                        await _deviceService.UpdateDeviceAsync(selected.device_id, request, null);
                    }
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
                (creating ? (_provisioningEnabled
                    ? "Device created as PENDING. Open Provisioning to configure and verify it."
                    : "Device registered successfully with REGISTERED status.") :
                    "Device updated successfully.") :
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
