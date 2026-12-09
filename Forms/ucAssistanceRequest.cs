using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Styles;
using Timer = System.Windows.Forms.Timer;

namespace OccupancyMonitor.Forms
{
    public partial class ucAssistanceRequest : UserControl
    {
        private static readonly Font NormalTabFont = new Font("Segoe UI", 9F);
        private static readonly Font ActiveTabFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Dictionary<string, Button> _tabs = new Dictionary<string, Button>();
        private string _activeTab = "All Requests";
        private enum RequestStatus { Pending, Acknowledged, Resolved }

        private sealed class AssistanceRow
        {
            internal int BackendId;
            internal int RoomId;
            internal string Id;
            internal string Room;
            internal string DeviceId;
            internal string DeviceStatus;
            internal string Remarks;
            internal string AdminNotes;
            internal DateTime RequestedAt;
            internal DateTime? AcknowledgedAt;
            internal DateTime? ResolvedAt;
            internal RequestStatus Status;
        }

        private sealed class RoomChoice
        {
            internal int Id;
            internal string Name;
            public override string ToString() { return Name; }
        }

        private readonly AssistanceService _service;
        private readonly RoomService _roomService;
        private readonly DeviceMonitoringService _deviceService;
        private readonly string _accessToken;
        private readonly bool _canManage;
        private readonly IRealtimeService _realtimeService;
        private readonly Timer _refreshTimer;
        private readonly List<AssistanceRow> _requests = new List<AssistanceRow>();
        private AssistanceRow _selected;
        private bool _searchHint = true;
        private bool _updatingGrid;
        private bool _updatingRoomFilter;
        private bool _loaded;
        private bool _loading;
        private bool _saving;
        private bool _refreshPending;
        private bool _automaticRefreshDeferred;
        private bool _editDialogOpen;
        private bool _disposed;
        private Task _eventRefreshTask;
        private CancellationTokenSource _eventRefreshCancellation;
        private int _sortColumn = -1;
        private bool _sortAscending = true;

        public ucAssistanceRequest()
        {
            InitializeComponent();
            _tabs.Add("All Requests", _tabAllRequests);
            _tabs.Add("Pending", _tabPending);
            _tabs.Add("Acknowledged", _tabAcknowledged);
            _tabs.Add("Resolved", _tabResolved);
            foreach (Button button in _tabs.Values) button.Paint += Tab_Paint;
            foreach (Control surface in new Control[] { visual7, visual12, visual17, visual23, visual36 })
                surface.Paint += DrawSoftBorder;
            UpdateTabs();
            UpdateSummary();
            ApplyFilters();
        }

        private void Tab_Paint(object sender, PaintEventArgs args)
        {
            var button = (Button)sender;
            if (_activeTab != (string)button.Tag) return;
            using (var brush = new SolidBrush(AppUiPalette.Accent))
                args.Graphics.FillRectangle(brush, 0, button.Height - 3, button.Width, 3);
        }

        private static void DrawSoftBorder(object sender, PaintEventArgs args)
        {
            var control = (Control)sender;
            ControlPaint.DrawBorder(args.Graphics, control.ClientRectangle,
                AppUiPalette.Border, ButtonBorderStyle.Solid);
        }

        private void UpdateTabs()
        {
            foreach (KeyValuePair<string, Button> entry in _tabs)
            {
                bool selected = entry.Key == _activeTab;
                entry.Value.ForeColor = selected ? AppUiPalette.Accent : AppUiPalette.Muted;
                entry.Value.BackColor = AppUiPalette.Surface;
                entry.Value.Font = selected ? ActiveTabFont : NormalTabFont;
                entry.Value.Invalidate();
            }
        }

        public ucAssistanceRequest(AssistanceService service, RoomService roomService,
            DeviceMonitoringService deviceService, string accessToken) :
            this(service, roomService, deviceService, accessToken, false) { }

