using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public sealed partial class ucEmergencyControl : UserControl
    {
        private enum RecipientMode { Single, Selected, All }

        private readonly EmergencyService _service;
        private readonly RoomService _roomService;
        private readonly DeviceMonitoringService _deviceService;
        private readonly Timer _refreshTimer;
        private readonly Timer _eventRefreshTimer;
        private readonly Font _rowFont = new Font("Segoe UI", 8F);
        private IRealtimeService _realtimeService;
        private readonly List<RoomModel> _rooms = new List<RoomModel>();
        private readonly List<DeviceMonitoringStatusModel> _devices = new List<DeviceMonitoringStatusModel>();
        private readonly List<EmergencyBroadcastModel> _broadcasts = new List<EmergencyBroadcastModel>();
        private int _broadcastTotal;
        private readonly Dictionary<int, EmergencyEligibilityModel> _eligibility =
            new Dictionary<int, EmergencyEligibilityModel>();
        private readonly FlowLayoutPanel _actionPanel = new FlowLayoutPanel();
        private readonly ComboBox _actionTarget = new ComboBox();
        private readonly Dictionary<string, Button> _actionButtons = new Dictionary<string, Button>();
        private readonly HashSet<int> _selectedRoomIds = new HashSet<int>();
        private readonly Dictionary<int, CheckBox> _roomChecks = new Dictionary<int, CheckBox>();
        private readonly ToolTip _recipientToolTip = new ToolTip();
        private RecipientMode _mode = RecipientMode.Selected;
        private bool _loading;
        private bool _refreshQueued;
        private bool _recipientRefreshQueued;
        private bool _hasLoadedData;
        private bool _submitting;
        private bool _loadedRecipients;
        private bool _updatingChecks;
        private bool _sizingTargetRows;
        private int? _viewBroadcastId;
        private EmergencyBroadcastModel _viewBroadcast;
        private int? _correctionSourceId;
        private Func<Task> _uncertainMutation;
        private string _uncertainAction;
        public ucEmergencyControl()
        {
            InitializeComponent();
            ArrangeActionArea();
            ConfigureOperationalActions();
            ConfigureSendAppearance();
            _message.TextChanged += (sender, args) => UpdateMessageBytes();
            UpdateMessageBytes();
            Disposed += (sender, args) => _rowFont.Dispose();
            Disposed += (sender, args) => _recipientToolTip.Dispose();
            _scrollHost.Resize += (sender, args) => SizeLayout();
            _targetList.Resize += (sender, args) => SizeTargetRows();
            SizeLayout();
        }

        private void ConfigureSendAppearance()
        {
            _send.EnabledChanged += (sender, args) => UpdateSendAppearance();
            _send.GotFocus += (sender, args) => UpdateSendAppearance();
            _send.LostFocus += (sender, args) => UpdateSendAppearance();
            UpdateSendAppearance();
        }

        private void UpdateSendAppearance()
        {
            _send.BackColor = _send.Enabled ? AppUiPalette.Red : Color.FromArgb(231, 218, 220);
            _send.ForeColor = _send.Enabled ? Color.White : AppUiPalette.Muted;
            _send.FlatAppearance.BorderSize = _send.Focused && _send.Enabled ? 2 : 0;
            _send.FlatAppearance.BorderColor = Color.FromArgb(101, 34, 40);
        }

        private void SizeTargetRows()
        {
            if (_sizingTargetRows || IsDisposed || Disposing) return;
            _sizingTargetRows = true;
            try
            {
                _targetList.SuspendLayout();
                int width = Math.Max(100, _targetList.ClientSize.Width - 24);
                foreach (Control row in _targetList.Controls)
                {
                    row.Width = width;
                    int textHeight = TextRenderer.MeasureText(row.Text, _rowFont,
                        new Size(Math.Max(40, width - 16), int.MaxValue),
                        TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
                    row.Height = Math.Max(36, textHeight + 12);
                }
            }
            finally
            {
                _targetList.ResumeLayout();
                _sizingTargetRows = false;
            }
        }

        private void ArrangeActionArea()
        {
            // Keep the existing selection summary and Send button visible while the
            // recipient editor, monitoring details, and history scroll independently.
            visual25.Controls.Remove(visual36);
            visual25.RowStyles.RemoveAt(7);
            visual25.RowCount = 7;
            Controls.Remove(_scrollHost);

            var shell = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                BackColor = BackColor
            };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));

            _scrollHost.Dock = DockStyle.Fill;
            _scrollHost.Margin = Padding.Empty;
            visual36.Dock = DockStyle.Fill;
            visual36.Margin = new Padding(18, 8, 18, 8);
            visual36.ColumnStyles[0] = new ColumnStyle(SizeType.Percent, 100F);
            visual36.ColumnStyles[1] = new ColumnStyle(SizeType.Absolute, 320F);
            shell.Controls.Add(_scrollHost, 0, 0);
            shell.Controls.Add(visual36, 0, 1);
            Controls.Add(shell);
        }

        private void ConfigureOperationalActions()
        {
            visual40.RowCount = 7;
            visual40.RowStyles[5].SizeType = SizeType.Absolute;
            visual40.RowStyles[5].Height = 104F;
            visual40.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            visual40.SetRow(_targetList, 6);
            _actionPanel.Dock = DockStyle.Fill;
            _actionPanel.AutoScroll = true;
            _actionPanel.WrapContents = true;
            _actionPanel.BackColor = Color.White;
            _actionTarget.Width = 110;
            _actionTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            _actionTarget.SelectedIndexChanged += (sender, args) => UpdateOperationalActions();
            _actionPanel.Controls.Add(_actionTarget);
            foreach (string action in new[] { "RESOLVE", "RESOLVE_ALL", "CANCEL", "CANCEL_ALL" })
            {
                var button = new Button { Text = action.Replace('_', ' '), Width = 92, Height = 28,
                    FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8F),
                    BackColor = AppUiPalette.AccentSoft, ForeColor = AppUiPalette.Text };
                button.Click += async (sender, args) => await RunActionAsync(action);
                _actionButtons[action] = button;
                _actionPanel.Controls.Add(button);
            }
            visual40.Controls.Add(_actionPanel, 0, 5);
            UpdateOperationalActions();
        }

        private void UpdateMessageBytes()
        {
            int count = EmergencyService.MessageBytes(_message.Text.Trim());
            visual34.Text = "Emergency message  •  " + count + "/60 UTF-8 bytes";
            visual34.ForeColor = count > 60 ? AppUiPalette.Red : AppUiPalette.Muted;
            UpdateSelection();
        }

        private void SizeLayout()
        {
            if (_layout == null || _scrollHost == null) return;
            _layout.Size = new Size(Math.Max(1046, _scrollHost.ClientSize.Width - 6),
                Math.Max(840, _scrollHost.ClientSize.Height - 6));
        }

        public ucEmergencyControl(EmergencyService service, RoomService roomService,
            DeviceMonitoringService deviceService)
            : this(service, roomService, deviceService, null)
        {
        }

        public ucEmergencyControl(EmergencyService service, RoomService roomService,
            DeviceMonitoringService deviceService,
            IRealtimeService realtimeService) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _realtimeService = realtimeService;
            WireRuntimeEvents();
            if (_realtimeService != null)
            {
                _realtimeService.EmergencyBroadcastUpdated += RealtimeService_EmergencyBroadcastUpdated;
                _realtimeService.EmergencyLifecycleUpdated += RealtimeService_EmergencyLifecycleUpdated;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }
            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
            _eventRefreshTimer = new Timer { Interval = 250 };
            _eventRefreshTimer.Tick += EventRefreshTimer_Tick;
            Disposed += UcEmergencyControl_Disposed;
        }

        public Task ActivateAsync() { return RefreshDataAsync(); }

        public Task RefreshDataAsync()
        {
            return RefreshDataAsync(false, true);
        }

        private async Task RefreshDataAsync(bool background, bool refreshRecipients)
        {
            if (_service == null) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(async () => await RefreshDataAsync(background, refreshRecipients))); }
                catch (InvalidOperationException) { }
                return;
            }
            if (_loading || _submitting)
            {
                _refreshQueued = true;
                _recipientRefreshQueued |= refreshRecipients;
                return;
            }

            _loading = true;
            if (!_hasLoadedData && !background)
                _status.Text = "Loading rooms, devices and broadcasts…";
            try
            {
                do
                {
                    _refreshQueued = false;
                    refreshRecipients |= _recipientRefreshQueued;
                    refreshRecipients |= !_loadedRecipients;
                    _recipientRefreshQueued = false;
                    Trace.TraceInformation("Emergency Control REST refresh started.");
                    var roomsTask = refreshRecipients ? _roomService.GetRoomsAsync(null) : null;
                    var devicesTask = refreshRecipients ? _deviceService.GetDeviceStatusesAsync(null) : null;
                    var broadcastsTask = _service.GetBroadcastPageAsync(
                        _pager.PageSize, (_pager.CurrentPage - 1) * _pager.PageSize);
                    if (refreshRecipients)
                        await Task.WhenAll(roomsTask, devicesTask, broadcastsTask);
                    else
                        await broadcastsTask;
                    if (IsDisposed || Disposing) return;
                    if (broadcastsTask.Result == null ||
                        (refreshRecipients && (roomsTask.Result == null || devicesTask.Result == null)))
                        throw new InvalidOperationException("The emergency data response is incomplete.");

                    List<RoomModel> rooms = refreshRecipients
                        ? roomsTask.Result : null;
                    List<DeviceMonitoringStatusModel> devices = refreshRecipients
                        ? devicesTask.Result : null;
                    var page = broadcastsTask.Result;
                    List<EmergencyBroadcastModel> broadcasts = page.items;
                    if (broadcasts == null)
                        throw new InvalidOperationException("The emergency history response is incomplete.");
                    var eligibility = new Dictionary<int, EmergencyEligibilityModel>();
                    if (refreshRecipients)
                    {
                        foreach (var room in rooms.Where(r => r.is_active))
                            eligibility[room.room_id] = await _service.GetEligibilityAsync(room.room_id);
                    }
                    int? selectedBroadcastId = _viewBroadcastId;
                    EmergencyBroadcastModel selectedBroadcast = selectedBroadcastId.HasValue
                        ? broadcasts.FirstOrDefault(b => b.broadcast_id == selectedBroadcastId.Value)
                        : null;
                    if (selectedBroadcast == null) selectedBroadcast = broadcasts.FirstOrDefault();
                    if (selectedBroadcast != null)
                    {
                        var summary = selectedBroadcast;
                        selectedBroadcast = await _service.GetBroadcastAsync(summary.broadcast_id, null);
                        selectedBroadcast.created_at = summary.created_at;
                        selectedBroadcast.created_by = summary.created_by;
                        selectedBroadcast.target_count = summary.target_count;
                    }
                    if (IsDisposed || Disposing) return;
                    if (_viewBroadcastId != selectedBroadcastId)
                    {
                        _refreshQueued = true;
                        continue;
                    }

                    if (refreshRecipients)
                    {
                        _rooms.Clear();
                        _rooms.AddRange(rooms);
                        _devices.Clear();
                        _devices.AddRange(devices);
                        _eligibility.Clear();
                        foreach (var pair in eligibility) _eligibility[pair.Key] = pair.Value;
                    }
                    _broadcasts.Clear();
                    _broadcasts.AddRange(broadcasts);
                    _broadcastTotal = page.total;
                    if (refreshRecipients) _loadedRecipients = true;
                    _hasLoadedData = true;
                    _viewBroadcast = selectedBroadcast;
                    _viewBroadcastId = selectedBroadcast?.broadcast_id;
                    if (refreshRecipients) RebuildRecipients();
                    RenderSummary();
                    RenderHistory();
                    RenderMonitoring();
                    _status.Text = "Updated " + DateTime.Now.ToString("h:mm:ss tt") +
                        (_realtimeService != null && _realtimeService.IsConnected
                            ? "  •  Live updates enabled; refreshes every 30 seconds"
                            : "  •  Refreshes every 30 seconds");
                    Trace.TraceInformation("Emergency Control REST refresh completed: {0} broadcasts; selected={1}.",
                        _broadcasts.Count, _viewBroadcastId.HasValue ? _viewBroadcastId.Value.ToString() : "none");
                    refreshRecipients = false;
                }
                while (_refreshQueued && !_submitting && !IsDisposed && !Disposing);
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                Trace.TraceError("Emergency Control REST refresh failed: {0}.", error.GetType().Name);
                if (!_hasLoadedData)
                {
                    _status.Text = ErrorText(error);
                    _loadedRecipients = false;
                    _send.Enabled = false;
                }
                else
                {
                    _status.Text = "Emergency data may be stale. " + ErrorText(error);
                }
            }
            finally
            {
                _loading = false;
                if (!IsDisposed && !Disposing) UpdateSelection();
            }
            if (_refreshQueued && !_submitting && !IsDisposed && !Disposing)
                await RefreshDataAsync(background, refreshRecipients || _recipientRefreshQueued);
        }

        private void WireRuntimeEvents()
        {
            _singleMode.CheckedChanged += (sender, args) =>
            {
                if (_singleMode.Checked) ChangeMode(RecipientMode.Single);
            };
            _selectedMode.CheckedChanged += (sender, args) =>
            {
                if (_selectedMode.Checked) ChangeMode(RecipientMode.Selected);
            };
            _allMode.CheckedChanged += (sender, args) =>
            {
                if (_allMode.Checked) ChangeMode(RecipientMode.All);
            };
            _singleRoom.SelectedIndexChanged += (sender, args) => UpdateSelection();
            _message.TextChanged += (sender, args) => UpdateSelection();
            _send.Click += async (sender, args) => await SendAsync();
            _history.CellContentClick += async (sender, args) =>
            {
                if (args.RowIndex < 0 || args.ColumnIndex != 5) return;
                var item = _history.Rows[args.RowIndex].Tag as EmergencyBroadcastModel;
                if (item != null) await ViewBroadcastAsync(item.broadcast_id);
            };
            _pager.PageChanged += async (sender, args) => await RefreshDataAsync(false, false);
        }

        private async void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (Parent != null && Visible && !IsDisposed && !Disposing)
                await RefreshDataAsync(true, true);
        }

        private async void EventRefreshTimer_Tick(object sender, EventArgs e)
        {
            _eventRefreshTimer.Stop();
            if (!IsDisposed && !Disposing)
                await RefreshDataAsync(true, true);
        }

        private void RealtimeService_EmergencyBroadcastUpdated(object sender,
            RealtimeEventReceivedEventArgs<EmergencyBroadcastUpdatedData> args)
        {
            EmergencyBroadcastUpdatedData data = args == null ? null : args.Envelope?.data;
            if (data == null || IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<object,
                        RealtimeEventReceivedEventArgs<EmergencyBroadcastUpdatedData>>(
                        RealtimeService_EmergencyBroadcastUpdated), sender, args);
                }
                catch (InvalidOperationException) { }
                return;
            }

            Trace.TraceInformation(
                "Emergency Control received emergency.broadcast_updated for broadcast_id={0}, target_id={1}; scheduling REST synchronization.",
                data.broadcast_id, data.target_id);
            if (Parent == null || !Visible) return;
            _eventRefreshTimer.Stop();
            _eventRefreshTimer.Start();
        }

        private void RealtimeService_EmergencyLifecycleUpdated(object sender,
            RealtimeEventReceivedEventArgs<EmergencyLifecycleUpdatedData> args)
        {
            if (args?.Envelope?.data == null || IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<object,
                        RealtimeEventReceivedEventArgs<EmergencyLifecycleUpdatedData>>(
                        RealtimeService_EmergencyLifecycleUpdated), sender, args);
                }
                catch (InvalidOperationException) { }
                return;
            }
            if (Parent == null || !Visible) return;
            _eventRefreshTimer.Stop();
            _eventRefreshTimer.Start();
        }

        private void RealtimeService_ConnectionRestored(object sender,
            RealtimeConnectionRestoredEventArgs args)
        {
            if (args == null || !args.IsReconnection || IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<object, RealtimeConnectionRestoredEventArgs>(
                        RealtimeService_ConnectionRestored), sender, args);
                }
                catch (InvalidOperationException) { }
                return;
            }
            Trace.TraceInformation("Emergency Control scheduling REST synchronization after Socket.IO reconnection.");
            if (Parent == null || !Visible) return;
            _eventRefreshTimer.Stop();
            _eventRefreshTimer.Start();
        }

        private void UcEmergencyControl_Disposed(object sender, EventArgs e)
        {
            if (_realtimeService != null)
            {
                _realtimeService.EmergencyBroadcastUpdated -= RealtimeService_EmergencyBroadcastUpdated;
                _realtimeService.EmergencyLifecycleUpdated -= RealtimeService_EmergencyLifecycleUpdated;
                _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                _realtimeService = null;
            }
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Tick -= RefreshTimer_Tick;
                _refreshTimer.Dispose();
            }
            if (_eventRefreshTimer != null)
            {
                _eventRefreshTimer.Stop();
                _eventRefreshTimer.Tick -= EventRefreshTimer_Tick;
                _eventRefreshTimer.Dispose();
            }
            Disposed -= UcEmergencyControl_Disposed;
        }

        private void ChangeMode(RecipientMode mode)
        {
            _mode = mode;
            _singleRoom.Visible = mode == RecipientMode.Single;
            var body = _singleRoom.Parent as TableLayoutPanel;
            if (body != null) body.RowStyles[3].Height = mode == RecipientMode.Single ? 38 : 0;
            _roomList.Visible = mode != RecipientMode.Single;
            _updatingChecks = true;
            foreach (var pair in _roomChecks)
            {
                pair.Value.Checked = _eligibility.ContainsKey(pair.Key) &&
                    _eligibility[pair.Key].eligible &&
                    (mode == RecipientMode.All || _selectedRoomIds.Contains(pair.Key));
                pair.Value.Enabled = mode == RecipientMode.Selected &&
                    _eligibility.ContainsKey(pair.Key) && _eligibility[pair.Key].eligible;
                pair.Value.BackColor = pair.Value.Checked ? AppUiPalette.AccentSoft : Color.White;
                pair.Value.Text = RoomName(pair.Key) + "\n" + RecipientDescription(pair.Key);
            }
            _updatingChecks = false;
            UpdateSelection();
        }

        private List<RoomModel> EligibleRooms()
        {
            var registeredRoomIds = new HashSet<int>(_devices.Where(d =>
                d.room != null && d.registration_status == "REGISTERED")
                .Select(d => d.room.room_id));
            return _rooms.Where(r => r.is_active && registeredRoomIds.Contains(r.room_id)
                && _eligibility.ContainsKey(r.room_id) && _eligibility[r.room_id].eligible)
                .OrderBy(r => r.room_number).ToList();
        }

        private string RoomName(int id)
        {
            var room = _rooms.FirstOrDefault(r => r.room_id == id);
            return room == null ? "Room #" + id :
                (!string.IsNullOrWhiteSpace(room.room_name) ? room.room_name : "Room " + room.room_number);
        }

        private string RoomDeviceStatus(int roomId)
        {
            var device = _devices.FirstOrDefault(d => d.room != null && d.room.room_id == roomId &&
                d.registration_status == "REGISTERED");
            return device == null ? "No registered device" :
                (string.IsNullOrWhiteSpace(device.current_status) ? "UNKNOWN" : device.current_status);
        }

        private string RecipientDescription(int roomId)
        {
            EmergencyEligibilityModel status;
            if (!_eligibility.TryGetValue(roomId, out status)) return "Eligibility unavailable";
            if (!status.eligible)
                return status.conflict_reasons != null && status.conflict_reasons.Count > 0
                    ? string.Join("; ", status.conflict_reasons) : "Not eligible for EM1";
            return RoomDeviceStatus(roomId);
        }

        private void RebuildRecipients()
        {
            int? previousSingle = (_singleRoom.SelectedItem as RoomChoice)?.Id;
            var eligible = EligibleRooms();
            _selectedRoomIds.IntersectWith(eligible.Select(r => r.room_id));
            _singleRoom.BeginUpdate();
            _singleRoom.Items.Clear();
            foreach (var room in _rooms.Where(r => r.is_active).OrderBy(r => r.room_number))
                _singleRoom.Items.Add(new RoomChoice { Id = room.room_id,
                    Text = RoomName(room.room_id) + "  •  " + RecipientDescription(room.room_id) });
            int selectedIndex = -1;
            for (int i = 0; i < _singleRoom.Items.Count; i++)
                if (((RoomChoice)_singleRoom.Items[i]).Id == previousSingle) selectedIndex = i;
            _singleRoom.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (_singleRoom.Items.Count > 0 ? 0 : -1);
            _singleRoom.EndUpdate();
            _roomList.SuspendLayout();
            DisposeChildControls(_roomList);
            _roomChecks.Clear();
            foreach (var room in _rooms.Where(r => r.is_active).OrderBy(r => r.room_number))
            {
                int roomId = room.room_id;
                bool canSend = _eligibility.ContainsKey(roomId) && _eligibility[roomId].eligible;
                var check = new CheckBox { Appearance = Appearance.Button, AutoSize = false,
                    Size = new Size(220, 54), Margin = new Padding(3), TextAlign = ContentAlignment.MiddleLeft,
                    Checked = canSend && _selectedRoomIds.Contains(roomId),
                    Enabled = canSend && _mode == RecipientMode.Selected,
                    Text = RoomName(roomId) + "\n" + RecipientDescription(roomId),
                    Font = _rowFont, FlatStyle = FlatStyle.Flat,
                    BackColor = canSend && _selectedRoomIds.Contains(roomId)
                        ? AppUiPalette.AccentSoft : Color.White };
                check.FlatAppearance.BorderColor = AppUiPalette.Border;
                _recipientToolTip.SetToolTip(check, RecipientDescription(roomId));
                check.CheckedChanged += (sender, args) =>
                {
                    if (_updatingChecks) return;
                    if (check.Checked) _selectedRoomIds.Add(roomId);
                    else _selectedRoomIds.Remove(roomId);
                    check.BackColor = check.Checked ? AppUiPalette.AccentSoft : Color.White;
                    check.Text = RoomName(roomId) + "\n" + RecipientDescription(roomId);
                    UpdateSelection();
                };
                _roomChecks[roomId] = check;
                _roomList.Controls.Add(check);
            }
            _roomList.ResumeLayout();
            ChangeMode(_mode);
        }

        private sealed class RoomChoice
        {
            public int Id;
            public string Text;
            public override string ToString() { return Text; }
        }

        private sealed class TargetChoice
        {
            public int Id;
            public string Text;
            public override string ToString() { return Text; }
        }

        private static void DisposeChildControls(Control parent)
        {
            while (parent.Controls.Count > 0)
            {
                Control child = parent.Controls[0];
                parent.Controls.RemoveAt(0);
                child.Dispose();
            }
        }

        private List<RoomModel> SelectedRooms()
        {
            var eligible = EligibleRooms();
            if (_mode == RecipientMode.All) return eligible;
            if (_mode == RecipientMode.Single)
            {
                var choice = _singleRoom.SelectedItem as RoomChoice;
                return choice == null ? new List<RoomModel>() : eligible.Where(r => r.room_id == choice.Id).ToList();
            }
            return eligible.Where(r => _selectedRoomIds.Contains(r.room_id)).ToList();
        }

        private void UpdateSelection()
        {
            if (_send == null || IsDisposed) return;
            var rooms = SelectedRooms();
            int offline = rooms.Count(r => RoomDeviceStatus(r.room_id) != "ONLINE");
            _send.Text = "Send Emergency Broadcast to " + rooms.Count + " " +
                (rooms.Count == 1 ? "Room" : "Rooms");
            if (_uncertainMutation != null && _uncertainAction == "SEND")
                _send.Text = "Check previous emergency request";
            bool correctionReady = !_correctionSourceId.HasValue ||
                (_viewBroadcast != null && _viewBroadcast.broadcast_id == _correctionSourceId.Value
                    && _viewBroadcast.correction_ready);
            int bytes = EmergencyService.MessageBytes(_message.Text.Trim());
            _send.Enabled = !_submitting && (_uncertainMutation != null
                ? _uncertainAction == "SEND"
                : _loadedRecipients && rooms.Count > 0 &&
                  bytes >= 1 && bytes <= 60 && correctionReady);
            _selectionNote.Text = !correctionReady ? "Waiting for verified termination before correction." :
                rooms.Count == 0 ? "No eligible room. Check device provisioning and unresolved emergencies." :
                offline > 0 ? offline + " offline/unknown; delivery unconfirmed" :
                rooms.Count + " online " + (rooms.Count == 1 ? "room" : "rooms") + " selected";
            _selectionNote.ForeColor = offline > 0 ? AppUiPalette.Amber : AppUiPalette.Muted;
        }

        private async Task SendAsync()
        {
            if (_submitting || !_send.Enabled) return;
            if (_uncertainMutation != null)
            {
                if (_uncertainAction == "SEND") await RetryUncertainAsync();
                return;
            }
            var rooms = SelectedRooms();
            string message = _message.Text.Trim();
            if (rooms.Count == 0 || message.Length == 0) return;
            using (var dialog = new EmergencyConfirmationForm(rooms.Select(r => RoomName(r.room_id)).ToList(),
                rooms.Count(r => RoomDeviceStatus(r.room_id) != "ONLINE"), message))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;
            }
            _submitting = true;
            UpdateSelection();
            _status.Text = "Creating emergency broadcast…";
            string completion = null;
            var request = new CreateEmergencyBroadcastRequest
            {
                message_text = message,
                target_room_ids = rooms.Select(r => r.room_id).ToList(),
                supersedes_broadcast_id = _correctionSourceId
            };
            string requestKey = Guid.NewGuid().ToString("N");
            Func<Task> submit = async () =>
            {
                var created = await _service.CreateBroadcastAsync(request, null, requestKey);
                if (created == null || created.broadcast_id <= 0)
                    throw new InvalidOperationException("The server did not return a broadcast ID.");
                if (IsDisposed || Disposing) return;
                _viewBroadcastId = created.broadcast_id;
                _viewBroadcast = created;
                _correctionSourceId = null;
            };
            try
            {
                await submit();
                if (IsDisposed || Disposing) return;
                RenderMonitoring();
                completion = "Broadcast #" + _viewBroadcastId +
                    " created. Waiting for Gateway dispatch and Room Node receipt.";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                if (IsUncertain(error))
                {
                    _uncertainMutation = submit;
                    _uncertainAction = "SEND";
                }
                completion = ErrorText(error) + (_uncertainMutation == null
                    ? " Review the current state." :
                    " Outcome uncertain. Retrying once with the same request key.");
            }
            finally
            {
                _submitting = false;
                if (!IsDisposed && !Disposing)
                {
                    UpdateSelection();
                    await RefreshDataAsync();
                    if (!IsDisposed && !Disposing && completion != null) _status.Text = completion;
                }
            }
            if (_uncertainMutation != null && !IsDisposed && !Disposing)
                await RetryUncertainAsync();
        }

        private async Task ViewBroadcastAsync(int id)
        {
            _viewBroadcastId = id;
            await RefreshDataAsync(false, false);
        }

        private void RenderSummary()
        {
            _activeCount.Text = _broadcasts.Count(b => b.unresolved_count > 0).ToString();
            var eligibleDevices = _devices.Where(d => d.room != null && d.room.is_active &&
                d.registration_status == "REGISTERED").ToList();
            _onlineCount.Text = eligibleDevices.Count(d => d.current_status == "ONLINE").ToString();
            _offlineCount.Text = eligibleDevices.Count(d => d.current_status == "OFFLINE").ToString();
        }

        private void RenderHistory()
        {
            _pager.SetTotalItems(_broadcastTotal);
            _history.Rows.Clear();
            int selectedRowIndex = -1;
            foreach (var item in _broadcasts)
            {
                int acknowledged = item.delivery_counts != null &&
                    item.delivery_counts.ContainsKey("acknowledged")
                    ? item.delivery_counts["acknowledged"] : 0;
                string roomText = item.target_count + (item.target_count == 1 ? " room" : " rooms");
                int row = _history.Rows.Add("#" + item.broadcast_id, roomText,
                    FormatTime(item.created_at),
                    acknowledged + " / " + item.target_count,
                    LifecycleStatus(_viewBroadcast != null &&
                        _viewBroadcast.broadcast_id == item.broadcast_id ? _viewBroadcast : item),
                    "View details");
                _history.Rows[row].Tag = item;
                if (_viewBroadcastId.HasValue && item.broadcast_id == _viewBroadcastId.Value)
                    selectedRowIndex = row;
            }
            _history.ClearSelection();
            if (selectedRowIndex >= 0 && selectedRowIndex < _history.Rows.Count &&
                _history.Columns.Count > 0 && _history.Columns[0].Visible &&
                _history.Rows[selectedRowIndex].Visible)
                _history.Rows[selectedRowIndex].Selected = true;
        }

        private void RenderMonitoring()
        {
            var item = _viewBroadcast;
            DisposeChildControls(_targetList);
            if (item == null)
            {
                _monitorHeadline.Text = "No emergency broadcasts";
                _monitorMeta.Text = "Create a broadcast to monitor delivery.";
                _monitorMessage.Text = "";
                _monitorProgressText.Text = "Confirmed receipt: 0 / 0";
                _progress.Value = 0;
                _actionTarget.Items.Clear();
                UpdateOperationalActions();
                return;
            }
            var targets = item.targets ?? new List<EmergencyTargetModel>();
            int acknowledged = targets.Count(t => t.delivery_status == "ACKNOWLEDGED");
            _monitorHeadline.Text = "EM1 #" + item.broadcast_id + "  •  " +
                LifecycleStatus(item) + "  •  " +
                (targets.Any(t => t.intent != null) ? "Awaiting verified Room Node stop" :
                    DeliveryStatus(targets));
            _monitorMeta.Text = FormatTime(item.created_at) + "  •  Administrator " +
                (item.created_by.HasValue ? "#" + item.created_by.Value : "unavailable") +
                "  •  " + targets.Count + " targeted rooms";
            _monitorMessage.Text = "Message: " + (item.message_text ?? "") +
                (_correctionSourceId == item.broadcast_id && item.correction_ready
                    ? "  •  Correction ready" : "");
            _monitorProgressText.Text = "Confirmed Room Node receipt: " + acknowledged + " / " + targets.Count;
            _progress.Value = targets.Count == 0 ? 0 : (int)Math.Round(100.0 * acknowledged / targets.Count);
            foreach (var target in targets)
            {
                string status = target.delivery_status ?? "UNKNOWN";
                string detail = target.reservation_state == "RELEASED"
                    ? (target.final_outcome == "CANCELLED" ? "Cancelled" : "Resolved")
                    : target.intent != null
                        ? (target.commands != null && target.commands.Any(c => c.kind == "STOP" &&
                            (c.state == "REJECTED" || c.state == "UNKNOWN"))
                            ? "Termination unconfirmed; use the same action again to request another attempt"
                            : "Termination pending; waiting for Room Node confirmation")
                        : status == "ACKNOWLEDGED" ? "Emergency active" :
                            target.commands != null && target.commands.Any(c => c.kind == "ALERT" &&
                                (c.state == "UNKNOWN" || c.state == "REJECTED"))
                                ? "Delivery unconfirmed" : "Awaiting delivery";
                var row = new Label { AutoSize = false, Height = 36,
                    Margin = new Padding(0, 0, 0, 3), Padding = new Padding(8, 5, 8, 5),
                    Text = RoomName(target.room_id) + "  •  " + detail,
                    TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = false,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = status == "FAILED" ? AppUiPalette.AmberSoft : AppUiPalette.Page,
                    ForeColor = status == "FAILED" ? AppUiPalette.Amber : AppUiPalette.Text,
                    Font = _rowFont };
                _targetList.Controls.Add(row);
            }
            int? previousTarget = (_actionTarget.SelectedItem as TargetChoice)?.Id;
            _actionTarget.Items.Clear();
            foreach (var target in targets)
                _actionTarget.Items.Add(new TargetChoice { Id = target.target_id,
                    Text = RoomName(target.room_id) });
            int selected = -1;
            for (int index = 0; index < _actionTarget.Items.Count; index++)
                if (((TargetChoice)_actionTarget.Items[index]).Id == previousTarget) selected = index;
            _actionTarget.SelectedIndex = selected >= 0 ? selected : (_actionTarget.Items.Count > 0 ? 0 : -1);
            UpdateOperationalActions();
            SizeTargetRows();
        }

        private void UpdateOperationalActions()
        {
            if (_actionButtons.Count == 0) return;
            var broadcast = _viewBroadcast;
            var choice = _actionTarget.SelectedItem as TargetChoice;
            var target = broadcast?.targets?.FirstOrDefault(t => choice != null &&
                t.target_id == choice.Id);
            foreach (var pair in _actionButtons)
            {
                string intent = pair.Key == "RESOLVE_ALL" ? "RESOLVE"
                    : pair.Key == "CANCEL_ALL" ? "CANCEL" : pair.Key;
                bool bulk = pair.Key == "RESOLVE_ALL" || pair.Key == "CANCEL_ALL";
                pair.Value.Enabled = !_submitting && (_uncertainMutation != null
                    ? pair.Key == _uncertainAction
                    : bulk
                        ? broadcast?.available_actions?.Contains(pair.Key) == true ||
                          broadcast?.targets?.Any(t => CanRecoverStop(t, intent)) == true
                        : CanTerminate(target, intent));
            }
        }

        private static bool CanRecoverStop(EmergencyTargetModel target, string intent)
        {
            return target != null && target.reservation_state == "UNRESOLVED" &&
                target.intent == intent &&
                target.available_actions?.Contains("RECOVER_STOP") == true &&
                target.commands?.Any(c => c.kind == "STOP" &&
                    (c.state == "UNKNOWN" || c.state == "REJECTED")) == true;
        }

        private static bool CanTerminate(EmergencyTargetModel target, string intent)
        {
            return target?.available_actions?.Contains(intent) == true ||
                CanRecoverStop(target, intent);
        }

        private bool PromptReason(string action, bool recovery, out string reason)
        {
            reason = null;
            using (var dialog = new ActionReasonForm(action + " emergency",
                recovery
                    ? "Request one more termination attempt. A system audit reason is used if left blank."
                    : "The alarm remains pending until verified Room Node termination.",
                "Confirm", false, action.IndexOf("Cancel", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return false;
                reason = dialog.Reason;
                return true;
            }
        }

        private async Task RunActionAsync(string action)
        {
            if (_submitting) return;
            if (_uncertainMutation != null)
            {
                if (action == _uncertainAction) await RetryUncertainAsync();
                return;
            }
            if (_viewBroadcast == null) return;
            var choice = _actionTarget.SelectedItem as TargetChoice;
            int broadcastId = _viewBroadcast.broadcast_id;
            int? targetId = choice?.Id;
            var targets = _viewBroadcast.targets ?? new List<EmergencyTargetModel>();
            var selectedTarget = targets.FirstOrDefault(t => targetId.HasValue && t.target_id == targetId.Value);
            bool bulk = action == "RESOLVE_ALL" || action == "CANCEL_ALL";
            string intent = action == "RESOLVE_ALL" ? "RESOLVE"
                : action == "CANCEL_ALL" ? "CANCEL" : action;
            var recoveryTargets = bulk
                ? targets.Where(t => CanRecoverStop(t, intent)).ToList()
                : CanRecoverStop(selectedTarget, intent)
                    ? new List<EmergencyTargetModel> { selectedTarget }
                    : new List<EmergencyTargetModel>();
            bool normalTermination = bulk
                ? _viewBroadcast.available_actions?.Contains(action) == true
                : selectedTarget?.available_actions?.Contains(intent) == true;
            if (!normalTermination && recoveryTargets.Count == 0)
            {
                _status.Text = "This action is no longer available. Refreshing the current emergency state.";
                await RefreshDataAsync(false, true);
                return;
            }
            string reason;
            if (!PromptReason(action.Replace('_', ' '), recoveryTargets.Count > 0,
                              out reason)) return;
            string recoveryReason = reason.Length == 0
                ? EmergencyService.SystemGeneratedStopRecoveryReason : reason;
            _submitting = true;
            UpdateOperationalActions();
            string requestKey = Guid.NewGuid().ToString("N");
            int requestedRecoveries = 0;
            int recoveryConflicts = 0;
            Func<Task> submit = async () =>
            {
                requestedRecoveries = 0;
                recoveryConflicts = 0;
                if (normalTermination)
                {
                    if (action == "RESOLVE_ALL")
                        await _service.ResolveAllAsync(broadcastId, reason, requestKey);
                    else if (action == "CANCEL_ALL")
                        await _service.CancelAllAsync(broadcastId, reason, requestKey);
                    else
                    {
                        if (!targetId.HasValue) throw new InvalidOperationException("Select a target.");
                        if (action == "RESOLVE")
                            await _service.ResolveAsync(broadcastId, targetId.Value, reason, requestKey);
                        else if (action == "CANCEL")
                            await _service.CancelAsync(broadcastId, targetId.Value, reason, requestKey);
                    }
                }
                foreach (var target in recoveryTargets)
                {
                    var stop = target.commands.First(c => c.kind == "STOP");
                    try
                    {
                        await _service.RecoverStopAsync(stop.command_id, recoveryReason,
                            requestKey + "-stop-" + target.target_id);
                        requestedRecoveries++;
                    }
                    catch (ApiException error) when (error.StatusCode == HttpStatusCode.Conflict)
                    {
                        recoveryConflicts++;
                    }
                }
            };
            string completion;
            Exception failure = null;
            try
            {
                await submit();
                completion = recoveryTargets.Count > 0
                    ? requestedRecoveries + " termination attempt(s) requested; " +
                      recoveryConflicts + " no longer eligible. Waiting for verified Room Node confirmation."
                    : action.Replace('_', ' ') + " accepted; verifying current target state.";
            }
            catch (Exception error)
            {
                failure = error;
                if (IsUncertain(error))
                {
                    _uncertainMutation = submit;
                    _uncertainAction = action;
                }
                completion = ErrorText(error) + (_uncertainMutation == null
                    ? " Current state will be refreshed." :
                    " Outcome uncertain. Retrying once with the same request key.");
            }
            finally
            {
                _submitting = false;
                await RefreshDataAsync(false, true);
                UpdateOperationalActions();
            }
            if (!IsDisposed && !Disposing) _status.Text = completion;
            if (failure != null && !IsUncertain(failure) && !IsDisposed && !Disposing)
                MessageBox.Show(FindForm(), completion, "Emergency action was not accepted",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            if (_uncertainMutation != null && !IsDisposed && !Disposing)
                await RetryUncertainAsync();
        }

        private async Task RetryUncertainAsync()
        {
            var retry = _uncertainMutation;
            if (retry == null || _submitting) return;
            _submitting = true;
            UpdateOperationalActions();
            string completion;
            try
            {
                await retry();
                _uncertainMutation = null;
                _uncertainAction = null;
                completion = "Original operation confirmed. Refreshing authoritative state.";
            }
            catch (Exception error)
            {
                if (!IsUncertain(error))
                {
                    _uncertainMutation = null;
                    _uncertainAction = null;
                }
                completion = ErrorText(error) + (_uncertainMutation == null
                    ? " Review the current state." :
                    " Outcome still uncertain. Use the same action again to check the original request.");
            }
            finally
            {
                _submitting = false;
                await RefreshDataAsync(false, true);
                UpdateOperationalActions();
            }
            if (!IsDisposed && !Disposing) _status.Text = completion;
        }

        private static bool IsUncertain(Exception error)
        {
            var api = error as ApiException;
            if (api != null) return (int)api.StatusCode >= 500;
            return error is HttpRequestException || error is TaskCanceledException;
        }

        private static string LifecycleStatus(EmergencyBroadcastModel item)
        {
            if (item.targets == null && !string.IsNullOrWhiteSpace(item.lifecycle_status))
                return item.lifecycle_status;
            var targets = item.targets;
            if (targets != null && targets.Count > 0)
            {
                if (targets.All(t => t.reservation_state == "RELEASED"))
                    return targets.All(t => t.final_outcome == "CANCELLED") ? "Cancelled"
                        : targets.All(t => t.final_outcome == "RESOLVED") ? "Resolved" : "Completed";
                if (targets.Any(t => t.intent != null && t.commands != null &&
                    t.commands.Any(c => c.kind == "STOP" &&
                        (c.state == "UNKNOWN" || c.state == "REJECTED"))))
                    return "Termination unconfirmed";
                if (targets.Any(t => t.intent != null)) return "Termination pending";
                if (targets.Any(t => t.commands != null && t.commands.Any(c => c.kind == "ALERT" &&
                    (c.state == "UNKNOWN" || c.state == "REJECTED"))))
                    return "Delivery unconfirmed";
                if (targets.Any(t => t.delivery_status == "ACKNOWLEDGED"))
                    return "Emergency active";
            }
            if (item.termination_pending_count > 0) return "Termination pending";
            if (item.unresolved_count == 0) return "Resolved";
            return "Awaiting delivery";
        }

        private static string DeliveryStatus(List<EmergencyTargetModel> targets)
        {
            if (targets.Count == 0) return "No recipients";
            if (targets.All(t => t.delivery_status == "ACKNOWLEDGED")) return "Receipt confirmed";
            if (targets.Any(t => t.delivery_status == "PENDING" || t.delivery_status == "DISPATCHED"))
                return targets.Any(t => t.delivery_status == "FAILED") ? "Delivering · some failed" :
                    targets.Any(t => t.delivery_status == "DISPATCHED") ? "Awaiting receipt" : "Awaiting dispatch";
            return targets.Any(t => t.delivery_status == "ACKNOWLEDGED") ? "Partially confirmed" : "Delivery failed";
        }

        private static string FormatTime(DateTimeOffset? value)
        {
            return value.HasValue ? value.Value.ToLocalTime().ToString("MMM d, yyyy  h:mm tt") : "Time unavailable";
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
            return "Unable to load emergency data: " + error.Message;
        }

        private void visual5_Click(object sender, EventArgs e)
        {

        }
    }

}
