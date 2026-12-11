using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services.Realtime;

namespace OccupancyMonitor.Forms
{
    public partial class ucDeviceMonitoring : UserControl
    {
        private const int RefreshIntervalMilliseconds = 15000;
        private static readonly Font StatusFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Timer _refreshTimer;
        private readonly ClientGridSort<DeviceMonitoringDisplayRow> _sort;
        private DeviceMonitoringService _monitoringService;
        private IRealtimeService _realtimeService;
        private List<DeviceMonitoringStatusModel> _devices = new List<DeviceMonitoringStatusModel>();
        private bool _isRefreshing;
        private bool _fullRefreshQueued;
        private bool _needsResynchronization;
        private readonly HashSet<string> _pendingDeviceRefreshes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public ucDeviceMonitoring()
        {
            InitializeComponent();
            AutoScroll = true;
            AutoScrollMinSize = new Size(1037, 612);
            dgvDeviceMonitoring.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _pager.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnViewHistory.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnViewDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _sort = new ClientGridSort<DeviceMonitoringDisplayRow>(dgvDeviceMonitoring, () => ApplyFilters(true));
            InitializeMonitoringUi();

            _refreshTimer = new Timer { Interval = RefreshIntervalMilliseconds };
            _refreshTimer.Tick += async (sender, args) => await RefreshDataAsync();
            VisibleChanged += DeviceMonitoring_VisibleChanged;
            Disposed += (sender, args) =>
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
                if (_realtimeService != null)
                {
                    _realtimeService.DeviceStatusChanged -= RealtimeService_DeviceStatusChanged;
                    _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                }
            };
        }