        public ucAssistanceRequest(AssistanceService service, RoomService roomService,
            DeviceMonitoringService deviceService, string accessToken, bool canManage) :
            this(service, roomService, deviceService, accessToken, canManage, null) { }

        public ucAssistanceRequest(AssistanceService service, RoomService roomService,
            DeviceMonitoringService deviceService, string accessToken, bool canManage,
            IRealtimeService realtimeService) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _accessToken = accessToken;
            _canManage = canManage;
            _realtimeService = realtimeService;
            _adminActions.Visible = canManage;
            visual36.RowStyles[7].Height = canManage ? 36F : 0F;
            WireRuntimeEvents();
            if (_realtimeService != null)
            {
                _realtimeService.AssistanceCreated += RealtimeService_AssistanceChanged;
                _realtimeService.AssistanceUpdated += RealtimeService_AssistanceChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }
            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += async (sender, args) =>
            {
                if (Parent != null && Visible) await RefreshDataAsync();
            };
            _refreshTimer.Start();
            Disposed += (sender, args) =>
            {
                _disposed = true;
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
                if (_eventRefreshCancellation != null)
                {
                    _eventRefreshCancellation.Cancel();
                    _eventRefreshCancellation.Dispose();
                    _eventRefreshCancellation = null;
                }
                if (_realtimeService != null)
                {
                    _realtimeService.AssistanceCreated -= RealtimeService_AssistanceChanged;
                    _realtimeService.AssistanceUpdated -= RealtimeService_AssistanceChanged;
                    _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                }
            };
        }

        public async Task RefreshDataAsync()
        {
            if (_service == null) return;
            if (_disposed || IsDisposed || Disposing) return;
            if (_saving || _editDialogOpen)
            {
                _automaticRefreshDeferred = true;
                return;
            }
            if (_loading)
            {
                _refreshPending = true;
                return;
            }
            _loading = true;
            Trace.TraceInformation("Assistance REST refresh started.");
            try
            {
                do
                {
                    _refreshPending = false;
                    await RefreshDataOnceAsync();
                } while (_refreshPending && !_saving && !_editDialogOpen && !_disposed && !IsDisposed && !Disposing);
            }
            finally
            {
                _loading = false;
                if (!IsDisposed && !Disposing) UpdateDetails();
            }
        }

        private async Task RefreshDataOnceAsync()
        {
            try
            {
                var requestsTask = _service.GetRequestsAsync(_accessToken);
                var roomsTask = _roomService.GetRoomsAsync(_accessToken);
                var devicesTask = _deviceService.GetDeviceStatusesAsync(_accessToken);
                await Task.WhenAll(requestsTask, roomsTask, devicesTask);
                if (_disposed || IsDisposed || Disposing) return;

                var names = new Dictionary<int, string>();
                foreach (RoomModel room in roomsTask.Result ?? new List<RoomModel>())
                    names[room.room_id] = !string.IsNullOrWhiteSpace(room.room_name)
                        ? room.room_name : "Room " + room.room_number;
                var statuses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (DeviceMonitoringStatusModel device in devicesTask.Result ?? new List<DeviceMonitoringStatusModel>())
                    if (!string.IsNullOrWhiteSpace(device.device_id))
                        statuses[device.device_id] = device.current_status ?? "UNKNOWN";

                string previousId = _selected == null ? null : _selected.Id;
                var rows = (requestsTask.Result ?? new List<AssistanceRequestModel>())
                    .Select(item => MapRequest(item, names, statuses)).ToList();
                _requests.Clear();
                _requests.AddRange(rows);
                _loaded = true;
                PopulateRoomFilter();
                UpdateSummary();
                _selected = rows.FirstOrDefault(item => item.Id == previousId) ?? _selected;
                ApplyFilters();
                _loadStatus.Text = "Updated " + DateTime.Now.ToString("h:mm:ss tt") +
                    "  •  Live updates enabled";
                Trace.TraceInformation("Assistance REST refresh completed: rows={0}.", rows.Count);
            }
            catch (Exception error)
            {
                if (_disposed || IsDisposed || Disposing) return;
                if (!_loaded)
                {
                    _loadStatus.Text = ErrorText(error);
                }
                Trace.TraceWarning("Assistance REST refresh failed: type={0}.", error.GetType().Name);
            }
        }

