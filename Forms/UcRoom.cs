using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
using Krypton.Toolkit;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class ucRoom : UserControl
    {
        public event EventHandler RoomDeleted;
        private const int DisconnectedRefreshIntervalMilliseconds = 30000;
        private const int ConnectedRefreshIntervalMilliseconds = 120000;
        private readonly RoomService _service;
        private readonly IRealtimeService _realtimeService;
        private readonly Timer _fallbackTimer;
        private readonly Button _editButton;
        private readonly Button _deactivateButton;
        private readonly ContextMenuStrip _detailsMenu;
        private List<RoomModel> _rooms = new List<RoomModel>();
        private readonly ClientGridSort<RoomManagementRow> _sort;
        private bool _refreshInProgress;
        private bool _refreshQueued;
        private bool _queuedRefreshShowsErrors;
        private bool _roomOperationInProgress;
        private bool _automaticRefreshDeferred;
        private bool _realtimeRefreshPending;
        private bool _disposed;
        private Task _eventRefreshTask;
        private CancellationTokenSource _eventRefreshCancellation;

        public ucRoom()
        {
            InitializeComponent();
            AutoScroll = true;
            AutoScrollMinSize = new Size(1047, 618);
            kdgvRooms.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _pager.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        }

        public ucRoom(RoomService service) : this(service, null) { }

        public ucRoom(RoomService service, IRealtimeService realtimeService) : this()
        {
            _pager.PageChanged += (sender, args) => ApplyRoomFilters();
            _sort = new ClientGridSort<RoomManagementRow>(kdgvRooms, () => ApplyRoomFilters(true));




            _editButton = btnEdit;
            _deactivateButton = btnDelete;
            _deactivateButton.Text = "Deactivate";
            btnSave.Visible = false;
            btnCancel.Visible = false;
            txtRoomID.ReadOnly = true;
            txtRoomName.ReadOnly = true;
            cbStatus.Enabled = false;
            dtpCreatedAt.ShowCheckBox = true;
            label7.Text = "Last Activity:";
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _realtimeService = realtimeService;
            _fallbackTimer = new Timer { Interval = DisconnectedRefreshIntervalMilliseconds };
            _fallbackTimer.Tick += FallbackTimer_Tick;
            VisibleChanged += RoomVisibilityChanged;
            ParentChanged += RoomVisibilityChanged;
            kdgvRooms.AutoGenerateColumns = true;
            _editButton.Enabled = false;
            _deactivateButton.Enabled = false;
            btnPermanentlyDelete.Enabled = false;
            kdgvRooms.SelectionChanged += RoomsGrid_SelectionChanged;
            kdgvRooms.CellDoubleClick += async (sender, args) =>
            {
                if (args.RowIndex >= 0) await OpenDetailsAsync();
            };
            kdgvRooms.CellMouseDown += (sender, args) =>
            {
                if (args.Button == MouseButtons.Right && args.RowIndex >= 0)
                    kdgvRooms.Rows[args.RowIndex].Selected = true;
            };
            var viewDetails = new ToolStripMenuItem("View Details");
            viewDetails.Click += async (sender, args) => await OpenDetailsAsync();
            _detailsMenu = new ContextMenuStrip();
            _detailsMenu.Items.Add(viewDetails);
            _detailsMenu.Opening += (sender, args) => viewDetails.Enabled = SelectedRoom != null;
            kdgvRooms.ContextMenuStrip = _detailsMenu;

            cbStatusFilter.Items.AddRange(new object[] { "All Statuses", "Active", "Inactive" });
            cbStatusFilter.SelectedIndex = 0;
            cbStatusFilter.SelectedIndexChanged += RoomFilter_Changed;
            txtSearch.TextChanged += RoomFilter_Changed;
            if (_realtimeService != null)
            {
                _realtimeService.OccupancyChanged += RealtimeService_OccupancyChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
                _realtimeService.StateChanged += RealtimeService_StateChanged;
            }
            Disposed += UcRoom_Disposed;
            UpdateFallbackTimer();
        }

        public Task RefreshDataAsync()
        {
            return RequestRoomsRefreshAsync(true);
        }

        private Task LoadRoomsAsync(bool allowRoomOperation = false)
        {
            return RequestRoomsRefreshAsync(true, allowRoomOperation);
        }

        private async Task RequestRoomsRefreshAsync(bool showErrors, bool allowRoomOperation = false)
        {
            if (_disposed || IsDisposed || Disposing) return;
            if (_roomOperationInProgress && !allowRoomOperation)
            {
                _automaticRefreshDeferred = true;
                return;
            }
            if (_refreshInProgress)
            {
                _refreshQueued = true;
                _queuedRefreshShowsErrors = _queuedRefreshShowsErrors || showErrors;
                return;
            }

            _refreshInProgress = true;
            bool showCurrentErrors = showErrors;
            Trace.TraceInformation("Room REST refresh started: automatic={0}.", !showErrors);
            try
            {
                do
                {
                    _refreshQueued = false;
                    _queuedRefreshShowsErrors = false;
                    int? selectedRoomId = SelectedRoom == null ? (int?)null : SelectedRoom.room_id;
                    try
                    {
                        List<RoomModel> latestRooms = await _service.GetRoomsAsync(null).ConfigureAwait(true)
                            ?? new List<RoomModel>();
                        if (_disposed || IsDisposed || Disposing) return;
                        if (_roomOperationInProgress && !allowRoomOperation)
                        {
                            _automaticRefreshDeferred = true;
                            return;
                        }
                        _rooms = latestRooms;
                        ApplyRoomFilters(false, selectedRoomId);
                        Trace.TraceInformation("Room REST refresh completed: rows={0}.", latestRooms.Count);
                    }
                    catch (Exception error)
                    {
                        if (showCurrentErrors) ShowError(error);
                        else Trace.TraceWarning("Room REST refresh failed: type={0}.", error.GetType().Name);
                    }

                    showCurrentErrors = _queuedRefreshShowsErrors;
                }
                while (_refreshQueued && !_disposed && !IsDisposed && !Disposing);
            }
            finally
            {
                _refreshInProgress = false;
            }
        }

        private void ApplyRoomFilters(bool resetPage = false, int? selectedRoomId = null)
        {
            var search = txtSearch.Text.Trim();
            var statusFilter = cbStatusFilter.SelectedItem as string;
            var filteredRooms = _rooms.Where(item =>
                (string.IsNullOrWhiteSpace(search) ||
                    Contains(item.room_number, search) ||
                    Contains(item.room_name, search) ||
                    Contains(item.occupancy_status, search)) &&
                (statusFilter == "All Statuses" || string.IsNullOrEmpty(statusFilter) ||
                    (statusFilter == "Active" && item.is_active) ||
                    (statusFilter == "Inactive" && !item.is_active)))
                .ToList();

            var rows = filteredRooms.Select(item => new RoomManagementRow
            {
                RoomId = item.room_id,
                Room = item.room_number + " - " + item.room_name,
                Device = item.device == null ? "No device assigned" :
                    (string.IsNullOrWhiteSpace(item.device.device_name)
                        ? item.device.device_id
                        : item.device.device_name + " (" + item.device.device_id + ")"),
                LastActivity = item.last_occupancy_update.HasValue
                    ? item.last_occupancy_update.Value.ToLocalTime().ToString("g", CultureInfo.CurrentCulture)
                    : "—",
                Occupancy = item.occupancy_status,
                Status = item.is_active ? "Active" : "Inactive"
            }).ToList();
            rows = _sort.Sort(rows);
            _pager.SetTotalItems(rows.Count, resetPage);
            if (selectedRoomId.HasValue)
            {
                int selectedIndex = rows.FindIndex(item => item.RoomId == selectedRoomId.Value);
                if (selectedIndex >= 0) _pager.ShowItemAt(selectedIndex);
            }
            rows = rows.Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize).ToList();

            kdgvRooms.SelectionChanged -= RoomsGrid_SelectionChanged;
            kdgvRooms.DataSource = null;
            kdgvRooms.DataSource = rows;
            ConfigureGridColumns();
            _sort.ApplySortGlyph();
            kdgvRooms.ClearSelection();
            if (selectedRoomId.HasValue)
            {
                RestoreSelectionByRoomId(selectedRoomId.Value);
            }
            kdgvRooms.SelectionChanged += RoomsGrid_SelectionChanged;
            UpdateSelectionActions();
        }

        private void RestoreSelectionByRoomId(int roomId)
        {
            DataGridViewRow row = kdgvRooms.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(candidate =>
                {
                    var room = candidate.DataBoundItem as RoomManagementRow;
                    return candidate.Visible && room != null && room.RoomId == roomId;
                });
            if (row == null || row.Index < 0 || row.Index >= kdgvRooms.Rows.Count) return;

            DataGridViewCell firstVisibleCell = row.Cells.Cast<DataGridViewCell>()
                .FirstOrDefault(cell => cell.RowIndex == row.Index && cell.ColumnIndex >= 0 &&
                    cell.ColumnIndex < kdgvRooms.Columns.Count && kdgvRooms.Columns[cell.ColumnIndex].Visible);
            if (firstVisibleCell == null) return;

            row.Selected = true;
            kdgvRooms.CurrentCell = firstVisibleCell;
        }

        private void RealtimeService_OccupancyChanged(object sender, RealtimeEventReceivedEventArgs<OccupancyChangedData> args)
        {
            Trace.TraceInformation("Room module received occupancy.changed.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_ConnectionRestored(object sender, RealtimeConnectionRestoredEventArgs args)
        {
            Trace.TraceInformation("Room module received Socket.IO connection restoration.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_StateChanged(object sender, RealtimeConnectionStateChangedEventArgs args)
        {
            UpdateFallbackTimer();
        }

        private void RoomVisibilityChanged(object sender, EventArgs args)
        {
            UpdateFallbackTimer();
        }

        private async void FallbackTimer_Tick(object sender, EventArgs args)
        {
            if (IsModuleActive())
                await RequestRoomsRefreshAsync(false);
        }

        private void UpdateFallbackTimer()
        {
            if (_fallbackTimer == null || _disposed || IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(UpdateFallbackTimer)); }
                catch (InvalidOperationException) { }
                return;
            }
            if (!IsModuleActive())
            {
                _fallbackTimer.Stop();
                return;
            }

            int interval = _realtimeService != null && _realtimeService.IsConnected
                ? ConnectedRefreshIntervalMilliseconds : DisconnectedRefreshIntervalMilliseconds;
            if (_fallbackTimer.Interval != interval) _fallbackTimer.Interval = interval;
            if (!_fallbackTimer.Enabled) _fallbackTimer.Start();
        }

        private void QueueRealtimeRefresh()
        {
            if (_disposed || IsDisposed || Disposing) return;
            if (!IsHandleCreated)
            {
                return;
            }
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(QueueRealtimeRefresh)); }
                catch (InvalidOperationException) { }
                return;
            }

            if (!IsModuleActive())
            {
                return;
            }
            if (_roomOperationInProgress)
            {
                _automaticRefreshDeferred = true;
                return;
            }
            _realtimeRefreshPending = true;
            if (_eventRefreshTask != null && !_eventRefreshTask.IsCompleted) return;
            _eventRefreshCancellation = new CancellationTokenSource();
            _eventRefreshTask = DebounceRealtimeRefreshAsync(_eventRefreshCancellation);
        }

        private async Task DebounceRealtimeRefreshAsync(CancellationTokenSource cancellation)
        {
            try
            {
                while (!cancellation.IsCancellationRequested && IsModuleActive())
                {
                    await Task.Delay(125, cancellation.Token).ConfigureAwait(true);
                    if (!_realtimeRefreshPending) return;
                    _realtimeRefreshPending = false;
                    if (_roomOperationInProgress)
                    {
                        _automaticRefreshDeferred = true;
                        return;
                    }
                    await RequestRoomsRefreshAsync(false).ConfigureAwait(true);
                }
            }
            catch (OperationCanceledException) { }
            finally
            {
                if (ReferenceEquals(_eventRefreshCancellation, cancellation)) _eventRefreshCancellation = null;
                cancellation.Dispose();
            }
        }

        private bool IsModuleActive()
        {
            return !_disposed && !IsDisposed && !Disposing && Parent != null && Visible;
        }

        private void UcRoom_Disposed(object sender, EventArgs args)
        {
            _disposed = true;
            VisibleChanged -= RoomVisibilityChanged;
            ParentChanged -= RoomVisibilityChanged;
            if (_fallbackTimer != null)
            {
                _fallbackTimer.Stop();
                _fallbackTimer.Tick -= FallbackTimer_Tick;
                _fallbackTimer.Dispose();
            }
            _detailsMenu?.Dispose();
            if (_eventRefreshCancellation != null)
            {
                _eventRefreshCancellation.Cancel();
                _eventRefreshCancellation = null;
            }
            if (_realtimeService != null)
            {
                _realtimeService.OccupancyChanged -= RealtimeService_OccupancyChanged;
                _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                _realtimeService.StateChanged -= RealtimeService_StateChanged;
            }
        }

        private static bool Contains(string value, string term)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void RoomFilter_Changed(object sender, EventArgs e)
        {
            ApplyRoomFilters(true);
        }

        private void ConfigureGridColumns()
        {
            if (kdgvRooms.Columns.Count == 0) return;
            kdgvRooms.Columns[nameof(RoomManagementRow.RoomId)].HeaderText = "ID";
            kdgvRooms.Columns[nameof(RoomManagementRow.RoomId)].Visible = false;
            kdgvRooms.Columns[nameof(RoomManagementRow.Room)].HeaderText = "Room";
            kdgvRooms.Columns[nameof(RoomManagementRow.Device)].HeaderText = "Device";
            kdgvRooms.Columns[nameof(RoomManagementRow.LastActivity)].HeaderText = "Last Activity";
            kdgvRooms.Columns[nameof(RoomManagementRow.Occupancy)].HeaderText = "Occupancy";
            kdgvRooms.Columns[nameof(RoomManagementRow.Status)].HeaderText = "Status";
        }

        private RoomModel SelectedRoom
        {
            get
            {
                var row = kdgvRooms.SelectedRows.Count == 0
                    ? null
                    : kdgvRooms.SelectedRows[0].DataBoundItem as RoomManagementRow;
                return row == null ? null : _rooms.FirstOrDefault(item => item.room_id == row.RoomId);
            }
        }

        private void RoomsGrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectionActions();
        }

        private void UpdateSelectionActions()
        {
            var room = SelectedRoom;
            _editButton.Enabled = room != null;
            _deactivateButton.Enabled = room != null && room.is_active;
            btnPermanentlyDelete.Enabled = room != null && room.device == null;
            txtRoomID.Text = room == null ? string.Empty : room.room_id.ToString(CultureInfo.InvariantCulture);
            txtRoomName.Text = room == null ? string.Empty : room.room_name;
            cbStatus.Items.Clear();
            if (room != null)
            {
                cbStatus.Items.Add(room.is_active ? "Active" : "Inactive");
                cbStatus.SelectedIndex = 0;
            }
            dtpCreatedAt.Checked = room?.last_occupancy_update != null;
            if (room?.last_occupancy_update != null)
                dtpCreatedAt.Value = room.last_occupancy_update.Value.LocalDateTime;
        }

        private async Task AddRoomAsync()
        {
            using (var editor = new RoomEditorForm())
            {
                _roomOperationInProgress = true;
                try
                {
                    if (editor.ShowDialog(FindForm()) != DialogResult.OK) return;
                    await _service.CreateRoomAsync(editor.GetRequest(), null);
                    await LoadRoomsAsync(true);
                }
                catch (Exception ex) { ShowError(ex); }
                finally { await FinishRoomOperationAsync(); }
            }
        }

        private async Task EditSelectedRoomAsync()
        {
            var selected = SelectedRoom;
            if (selected == null) return;
            using (var editor = new RoomEditorForm(selected))
            {
                _roomOperationInProgress = true;
                try
                {
                    if (editor.ShowDialog(FindForm()) != DialogResult.OK) return;
                    var request = editor.GetRequest();
                    await _service.UpdateRoomAsync(selected.room_id, request, null);
                    await LoadRoomsAsync(true);
                }
                catch (Exception ex) { ShowError(ex); }
                finally { await FinishRoomOperationAsync(); }
            }
        }

        private async Task FinishRoomOperationAsync()
        {
            _roomOperationInProgress = false;
            if ((!_automaticRefreshDeferred && !_refreshQueued) || _disposed || IsDisposed || Disposing) return;
            bool showErrors = _queuedRefreshShowsErrors;
            _automaticRefreshDeferred = false;
            _refreshQueued = false;
            _queuedRefreshShowsErrors = false;
            await RequestRoomsRefreshAsync(showErrors);
        }

        private async Task DeactivateSelectedRoomAsync()
        {
            var selected = SelectedRoom;
            if (selected == null || !RoomEditorForm.ConfirmDeactivation(this, selected)) return;
            _roomOperationInProgress = true;
            try { await _service.DeactivateRoomAsync(selected.room_id, null); await LoadRoomsAsync(true); }
            catch (Exception ex) { ShowError(ex); }
            finally { await FinishRoomOperationAsync(); }
        }

        private async Task PermanentlyDeleteSelectedRoomAsync()
        {
            var selected = SelectedRoom;
            if (selected == null) return;
            string message = "Permanently delete room " + selected.room_number +
                "? This cannot be undone. Rooms with an assigned device, assistance requests, " +
                "emergency records, or protected history cannot be deleted.";
            if (MessageBox.Show(this, message, "Permanently delete room",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            _roomOperationInProgress = true;
            try
            {
                await _service.PermanentlyDeleteRoomAsync(selected.room_id, null);
                await LoadRoomsAsync(true);
                RoomDeleted?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception ex) { ShowError(ex); }
            finally { await FinishRoomOperationAsync(); }
        }

        private async Task OpenDetailsAsync()
        {
            var selected = SelectedRoom;
            if (selected == null) return;
            _roomOperationInProgress = true;
            try
            {
                RoomModel latest = await _service.GetRoomAsync(selected.room_id, null);
                if (latest == null || IsDisposed || Disposing) return;
                using (var details = new RoomManagement(latest, _service)) details.ShowDialog(FindForm());
                await LoadRoomsAsync(true);
            }
            catch (Exception ex) { ShowError(ex); }
            finally { await FinishRoomOperationAsync(); }
        }

        private void ShowError(Exception ex)
        {
            if (ex is AuthenticationSessionEndedException || IsDisposed || Disposing) return;
            var apiError = ex as ApiException;
            MessageBox.Show(this, apiError != null ? apiError.GetDisplayMessage() : ex.Message, "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            await AddRoomAsync();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            await EditSelectedRoomAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await DeactivateSelectedRoomAsync();
        }

        private async void btnPermanentlyDelete_Click(object sender, EventArgs e)
        {
            await PermanentlyDeleteSelectedRoomAsync();
        }
    }
}