        public ucDeviceMonitoring(DeviceMonitoringService monitoringService,
            IRealtimeService realtimeService = null)
            : this()
        {
            _monitoringService = monitoringService ?? throw new ArgumentNullException(nameof(monitoringService));
            _realtimeService = realtimeService;
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged += RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }
        }

        private void InitializeMonitoringUi()
        {


            lblOnline.Values.Text = "--";
            lblOffile.Values.Text = "--";
            dgvDeviceMonitoring.AutoGenerateColumns = false;
            dgvDeviceMonitoring.AllowUserToAddRows = false;
            dgvDeviceMonitoring.ReadOnly = true;
            dgvDeviceMonitoring.MultiSelect = false;
            dgvDeviceMonitoring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeviceMonitoring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeviceMonitoring.CellFormatting += dgvDeviceMonitoring_CellFormatting;
            dgvDeviceMonitoring.SelectionChanged += (sender, args) => UpdateActionButtons();

            cbFilterStatus.Items.Clear();
            cbFilterStatus.Items.AddRange(new object[] { "All Statuses", "ONLINE", "OFFLINE", "UNKNOWN" });
            cbFilterStatus.SelectedIndex = 0;
            cbFilterStatus.SelectedIndexChanged += (sender, args) => ApplyFilters(true);
            txtSearch.TextChanged += (sender, args) => ApplyFilters(true);
            UpdateActionButtons();
        }

        private async void ucDeviceMonitoring_Load(object sender, EventArgs e)
        {
            if (_monitoringService == null)
            {
                return;
            }

            await RefreshDataAsync();
            UpdateRefreshTimerState();
        }

        public Task RefreshDataAsync()
        {
            if (_monitoringService == null || IsDisposed || Disposing)
            {
                return Task.CompletedTask;
            }

            _fullRefreshQueued = true;
            return ProcessRefreshQueueAsync();
        }

        private async Task ProcessRefreshQueueAsync()
        {
            if (_isRefreshing || IsDisposed || Disposing) return;
            _isRefreshing = true;
            try
            {
                while ((_fullRefreshQueued || _pendingDeviceRefreshes.Count > 0) &&
                    !IsDisposed && !Disposing)
                {
                    bool loadAll = _fullRefreshQueued;
                    _fullRefreshQueued = false;
                    string selectedDeviceId = SelectedDeviceId;
                    string[] deviceIds = _pendingDeviceRefreshes.ToArray();
                    _pendingDeviceRefreshes.Clear();

                    if (loadAll)
                    {
                        try
                        {
                            List<DeviceMonitoringStatusModel> devices =
                                await _monitoringService.GetDeviceStatusesAsync(null);
                            if (IsDisposed || Disposing) return;
                            if (devices == null)
                                throw new InvalidOperationException("The device monitoring endpoint returned an empty response.");
                            _devices = devices;
                            UpdateStatusCounts();
                            ApplyFilters(false, selectedDeviceId);
                            _needsResynchronization = false;
                            dgvDeviceMonitoring.AccessibleDescription = _devices.Count == 0
                                ? "No devices were returned by the monitoring API."
                                : "Device monitoring data refreshed successfully.";
                            Trace.TraceInformation("Device monitoring REST synchronization completed: rows={0}.", _devices.Count);
                        }
                        catch (Exception error)
                        {
                            LogRefreshFailure(error, "list");
                        }
                    }
                    else
                    {
                        foreach (string deviceId in deviceIds)
                        {
                            try
                            {
                                DeviceMonitoringStatusModel device =
                                    await _monitoringService.GetDeviceStatusAsync(deviceId, null);
                                if (IsDisposed || Disposing) return;
                                if (device == null || !string.Equals(device.device_id, deviceId, StringComparison.OrdinalIgnoreCase))
                                {
                                    _fullRefreshQueued = true;
                                    continue;
                                }
                                UpdateDeviceFromAuthoritativeResponse(device, selectedDeviceId);
                            }
                            catch (Exception error)
                            {
                                LogRefreshFailure(error, "device");
                            }
                        }
                    }
                }
            }
            finally
            {
                _isRefreshing = false;
                if ((_fullRefreshQueued || _pendingDeviceRefreshes.Count > 0) && !IsDisposed && !Disposing)
                    await ProcessRefreshQueueAsync();
            }
        }

        private void UpdateDeviceFromAuthoritativeResponse(DeviceMonitoringStatusModel updated, string selectedDeviceId)
        {
            int index = _devices.FindIndex(device => string.Equals(
                device.device_id, updated.device_id, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                _fullRefreshQueued = true;
                return;
            }

            DeviceMonitoringStatusModel previous = _devices[index];
            _devices[index] = updated;
            UpdateStatusCounts();

            bool wasIncluded = MatchesCurrentFilters(previous);
            bool isIncluded = MatchesCurrentFilters(updated);
            DataGridViewRow visibleRow = dgvDeviceMonitoring.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(row => (row.DataBoundItem as DeviceMonitoringDisplayRow)?.DeviceId == updated.device_id);
            bool orderMayChange = HasMutableSortColumn();

            if (wasIncluded != isIncluded || (isIncluded && visibleRow == null) || orderMayChange)
            {
                ApplyFilters(false, selectedDeviceId);
                return;
            }

            if (visibleRow != null)
            {
                DeviceMonitoringDisplayRow display = visibleRow.DataBoundItem as DeviceMonitoringDisplayRow;
                DeviceMonitoringDisplayRow latest = CreateDisplayRow(updated);
                display.CurrentStatus = latest.CurrentStatus;
                display.LastCommunication = latest.LastCommunication;
                visibleRow.Cells["currentStatusColumn"].Value = latest.CurrentStatus;
                visibleRow.Cells["lastCommunicationColumn"].Value = latest.LastCommunication;
                dgvDeviceMonitoring.AccessibleDescription = "Device connectivity updated.";
            }
            Trace.TraceInformation("Device monitoring row updated from REST status response: device_id={0}.", updated.device_id);
        }

        private bool MatchesCurrentFilters(DeviceMonitoringStatusModel device)
        {
            string status = cbFilterStatus.SelectedItem as string;
            return (status == "All Statuses" || string.IsNullOrWhiteSpace(status) || IsStatus(device, status)) &&
                MatchesSearch(device, (txtSearch.Text ?? string.Empty).Trim());
        }

        private bool HasMutableSortColumn()
        {
            return dgvDeviceMonitoring.Columns.Cast<DataGridViewColumn>().Any(column =>
                column.HeaderCell.SortGlyphDirection != SortOrder.None &&
                (column.DataPropertyName == "CurrentStatus" || column.DataPropertyName == "LastCommunication"));
        }

        private void RealtimeService_DeviceStatusChanged(object sender,
            RealtimeEventReceivedEventArgs<DeviceStatusChangedData> args)
        {
            DeviceStatusChangedData data = args?.Envelope?.data;
            if (data == null || string.IsNullOrWhiteSpace(data.device_id)) return;
            QueueDeviceStatusRefresh(data.device_id);
        }

        private void RealtimeService_ConnectionRestored(object sender, RealtimeConnectionRestoredEventArgs args)
        {
            if (!IsModuleActive())
            {
                _needsResynchronization = true;
                return;
            }
            Trace.TraceInformation("Device Monitoring received Socket.IO connection restoration.");
            _ = RefreshDataAsync();
        }

        private void QueueDeviceStatusRefresh(string deviceId)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(QueueDeviceStatusRefresh), deviceId); }
                catch (InvalidOperationException) { }
                return;
            }
            if (!IsModuleActive())
            {
                _needsResynchronization = true;
                return;
            }
            _pendingDeviceRefreshes.Add(deviceId);
            Trace.TraceInformation("Device Monitoring queued device.status_changed refresh: device_id={0}.", deviceId);
            _ = ProcessRefreshQueueAsync();
        }

        private void DeviceMonitoring_VisibleChanged(object sender, EventArgs e)
        {
            UpdateRefreshTimerState();
            if (IsModuleActive() && _needsResynchronization)
                _ = RefreshDataAsync();
        }

        private void UpdateRefreshTimerState()
        {
            if (IsModuleActive()) _refreshTimer.Start();
            else _refreshTimer.Stop();
        }

        private bool IsModuleActive()
        {
            return !IsDisposed && !Disposing && Parent != null && Visible;
        }

        private void LogRefreshFailure(Exception error, string operation)
        {
            Trace.TraceWarning("Device monitoring background refresh failed: operation={0}; type={1}.",
                operation, error.GetType().Name);
            if (!IsDisposed && !Disposing)
                dgvDeviceMonitoring.AccessibleDescription = "Showing the last successfully loaded device monitoring data.";
        }

        private string SelectedDeviceId
        {
            get { return (dgvDeviceMonitoring.CurrentRow?.DataBoundItem as DeviceMonitoringDisplayRow)?.DeviceId; }
        }

        private void UpdateStatusCounts()
        {
            lblOnline.Values.Text = _devices.Count(device => IsStatus(device, "ONLINE")).ToString();
            lblOffile.Values.Text = _devices.Count(device => IsStatus(device, "OFFLINE")).ToString();
        }

        private void ApplyFilters(bool resetPage = false, string selectedDeviceId = null)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim();
            string status = cbFilterStatus.SelectedItem as string;

            var rows = _devices
                .Where(device => status == "All Statuses" || string.IsNullOrWhiteSpace(status) || IsStatus(device, status))
                .Where(device => MatchesSearch(device, search))
                .Select(CreateDisplayRow)
                .ToList();

            rows = _sort.Sort(rows);

            _pager.SetTotalItems(rows.Count, resetPage);
            if (!string.IsNullOrWhiteSpace(selectedDeviceId))
            {
                int selectedIndex = rows.FindIndex(row => string.Equals(
                    row.DeviceId, selectedDeviceId, StringComparison.OrdinalIgnoreCase));
                if (selectedIndex >= 0) _pager.ShowItemAt(selectedIndex);
            }
            dgvDeviceMonitoring.DataSource = rows
                .Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize)
                .ToList();
            _sort.ApplySortGlyph();
            if (!string.IsNullOrWhiteSpace(selectedDeviceId))
            {
                DataGridViewRow selected = dgvDeviceMonitoring.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(row => string.Equals(
                        (row.DataBoundItem as DeviceMonitoringDisplayRow)?.DeviceId,
                        selectedDeviceId,
                        StringComparison.OrdinalIgnoreCase));
                if (selected != null) selected.Selected = true;
            }
            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            bool selected = dgvDeviceMonitoring.CurrentRow?.DataBoundItem is DeviceMonitoringDisplayRow;
            btnViewDetails.Enabled = selected;
            btnViewHistory.Enabled = selected;
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            var row = dgvDeviceMonitoring.CurrentRow?.DataBoundItem as DeviceMonitoringDisplayRow;
            if (row == null || _monitoringService == null) return;
            using (var dialog = new DeviceDetailsForm(_monitoringService, row.DeviceId, _realtimeService))
                dialog.ShowDialog(FindForm());
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            var row = dgvDeviceMonitoring.CurrentRow?.DataBoundItem as DeviceMonitoringDisplayRow;
            if (row == null || _monitoringService == null) return;
            using (var dialog = new DeviceHistoryForm(_monitoringService, row.DeviceId, _realtimeService))
                dialog.ShowDialog(FindForm());
        }

        private static bool IsStatus(DeviceMonitoringStatusModel device, string status)
        {
            return device != null && string.Equals(
                device.current_status,
                status,
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool MatchesSearch(DeviceMonitoringStatusModel device, string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }

            return Contains(device.device_id, search) ||
                Contains(device.device_code, search) ||
                Contains(device.device_name, search) ||
                Contains(device.room?.room_number, search) ||
                Contains(device.room?.room_name, search) ||
                Contains(device.current_status, search) ||
                Contains(device.registration_status, search);
        }

        private static bool Contains(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static DeviceMonitoringDisplayRow CreateDisplayRow(DeviceMonitoringStatusModel device)
        {
            string connectionStatus = string.IsNullOrWhiteSpace(device.current_status)
                ? "UNKNOWN"
                : device.current_status.ToUpperInvariant();
            if (connectionStatus == "OFFLINE")
            {
                connectionStatus = "OFFLINE - stopped communicating";
            }

            return new DeviceMonitoringDisplayRow
            {
                DeviceId = device.device_id,
                DeviceName = string.IsNullOrWhiteSpace(device.device_name) ? device.device_code : device.device_name,
                Room = device.room == null
                    ? "Unassigned"
                    : string.Join(" - ", new[] { device.room.room_number, device.room.room_name }.Where(part => !string.IsNullOrWhiteSpace(part))),
                RegistrationStatus = device.registration_status,
                CurrentStatus = connectionStatus,
                LastCommunication = device.last_communication_at.HasValue
                    ? device.last_communication_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
                    : "Never"
            };
        }

        private void dgvDeviceMonitoring_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDeviceMonitoring.Columns[e.ColumnIndex].Name != "currentStatusColumn")
            {
                return;
            }

            string status = Convert.ToString(e.Value);
            if (status.StartsWith("OFFLINE", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.Firebrick;
                e.CellStyle.Font = StatusFont;
            }
            else if (status.StartsWith("ONLINE", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.SeaGreen;
                e.CellStyle.Font = StatusFont;
            }
        }

        private sealed class DeviceMonitoringDisplayRow
        {
            public string DeviceId { get; set; }
            public string DeviceName { get; set; }
            public string Room { get; set; }
            public string RegistrationStatus { get; set; }
            public string CurrentStatus { get; set; }
            public string LastCommunication { get; set; }
        }
    }
}
