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
    public sealed partial class ucEmergencyControl : UserControl
    {
        private enum RecipientMode { Single, Selected, All }

        private readonly EmergencyService _service;
        private readonly RoomService _roomService;
        private readonly DeviceMonitoringService _deviceService;
        private readonly string _accessToken;
        private readonly Timer _refreshTimer;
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
        public ucEmergencyControl()
        {
            InitializeComponent();
            _scrollHost.Resize += (sender, args) => SizeLayout();
            _targetList.Resize += (sender, args) =>
            {
                foreach (Control row in _targetList.Controls)
                    row.Width = Math.Max(100, _targetList.ClientSize.Width - 24);
            };
            SizeLayout();
        }

        private void SizeLayout()
        {
            if (_layout == null || _scrollHost == null) return;
            _layout.Size = new Size(Math.Max(870, _scrollHost.ClientSize.Width),
                Math.Max(840, _scrollHost.ClientSize.Height));
        }

        public ucEmergencyControl(EmergencyService service, RoomService roomService,
            DeviceMonitoringService deviceService, string accessToken) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _roomService = roomService ?? throw new ArgumentNullException(nameof(roomService));
            _deviceService = deviceService ?? throw new ArgumentNullException(nameof(deviceService));
            _accessToken = accessToken;
            WireRuntimeEvents();
            _refreshTimer = new Timer { Interval = 30000 };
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
            if (_service == null) return;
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
            _pager.PageChanged += (sender, args) => RenderHistory();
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

        private void visual5_Click(object sender, EventArgs e)
        {

        }
    }

}
