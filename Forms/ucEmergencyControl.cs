using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public sealed class ucEmergencyControl : UserControl
    {
        private enum RecipientMode { Single, Selected, All }

        private readonly EmergencyService _service;
        private readonly RoomService _roomService;
        private readonly DeviceMonitoringService _deviceService;
        private readonly string _accessToken;
        private readonly Timer _refreshTimer = new Timer { Interval = 30000 };
        private readonly List<RoomModel> _rooms = new List<RoomModel>();
        private readonly List<DeviceMonitoringStatusModel> _devices = new List<DeviceMonitoringStatusModel>();
        private readonly List<EmergencyBroadcastModel> _broadcasts = new List<EmergencyBroadcastModel>();
        private readonly HashSet<int> _selectedRoomIds = new HashSet<int>();
        private readonly Dictionary<int, CheckBox> _roomChecks = new Dictionary<int, CheckBox>();
        private RecipientMode _mode = RecipientMode.Selected;
        private bool _loading;
        private bool _submitting;
        private bool _loadedRecipients;
        private bool _updatingChecks;
        private int? _viewBroadcastId;
        private EmergencyBroadcastModel _viewBroadcast;
        private Panel _scrollHost;
        private TableLayoutPanel _layout;
        private Label _activeCount;
        private Label _onlineCount;
        private Label _offlineCount;
        private Label _status;
        private RadioButton _singleMode;
        private RadioButton _selectedMode;
        private RadioButton _allMode;
        private ComboBox _singleRoom;
        private FlowLayoutPanel _roomList;
        private TextBox _message;
        private Label _selectionNote;
        private Button _send;
        private Label _monitorHeadline;
        private Label _monitorMeta;
        private Label _monitorMessage;
        private Label _monitorProgressText;
        private ProgressBar _progress;
        private FlowLayoutPanel _targetList;
        private KryptonDataGridView _history;
        private PaginationBar _pager;

        public ucEmergencyControl(EmergencyService service, RoomService roomService,
            DeviceMonitoringService deviceService, string accessToken)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _accessToken = accessToken;
            BackColor = AppUiPalette.Page;
            BuildLayout();
            _refreshTimer.Tick += async (sender, args) =>
            {
                if (Parent != null && Visible) await RefreshDataAsync();
            };
            _refreshTimer.Start();
            Disposed += (sender, args) => _refreshTimer.Dispose();
        }

        public Task ActivateAsync() { return RefreshDataAsync(); }

        public async Task RefreshDataAsync()
        {
            if (_loading || _submitting || IsDisposed || Disposing) return;
            _loading = true;
            _status.Text = "Refreshing rooms, devices and broadcasts…";
            try
            {
                var roomsTask = _roomService.GetRoomsAsync(_accessToken);
                var devicesTask = _deviceService.GetDeviceStatusesAsync(_accessToken);
                var broadcastsTask = _service.GetBroadcastsAsync(_accessToken);
                await Task.WhenAll(roomsTask, devicesTask, broadcastsTask);
                if (IsDisposed || Disposing) return;
                _rooms.Clear();
                _rooms.AddRange(roomsTask.Result ?? new List<RoomModel>());
                _devices.Clear();
                _devices.AddRange(devicesTask.Result ?? new List<DeviceMonitoringStatusModel>());
                _broadcasts.Clear();
                _broadcasts.AddRange(broadcastsTask.Result ?? new List<EmergencyBroadcastModel>());
                _loadedRecipients = true;
                RebuildRecipients();
                RenderSummary();
                RenderHistory();
                if (_viewBroadcastId.HasValue)
                {
                    _viewBroadcast = await _service.GetBroadcastAsync(_viewBroadcastId.Value, _accessToken);
                    if (IsDisposed || Disposing) return;
                }
                else _viewBroadcast = _broadcasts.FirstOrDefault();
                RenderMonitoring();
                _status.Text = "Updated " + DateTime.Now.ToString("h:mm:ss tt") + "  •  Refreshes every 30 seconds";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                _status.Text = ErrorText(error);
                _loadedRecipients = false;
                _send.Enabled = false;
            }
            finally
            {
                _loading = false;
                if (!IsDisposed && !Disposing) UpdateSelection();
            }
        }

        private void BuildLayout()
        {
            _scrollHost = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = AppUiPalette.Page };
            Controls.Add(_scrollHost);
            _layout = new TableLayoutPanel
            {
                Location = Point.Empty, ColumnCount = 1, RowCount = 5,
                Padding = new Padding(18, 14, 18, 18), BackColor = AppUiPalette.Page
            };
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 14));
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 235));
            _scrollHost.Controls.Add(_layout);
            _scrollHost.Resize += (sender, args) => SizeLayout();
            SizeLayout();

            var heading = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            heading.RowStyles.Add(new RowStyle(SizeType.Absolute, 31));
            heading.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));
            heading.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
            heading.Controls.Add(Label("Emergency Control", 18, true, AppUiPalette.Text), 0, 0);
            heading.Controls.Add(Label("Send and monitor emergency notifications across registered rooms.", 9, false, AppUiPalette.Muted), 0, 1);
            _status = Label("Loading…", 8, false, AppUiPalette.Muted);
            heading.Controls.Add(_status, 0, 2);
            _layout.Controls.Add(heading, 0, 0);

            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
            for (int i = 0; i < 3; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
            _activeCount = AddCard(cards, 0, "Active emergencies", "Broadcasts with pending delivery");
            _onlineCount = AddCard(cards, 1, "Online devices", "Registered in active rooms");
            _offlineCount = AddCard(cards, 2, "Offline devices", "Registered in active rooms");
            _layout.Controls.Add(cards, 0, 1);

            var middle = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53));
            middle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47));
            middle.Controls.Add(BuildBroadcastPanel(), 0, 0);
            middle.Controls.Add(BuildMonitoringPanel(), 1, 0);
            _layout.Controls.Add(middle, 0, 2);
            _layout.Controls.Add(BuildHistoryPanel(), 0, 4);
        }

        private void SizeLayout()
        {
            if (_layout == null || _scrollHost == null) return;
            _layout.Size = new Size(Math.Max(870, _scrollHost.ClientSize.Width),
                Math.Max(840, _scrollHost.ClientSize.Height));
        }

        private static Label Label(string text, float size, bool bold, Color color)
        {
            return new Label { Text = text, Dock = DockStyle.Fill, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft, ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular) };
        }

        private static Panel Surface()
        {
            return new Panel { Dock = DockStyle.Fill, BackColor = AppUiPalette.Surface,
                BorderStyle = BorderStyle.FixedSingle };
        }

        private static Label AddCard(TableLayoutPanel cards, int column, string title, string note)
        {
            var panel = Surface();
            panel.Margin = new Padding(column == 0 ? 0 : 5, 0, column == 2 ? 0 : 5, 0);
            var inner = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14, 7, 12, 6), RowCount = 3 };
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            inner.Controls.Add(Label(title, 9, false, AppUiPalette.Muted), 0, 0);
            var value = Label("—", 17, true, AppUiPalette.Text);
            inner.Controls.Add(value, 0, 1);
            inner.Controls.Add(Label(note, 8, false, AppUiPalette.Muted), 0, 2);
            panel.Controls.Add(inner);
            cards.Controls.Add(panel, column, 0);
            return value;
        }

        private Control BuildBroadcastPanel()
        {
            var panel = Surface();
            panel.Margin = new Padding(0, 0, 6, 0);
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 12), RowCount = 8 };
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 19));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 18));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            body.Controls.Add(Label("New Emergency Broadcast", 11, true, AppUiPalette.Text), 0, 0);
            body.Controls.Add(Label("Select target recipients", 8, false, AppUiPalette.Muted), 0, 1);
            var modes = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            _singleMode = new RadioButton { Text = "Single Room", AutoSize = true, Margin = new Padding(0, 5, 16, 0) };
            _selectedMode = new RadioButton { Text = "Selected Rooms", Checked = true, AutoSize = true, Margin = new Padding(0, 5, 16, 0) };
            _allMode = new RadioButton { Text = "All Rooms", AutoSize = true, Margin = new Padding(0, 5, 0, 0) };
            modes.Controls.AddRange(new Control[] { _singleMode, _selectedMode, _allMode });
            body.Controls.Add(modes, 0, 2);
            _singleMode.CheckedChanged += (sender, args) => { if (_singleMode.Checked) ChangeMode(RecipientMode.Single); };
            _selectedMode.CheckedChanged += (sender, args) => { if (_selectedMode.Checked) ChangeMode(RecipientMode.Selected); };
            _allMode.CheckedChanged += (sender, args) => { if (_allMode.Checked) ChangeMode(RecipientMode.All); };
            _singleRoom = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F), Margin = new Padding(0, 2, 0, 6) };
            _singleRoom.SelectedIndexChanged += (sender, args) => UpdateSelection();
            body.Controls.Add(_singleRoom, 0, 3);
            _roomList = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true,
                BackColor = AppUiPalette.Page, Padding = new Padding(5) };
            body.Controls.Add(_roomList, 0, 4);
            body.Controls.Add(Label("Emergency message", 8, false, AppUiPalette.Muted), 0, 5);
            _message = new TextBox { Dock = DockStyle.Fill, Multiline = true, MaxLength = 500,
                Text = "Please remain calm. Follow administrator instructions.",
                Font = new Font("Segoe UI", 9F), BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 0, 5) };
            _message.TextChanged += (sender, args) => UpdateSelection();
            body.Controls.Add(_message, 0, 6);
            var sendRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            sendRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            sendRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
            _selectionNote = Label("Select a room to continue.", 8, false, AppUiPalette.Muted);
            sendRow.Controls.Add(_selectionNote, 0, 0);
            _send = new Button { Text = "Send Emergency Broadcast", Dock = DockStyle.Fill,
                BackColor = AppUiPalette.Red, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), Enabled = false };
            _send.FlatAppearance.BorderSize = 0;
            _send.Click += async (sender, args) => await SendAsync();
            sendRow.Controls.Add(_send, 1, 0);
            body.Controls.Add(sendRow, 0, 7);
            panel.Controls.Add(body);
            return panel;
        }

        private Control BuildMonitoringPanel()
        {
            var panel = Surface();
            panel.Margin = new Padding(6, 0, 0, 0);
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 14, 12), RowCount = 6 };
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 33));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 16));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.Controls.Add(Label("Broadcast Monitoring", 11, true, AppUiPalette.Text), 0, 0);
            _monitorHeadline = Label("No emergency broadcasts", 10, true, AppUiPalette.Text);
            body.Controls.Add(_monitorHeadline, 0, 1);
            var meta = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
            meta.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            meta.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            _monitorMeta = Label("Create a broadcast to monitor delivery.", 8, false, AppUiPalette.Muted);
            _monitorMessage = Label("", 8, false, AppUiPalette.Muted);
            meta.Controls.Add(_monitorMeta, 0, 0);
            meta.Controls.Add(_monitorMessage, 0, 1);
            body.Controls.Add(meta, 0, 2);
            _monitorProgressText = Label("Confirmed receipt: 0 / 0", 9, true, AppUiPalette.Text);
            body.Controls.Add(_monitorProgressText, 0, 3);
            _progress = new ProgressBar { Dock = DockStyle.Fill, Maximum = 100, Style = ProgressBarStyle.Continuous,
                Margin = new Padding(0, 0, 0, 5) };
            body.Controls.Add(_progress, 0, 4);
            _targetList = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true,
                FlowDirection = FlowDirection.TopDown, WrapContents = false };
            _targetList.Resize += (sender, args) =>
            {
                foreach (Control row in _targetList.Controls) row.Width = Math.Max(100, _targetList.ClientSize.Width - 24);
            };
            body.Controls.Add(_targetList, 0, 5);
            panel.Controls.Add(body);
            return panel;
        }

        private Control BuildHistoryPanel()
        {
            var panel = Surface();
            panel.Margin = Padding.Empty;
            var body = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12, 8, 12, 8), RowCount = 3 };
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            body.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            body.Controls.Add(Label("Recent Emergency Broadcast History", 10, true, AppUiPalette.Text), 0, 0);
            _history = new KryptonDataGridView { Dock = DockStyle.Fill, AutoGenerateColumns = false,
                AllowUserToAddRows = false, ReadOnly = true, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            AppDataGridViewStyle.Apply(_history);
            _history.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Broadcast ID", FillWeight = 16 });
            _history.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Target rooms", FillWeight = 23 });
            _history.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date and time", FillWeight = 19 });
            _history.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Confirmed", FillWeight = 13 });
            _history.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Delivery status", FillWeight = 19 });
            _history.Columns.Add(new DataGridViewButtonColumn { HeaderText = "", Text = "View details",
                UseColumnTextForButtonValue = true, FillWeight = 13 });
            _history.CellContentClick += async (sender, args) =>
            {
                if (args.RowIndex < 0 || args.ColumnIndex != 5) return;
                var item = _history.Rows[args.RowIndex].Tag as EmergencyBroadcastModel;
                if (item != null) await ViewBroadcastAsync(item.broadcast_id);
            };
            body.Controls.Add(_history, 0, 1);
            _pager = new PaginationBar(10, 25, 50) { Dock = DockStyle.Fill };
            _pager.PageChanged += (sender, args) => RenderHistory();
            body.Controls.Add(_pager, 0, 2);
            panel.Controls.Add(body);
            return panel;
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
                pair.Value.Checked = mode == RecipientMode.All || _selectedRoomIds.Contains(pair.Key);
                pair.Value.Enabled = mode == RecipientMode.Selected;
                pair.Value.BackColor = pair.Value.Checked ? AppUiPalette.AccentSoft : Color.White;
                pair.Value.Text = (pair.Value.Checked ? "✓  " : "○  ") + RoomName(pair.Key) +
                    "\n    " + RoomDeviceStatus(pair.Key);
            }
            _updatingChecks = false;
            UpdateSelection();
        }

        private List<RoomModel> EligibleRooms()
        {
            var registeredRoomIds = new HashSet<int>(_devices.Where(d =>
                d.room != null && d.registration_status == "REGISTERED")
                .Select(d => d.room.room_id));
            return _rooms.Where(r => r.is_active && registeredRoomIds.Contains(r.room_id))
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

        private void RebuildRecipients()
        {
            int? previousSingle = (_singleRoom.SelectedItem as RoomChoice)?.Id;
            var eligible = EligibleRooms();
            _selectedRoomIds.IntersectWith(eligible.Select(r => r.room_id));
            _singleRoom.BeginUpdate();
            _singleRoom.Items.Clear();
            foreach (var room in eligible)
                _singleRoom.Items.Add(new RoomChoice { Id = room.room_id,
                    Text = RoomName(room.room_id) + "  •  " + RoomDeviceStatus(room.room_id) });
            int selectedIndex = -1;
            for (int i = 0; i < _singleRoom.Items.Count; i++)
                if (((RoomChoice)_singleRoom.Items[i]).Id == previousSingle) selectedIndex = i;
            _singleRoom.SelectedIndex = selectedIndex >= 0 ? selectedIndex : (_singleRoom.Items.Count > 0 ? 0 : -1);
            _singleRoom.EndUpdate();
            _roomList.SuspendLayout();
            _roomList.Controls.Clear();
            _roomChecks.Clear();
            foreach (var room in eligible)
            {
                int roomId = room.room_id;
                var check = new CheckBox { Appearance = Appearance.Button, AutoSize = false,
                    Size = new Size(175, 44), Margin = new Padding(3), TextAlign = ContentAlignment.MiddleLeft,
                    Checked = _selectedRoomIds.Contains(roomId),
                    Text = RoomName(roomId) + "\n" + RoomDeviceStatus(roomId),
                    Font = new Font("Segoe UI", 8F), FlatStyle = FlatStyle.Flat,
                    BackColor = _selectedRoomIds.Contains(roomId) ? AppUiPalette.AccentSoft : Color.White };
                check.FlatAppearance.BorderColor = AppUiPalette.Border;
                check.CheckedChanged += (sender, args) =>
                {
                    if (_updatingChecks) return;
                    if (check.Checked) _selectedRoomIds.Add(roomId);
                    else _selectedRoomIds.Remove(roomId);
                    check.BackColor = check.Checked ? AppUiPalette.AccentSoft : Color.White;
                    check.Text = (check.Checked ? "✓  " : "○  ") + RoomName(roomId) +
                        "\n    " + RoomDeviceStatus(roomId);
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
            _send.Enabled = _loadedRecipients && !_submitting && rooms.Count > 0 &&
                !string.IsNullOrWhiteSpace(_message.Text);
            _selectionNote.Text = rooms.Count == 0 ? "Select a registered room." :
                offline > 0 ? offline + " offline/unknown; delivery unconfirmed" :
                rooms.Count + " online " + (rooms.Count == 1 ? "room" : "rooms") + " selected";
            _selectionNote.ForeColor = offline > 0 ? AppUiPalette.Amber : AppUiPalette.Muted;
        }

        private async Task SendAsync()
        {
            if (_submitting || !_send.Enabled) return;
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
            try
            {
                var created = await _service.CreateBroadcastAsync(new CreateEmergencyBroadcastRequest
                {
                    message_text = message,
                    target_room_ids = rooms.Select(r => r.room_id).ToList(),
                    confirmed = true
                }, _accessToken);
                if (IsDisposed || Disposing) return;
                if (created == null || created.broadcast_id <= 0)
                    throw new InvalidOperationException("The server did not return a broadcast ID.");
                _viewBroadcastId = created.broadcast_id;
                _viewBroadcast = created;
                RenderMonitoring();
                completion = "Broadcast #" + created.broadcast_id +
                    " created. Waiting for Gateway dispatch and Room Node receipt.";
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                completion = ErrorText(error) + " Check history before sending again.";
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
        }

        private async Task ViewBroadcastAsync(int id)
        {
            _viewBroadcastId = id;
            _monitorHeadline.Text = "Loading broadcast #" + id + "…";
            try
            {
                _viewBroadcast = await _service.GetBroadcastAsync(id, _accessToken);
                if (!IsDisposed && !Disposing) RenderMonitoring();
            }
            catch (Exception error)
            {
                if (!IsDisposed && !Disposing) _status.Text = ErrorText(error);
            }
        }

        private void RenderSummary()
        {
            _activeCount.Text = _broadcasts.Count(b => (b.targets ?? new List<EmergencyTargetModel>())
                .Any(t => t.delivery_status == "PENDING" || t.delivery_status == "DISPATCHED")).ToString();
            var eligibleDevices = _devices.Where(d => d.room != null && d.room.is_active &&
                d.registration_status == "REGISTERED").ToList();
            _onlineCount.Text = eligibleDevices.Count(d => d.current_status == "ONLINE").ToString();
            _offlineCount.Text = eligibleDevices.Count(d => d.current_status == "OFFLINE").ToString();
        }

        private void RenderHistory()
        {
            _pager.SetTotalItems(_broadcasts.Count);
            _history.Rows.Clear();
            foreach (var item in _broadcasts.Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize))
            {
                var targets = item.targets ?? new List<EmergencyTargetModel>();
                string roomText = targets.Count == 0 ? "No targets" : targets.Count <= 2 ?
                    string.Join(", ", targets.Select(t => RoomName(t.room_id))) :
                    targets.Count + " rooms";
                int row = _history.Rows.Add("#" + item.broadcast_id, roomText,
                    FormatTime(item.created_at),
                    targets.Count(t => t.delivery_status == "ACKNOWLEDGED") + " / " + targets.Count,
                    DeliveryStatus(targets), "View details");
                _history.Rows[row].Tag = item;
            }
            _history.ClearSelection();
        }

        private void RenderMonitoring()
        {
            var item = _viewBroadcast;
            _targetList.Controls.Clear();
            if (item == null)
            {
                _monitorHeadline.Text = "No emergency broadcasts";
                _monitorMeta.Text = "Create a broadcast to monitor delivery.";
                _monitorMessage.Text = "";
                _monitorProgressText.Text = "Confirmed receipt: 0 / 0";
                _progress.Value = 0;
                return;
            }
            var targets = item.targets ?? new List<EmergencyTargetModel>();
            int acknowledged = targets.Count(t => t.delivery_status == "ACKNOWLEDGED");
            _monitorHeadline.Text = "Broadcast #" + item.broadcast_id + "  •  " + DeliveryStatus(targets);
            _monitorMeta.Text = FormatTime(item.created_at) + "  •  Administrator " +
                (item.created_by.HasValue ? "#" + item.created_by.Value : "unavailable") +
                "  •  " + targets.Count + " targeted rooms";
            _monitorMessage.Text = "Message: " + (item.message_text ?? "");
            _monitorProgressText.Text = "Confirmed Room Node receipt: " + acknowledged + " / " + targets.Count;
            _progress.Value = targets.Count == 0 ? 0 : (int)Math.Round(100.0 * acknowledged / targets.Count);
            foreach (var target in targets)
            {
                string status = target.delivery_status ?? "UNKNOWN";
                string detail = status == "PENDING" ? "Created; awaiting Gateway dispatch" :
                    status == "DISPATCHED" ? "Dispatched; awaiting Room Node receipt" :
                    status == "ACKNOWLEDGED" ? "Room Node confirmed receipt" :
                    status == "FAILED" ? "Delivery failed" : status;
                if (status == "FAILED" && !string.IsNullOrWhiteSpace(target.failure_reason))
                    detail += ": " + target.failure_reason;
                var row = new Label { AutoSize = false, Height = 36,
                    Width = Math.Max(100, _targetList.ClientSize.Width - 24),
                    Margin = new Padding(0, 0, 0, 3),
                    Text = RoomName(target.room_id) + "  •  " + detail,
                    TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = status == "FAILED" ? AppUiPalette.AmberSoft : AppUiPalette.Page,
                    ForeColor = status == "FAILED" ? AppUiPalette.Amber : AppUiPalette.Text,
                    Font = new Font("Segoe UI", 8F) };
                _targetList.Controls.Add(row);
            }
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
    }

    internal sealed class EmergencyConfirmationForm : Form
    {
        internal EmergencyConfirmationForm(List<string> roomNames, int offlineCount, string message)
        {
            Text = "Confirm emergency broadcast";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(480, 360);
            BackColor = AppUiPalette.Surface;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), RowCount = 6 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Confirm Emergency Broadcast",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = AppUiPalette.Text }, 0, 0);
            layout.Controls.Add(new Label { Dock = DockStyle.Fill,
                Text = roomNames.Count + " target " + (roomNames.Count == 1 ? "room" : "rooms") + ":",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = AppUiPalette.Text }, 0, 1);
            layout.Controls.Add(new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, Text = string.Join(", ", roomNames),
                Font = new Font("Segoe UI", 9F) }, 0, 2);
            layout.Controls.Add(new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
                ScrollBars = ScrollBars.Vertical, Text = message,
                Font = new Font("Segoe UI", 9F), Margin = new Padding(0, 8, 0, 0) }, 0, 3);
            layout.Controls.Add(new Label { Dock = DockStyle.Fill,
                Text = offlineCount == 0 ? "All selected devices currently report online." :
                    offlineCount + " selected " + (offlineCount == 1 ? "room has" : "rooms have") +
                    " offline/unknown devices. Delivery may remain pending; this broadcast still targets them.",
                ForeColor = offlineCount == 0 ? AppUiPalette.Muted : AppUiPalette.Amber,
                Font = new Font("Segoe UI", 9F), AutoEllipsis = true }, 0, 4);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var confirm = new Button { Text = "Confirm & Send", Width = 140, Height = 31,
                DialogResult = DialogResult.OK, BackColor = AppUiPalette.Red,
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            confirm.FlatAppearance.BorderSize = 0;
            var cancel = new Button { Text = "Cancel", Width = 90, Height = 31,
                DialogResult = DialogResult.Cancel };
            buttons.Controls.Add(confirm);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 5);
            Controls.Add(layout);
            AcceptButton = confirm;
            CancelButton = cancel;
        }
    }
}