        private static AssistanceRow MapRequest(AssistanceRequestModel item,
            Dictionary<int, string> names, Dictionary<string, string> statuses)
        {
            if (item == null || item.assistance_request_id <= 0 || !item.requested_at.HasValue)
                throw new InvalidOperationException("The assistance response is incomplete.");
            RequestStatus status;
            if (!Enum.TryParse(item.status, true, out status))
                throw new InvalidOperationException("The assistance response contains an unknown status.");
            string deviceStatus;
            return new AssistanceRow
            {
                BackendId = item.assistance_request_id,
                RoomId = item.room_id,
                Id = "AST-" + item.assistance_request_id.ToString("D3"),
                Room = names.ContainsKey(item.room_id) ? names[item.room_id] : "Room #" + item.room_id,
                DeviceId = item.device_id,
                DeviceStatus = !string.IsNullOrWhiteSpace(item.device_id) &&
                    statuses.TryGetValue(item.device_id, out deviceStatus) ? deviceStatus : "Unavailable",
                Remarks = item.remarks,
                AdminNotes = item.admin_notes,
                RequestedAt = item.requested_at.Value.ToLocalTime().DateTime,
                AcknowledgedAt = item.acknowledged_at?.ToLocalTime().DateTime,
                ResolvedAt = item.resolved_at?.ToLocalTime().DateTime,
                Status = status
            };
        }
        private void WireRuntimeEvents()
        {
            foreach (Button button in _tabs.Values)
                button.Click += (sender, args) =>
                {
                    _activeTab = (string)button.Tag;
                    UpdateTabs();
                    ApplyFilters(true);
                };
            _search.GotFocus += (sender, args) =>
            {
                if (!_searchHint) return;
                _searchHint = false;
                _search.Clear();
                _search.ForeColor = AppUiPalette.Text;
            };
            _search.LostFocus += (sender, args) =>
            {
                if (_search.TextLength > 0) return;
                _searchHint = true;
                _search.Text = "Search room or request ID...";
                _search.ForeColor = AppUiPalette.Muted;
            };
            _search.TextChanged += (sender, args) => { if (!_searchHint) ApplyFilters(true); };
            _roomFilter.SelectedIndexChanged += (sender, args) =>
            {
                if (!_updatingRoomFilter) ApplyFilters(true);
            };
            _grid.ColumnHeaderMouseClick += (sender, args) =>
            {
                if (args.ColumnIndex < 0 || args.ColumnIndex > 2) return;
                _sortAscending = _sortColumn != args.ColumnIndex || !_sortAscending;
                _sortColumn = args.ColumnIndex;
                ApplyFilters(true);
            };
            _grid.CellClick += (sender, args) =>
            {
                if (args.RowIndex < 0) return;
                _selected = _grid.Rows[args.RowIndex].Tag as AssistanceRow;
                UpdateDetails();
            };
            _grid.SelectionChanged += (sender, args) =>
            {
                if (_updatingGrid || _grid.CurrentRow == null) return;
                _selected = _grid.CurrentRow.Tag as AssistanceRow;
                UpdateDetails();
            };
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _acknowledgeButton.Click += async (sender, args) =>
                await ChangeSelectedStatusAsync(RequestStatus.Acknowledged);
            _resolveButton.Click += async (sender, args) =>
                await ChangeSelectedStatusAsync(RequestStatus.Resolved);
            _editButton.Click += async (sender, args) => await EditSelectedAsync();
            _deleteButton.Click += async (sender, args) => await DeleteSelectedAsync();
        }

        private void RealtimeService_AssistanceChanged(object sender,
            RealtimeEventReceivedEventArgs<AssistanceEventData> args)
        {
            Trace.TraceInformation("Assistance module received an assistance realtime event.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_ConnectionRestored(object sender,
            RealtimeConnectionRestoredEventArgs args)
        {
            Trace.TraceInformation("Assistance module received Socket.IO connection restoration.");
            QueueRealtimeRefresh();
        }

        private void QueueRealtimeRefresh()
        {
            if (_disposed || IsDisposed || Disposing || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(QueueRealtimeRefresh)); }
                catch (InvalidOperationException) { }
                return;
            }
            // Opening the module always reloads from REST, so hidden events need no request.
            if (Parent == null || !Visible) return;
            if (_saving || _editDialogOpen)
            {
                _automaticRefreshDeferred = true;
                return;
            }
            _refreshPending = true;
            if (_eventRefreshTask != null && !_eventRefreshTask.IsCompleted) return;
            _eventRefreshCancellation = new CancellationTokenSource();
            _eventRefreshTask = DebounceRealtimeRefreshAsync(_eventRefreshCancellation);
        }

        private async Task DebounceRealtimeRefreshAsync(CancellationTokenSource cancellation)
        {
            try
            {
                while (!cancellation.IsCancellationRequested && !_disposed && !IsDisposed && !Disposing)
                {
                    await Task.Delay(125, cancellation.Token);
                    if (!_refreshPending) return;
                    _refreshPending = false;
                    if (_saving || _editDialogOpen)
                    {
                        _automaticRefreshDeferred = true;
                        return;
                    }
                    await RefreshDataAsync();
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                if (ReferenceEquals(_eventRefreshCancellation, cancellation)) _eventRefreshCancellation = null;
                cancellation.Dispose();
            }
        }

        private async Task RefreshAfterOperationAsync()
        {
            bool shouldRefresh = _automaticRefreshDeferred || _refreshPending;
            _automaticRefreshDeferred = false;
            _refreshPending = false;
            if (shouldRefresh || Parent != null && Visible)
                await RefreshDataAsync();
        }

        private void UpdateSummary()
        {
            int pending = _requests.Count(item => item.Status == RequestStatus.Pending);
            _pendingCount.Text = _loaded ? pending.ToString() : "—";
            _acknowledgedCount.Text = _loaded ?
                _requests.Count(item => item.Status == RequestStatus.Acknowledged).ToString() : "—";
            _resolvedCount.Text = _loaded ?
                _requests.Count(item => item.ResolvedAt.HasValue && item.ResolvedAt.Value.Date == DateTime.Today).ToString() : "—";
            _tabs["Pending"].Text = _loaded ? "Pending (" + pending + ")" : "Pending";
        }

        private void PopulateRoomFilter()
        {
            int? selectedId = (_roomFilter.SelectedItem as RoomChoice)?.Id;
            _updatingRoomFilter = true;
            _roomFilter.BeginUpdate();
            _roomFilter.Items.Clear();
            _roomFilter.Items.Add("All rooms");
            foreach (var room in _requests.GroupBy(item => item.RoomId)
                .Select(group => new RoomChoice { Id = group.Key, Name = group.First().Room })
                .OrderBy(room => room.Name))
                _roomFilter.Items.Add(room);
            int index = 0;
            for (int i = 1; i < _roomFilter.Items.Count; i++)
                if ((_roomFilter.Items[i] as RoomChoice)?.Id == selectedId) index = i;
            _roomFilter.SelectedIndex = index;
            _roomFilter.EndUpdate();
            _updatingRoomFilter = false;
        }

        private void ApplyFilters(bool resetPage = false)
        {
            if (_grid == null) return;
            string query = _searchHint || _search == null ? string.Empty : _search.Text.Trim();
            int? roomId = (_roomFilter?.SelectedItem as RoomChoice)?.Id;
            IEnumerable<AssistanceRow> filtered = _requests.Where(item =>
                (_activeTab == "All Requests" || item.Status.ToString() == _activeTab) &&
                (!roomId.HasValue || item.RoomId == roomId.Value) &&
                (query.Length == 0 || item.Room.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 item.Id.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 item.BackendId.ToString().Contains(query)));

            AssistanceRow[] visible = SortRequests(filtered);
            _pager.SetTotalItems(visible.Length, resetPage);
            AssistanceRow[] page = visible
                .Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize)
                .ToArray();
            string previousId = _selected == null ? null : _selected.Id;
            _updatingGrid = true;
            _grid.Rows.Clear();
            foreach (AssistanceRow item in page)
            {
                int index = _grid.Rows.Add(item.Room + "\n#" + item.Id, item.RequestedAt.ToString("h:mm tt"), item.Status.ToString(), "View");
                _grid.Rows[index].Tag = item;
                var statusCell = _grid.Rows[index].Cells[2];
                statusCell.Style.ForeColor = StatusColor(item.Status);
                statusCell.Style.BackColor = StatusBackground(item.Status);
            }
            _grid.ClearSelection();
            AssistanceRow next = page.FirstOrDefault(item => item.Id == previousId) ?? page.FirstOrDefault();
            _selected = next;
            if (next != null)
            {
                DataGridViewRow row = _grid.Rows.Cast<DataGridViewRow>().First(item => ReferenceEquals(item.Tag, next));
                row.Selected = true;
                _grid.CurrentCell = row.Cells[0];
            }
            _updatingGrid = false;
            for (int index = 0; index < 3; index++)
                _grid.Columns[index].HeaderCell.SortGlyphDirection = index == _sortColumn
                    ? (_sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
            UpdateDetails();
        }

        private AssistanceRow[] SortRequests(IEnumerable<AssistanceRow> requests)
        {
            switch (_sortColumn)
            {
                case 0:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.Room, StringComparer.OrdinalIgnoreCase)
                        : requests.OrderByDescending(item => item.Room, StringComparer.OrdinalIgnoreCase))
                        .ThenBy(item => item.Id).ToArray();
                case 1:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.RequestedAt)
                        : requests.OrderByDescending(item => item.RequestedAt))
                        .ThenBy(item => item.Id).ToArray();
                case 2:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.Status.ToString())
                        : requests.OrderByDescending(item => item.Status.ToString()))
                        .ThenByDescending(item => item.RequestedAt).ToArray();
                default:
                    return requests.OrderByDescending(item => item.RequestedAt).ToArray();
            }
        }

        private void UpdateDetails()
        {
            AssistanceRow item = _selected;
            _detailId.Text = item == null ? string.Empty : "#" + item.Id;
            _detailRoom.Text = item == null ? "Select a request" : item.Room;
            _detailStatus.Text = item == null ? string.Empty : item.Status == RequestStatus.Pending ? "Awaiting acknowledgment" : item.Status.ToString();
            _detailTime.Text = item == null ? "—" : item.RequestedAt.ToString("h:mm tt");
            _detailDevice.Text = item == null ? "—" : item.DeviceId;
            _detailDeviceStatus.Text = item == null ? "—" : item.DeviceStatus;
            _detailDeviceStatus.ForeColor = item == null ? AppUiPalette.Muted :
                item.DeviceStatus == "ONLINE" ? AppUiPalette.Green :
                item.DeviceStatus == "OFFLINE" ? AppUiPalette.Amber : AppUiPalette.Muted;
            _acknowledgeButton.Enabled = _loaded && !_saving && item != null && item.Status == RequestStatus.Pending;
            _resolveButton.Enabled = _loaded && !_saving && item != null && item.Status == RequestStatus.Acknowledged;
            _editButton.Enabled = _canManage && _loaded && !_saving && item != null;
            _deleteButton.Enabled = _canManage && _loaded && !_saving && item != null;
            _timeline.SuspendLayout();
            while (_timeline.Controls.Count > 0) _timeline.Controls[0].Dispose();
            if (item != null)
            {
                AddTimelineEvent("Assistance button pressed", item.RequestedAt, AppUiPalette.Amber);
                if (item.AcknowledgedAt.HasValue) AddTimelineEvent("Request acknowledged", item.AcknowledgedAt.Value, AppUiPalette.Accent);
                if (item.ResolvedAt.HasValue) AddTimelineEvent("Request resolved", item.ResolvedAt.Value, AppUiPalette.Green);
                if (!string.IsNullOrWhiteSpace(item.Remarks))
                    _timeline.Controls.Add(new Label { Text = "Device note: " + item.Remarks,
                        Width = Math.Max(180, _timeline.ClientSize.Width - 48), Height = 42,
                        Font = new Font("Segoe UI", 8F), ForeColor = AppUiPalette.Muted,
                        AutoEllipsis = true, Margin = new Padding(18, 5, 0, 0) });
                if (!string.IsNullOrWhiteSpace(item.AdminNotes))
                    _timeline.Controls.Add(new Label { Text = "Admin note: " + item.AdminNotes,
                        Width = Math.Max(180, _timeline.ClientSize.Width - 48), Height = 42,
                        Font = new Font("Segoe UI", 8F), ForeColor = AppUiPalette.Muted,
                        AutoEllipsis = true, Margin = new Padding(18, 5, 0, 0) });
            }
            _timeline.ResumeLayout();
        }

        private void AddTimelineEvent(string description, DateTime time, Color color)
        {
            var row = new Panel { Height = 31, Width = Math.Max(180, _timeline.ClientSize.Width - 30), Margin = Padding.Empty };
            row.Controls.Add(new Label { Text = "●", ForeColor = color, Font = new Font("Segoe UI", 9F), Location = new Point(1, 1), Size = new Size(17, 20) });
            row.Controls.Add(new Label { Text = description, ForeColor = AppUiPalette.Text, Font = new Font("Segoe UI", 8F), Location = new Point(19, 0), Size = new Size(row.Width - 19, 17), AutoEllipsis = true });
            row.Controls.Add(new Label { Text = time.ToString("h:mm tt") + " · " + _selected.Room, ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 7.5F), Location = new Point(19, 16), Size = new Size(row.Width - 19, 15) });
            _timeline.Controls.Add(row);
        }

        private async Task ChangeSelectedStatusAsync(RequestStatus status)
        {
            if (!_loaded || _saving || _selected == null || _selected.Status == RequestStatus.Resolved) return;
            if (status == RequestStatus.Acknowledged && _selected.Status != RequestStatus.Pending) return;
            if (status == RequestStatus.Resolved && _selected.Status != RequestStatus.Acknowledged) return;
            int requestId = _selected.BackendId;
            _saving = true;
            UpdateDetails();
            _loadStatus.Text = status == RequestStatus.Acknowledged ?
                "Acknowledging request…" : "Resolving request…";
            string result = null;
            try
            {
                AssistanceRequestModel updated = await _service.UpdateStatusAsync(
                    requestId, status.ToString().ToUpperInvariant(), _accessToken);
                if (IsDisposed || Disposing) return;
                if (updated == null || updated.assistance_request_id != requestId ||
                    !string.Equals(updated.status, status.ToString(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("The server did not confirm the request update.");
                result = "Request #" + requestId + " " +
                    (status == RequestStatus.Acknowledged ? "acknowledged" : "resolved") + " by the server.";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                result = ErrorText(error) + " The request will be reloaded before another action.";
            }
            finally
            {
                _saving = false;
                if (!IsDisposed && !Disposing)
                {
                    await RefreshAfterOperationAsync();
                    if (!IsDisposed && !Disposing && result != null) _loadStatus.Text = result;
                }
            }
        }

        private async Task EditSelectedAsync()
        {
            if (!_canManage || !_loaded || _saving || _selected == null) return;
            AssistanceRow selected = _selected;
            string adminNotes;
            _editDialogOpen = true;
            try
            {
                using (var dialog = new EditAssistanceRequestForm(selected.BackendId, selected.Room, selected.AdminNotes))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
                    adminNotes = dialog.AdminNotes;
                }
            }
            finally
            {
                _editDialogOpen = false;
                if (_automaticRefreshDeferred && !_disposed && !IsDisposed && !Disposing)
                    await RefreshAfterOperationAsync();
            }
            _saving = true;
            UpdateDetails();
            string result;
            try
            {
                AssistanceRequestModel updated = await _service.UpdateAdminNotesAsync(selected.BackendId, adminNotes, _accessToken);
                if (IsDisposed || Disposing) return;
                if (updated == null || updated.assistance_request_id != selected.BackendId)
                    throw new InvalidOperationException("The server did not confirm the request update.");
                result = "Request #" + selected.BackendId + " updated.";
            }
            catch (Exception error)
            {
                result = ErrorText(error);
            }
            finally
            {
                _saving = false;
            }
            if (IsDisposed || Disposing) return;
            await RefreshAfterOperationAsync();
            if (!IsDisposed && !Disposing)
                _loadStatus.Text = _loaded ? result : result + " Reload failed: " + _loadStatus.Text;
        }

        private async Task DeleteSelectedAsync()
        {
            if (!_canManage || !_loaded || _saving || _selected == null) return;
            int requestId = _selected.BackendId;
            if (MessageBox.Show(FindForm(),
                    "Delete request #" + requestId + "? Its original event remains in the activity history.",
                    "Delete Assistance Request", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            _saving = true;
            UpdateDetails();
            string result;
            try
            {
                AssistanceDeleteResponse deleted = await _service.DeleteRequestAsync(requestId, _accessToken);
                if (IsDisposed || Disposing) return;
                if (deleted == null || deleted.assistance_request_id != requestId)
                    throw new InvalidOperationException("The server did not confirm deletion.");
                result = "Request #" + requestId + " deleted.";
            }
            catch (Exception error)
            {
                result = ErrorText(error);
            }
            finally
            {
                _saving = false;
            }
            if (IsDisposed || Disposing) return;
            await RefreshAfterOperationAsync();
            if (!IsDisposed && !Disposing)
                _loadStatus.Text = _loaded ? result : result + " Reload failed: " + _loadStatus.Text;
        }

        private static string ErrorText(Exception error)
        {
            var api = error as ApiException;
            if (api != null)
            {
                if (api.StatusCode == HttpStatusCode.Unauthorized || api.StatusCode == HttpStatusCode.Forbidden)
                    return "Session expired or administrator access is required. Sign in again.";
                return "API error: " + api.GetDisplayMessage();
            }
            if (error is HttpRequestException || error is TaskCanceledException)
                return "Cannot connect to the server. Check the connection.";
            return "Unable to load assistance data: " + error.Message;
        }

        private static Color StatusColor(RequestStatus status)
        {
            return status == RequestStatus.Pending ? AppUiPalette.Amber :
                status == RequestStatus.Acknowledged ? AppUiPalette.Accent : AppUiPalette.Green;
        }

        private static Color StatusBackground(RequestStatus status)
        {
            return status == RequestStatus.Pending ? AppUiPalette.AmberSoft :
                status == RequestStatus.Acknowledged ? AppUiPalette.AccentSoft : AppUiPalette.GreenSoft;
        }

    }

    public sealed class AssistancePaginationBar : PaginationBar
    {
        public AssistancePaginationBar() : base(5, 10, 25) { }
    }
}
