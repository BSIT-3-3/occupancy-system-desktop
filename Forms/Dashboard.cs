using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public partial class Dashboard : UserControl
    {
        private DashboardService _service;
        private IRealtimeService _realtimeService;
        private Timer _refreshTimer;
        private bool _isRefreshing;
        private bool _refreshPending;
        private bool _hasSummaryData;
        private bool _hasActivityData;
        private bool _disposed;
        private Task _eventRefreshTask;

        public Dashboard()
        {
            InitializeComponent();
        }

        public Dashboard(DashboardService service) : this()
        {
            ConfigureRuntime(service);
        }

        private bool IsInDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            DesignMode || (Site != null && Site.DesignMode);

        public void ConfigureRuntime(DashboardService service)
        {
            ConfigureRuntime(service, null);
        }

        public void ConfigureRuntime(DashboardService service,
            IRealtimeService realtimeService)
        {
            if (IsInDesignMode) return;
            if (_refreshTimer != null)
                throw new InvalidOperationException("Dashboard runtime services are already configured.");
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _realtimeService = realtimeService;
            ShowSummaryUnavailable();
            ShowRoomMessage("Rooms loading...");
            ShowActivityMessage("Recent activity loading...");
            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += async (sender, args) =>
            {
                if (Visible) await RefreshDataAsync();
            };
            VisibleChanged += (sender, args) =>
            {
                UpdateFallbackTimer();
            };
            if (_realtimeService != null)
            {
                _realtimeService.OccupancyChanged += RealtimeService_OccupancyChanged;
                _realtimeService.AssistanceCreated += RealtimeService_AssistanceChanged;
                _realtimeService.AssistanceUpdated += RealtimeService_AssistanceChanged;
                _realtimeService.NotificationCreated += RealtimeService_NotificationCreated;
                _realtimeService.DeviceStatusChanged += RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
                _realtimeService.StateChanged += RealtimeService_StateChanged;
            }
            Disposed += (sender, args) =>
            {
                _disposed = true;
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
                if (_realtimeService != null)
                {
                    _realtimeService.OccupancyChanged -= RealtimeService_OccupancyChanged;
                    _realtimeService.AssistanceCreated -= RealtimeService_AssistanceChanged;
                    _realtimeService.AssistanceUpdated -= RealtimeService_AssistanceChanged;
                    _realtimeService.NotificationCreated -= RealtimeService_NotificationCreated;
                    _realtimeService.DeviceStatusChanged -= RealtimeService_DeviceStatusChanged;
                    _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                    _realtimeService.StateChanged -= RealtimeService_StateChanged;
                }
            };
            UpdateFallbackTimer();
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode || _service == null) return;
            await RefreshDataAsync();
        }

        public async Task RefreshDataAsync()
        {
            if (IsInDesignMode || _service == null || _disposed || IsDisposed || Disposing) return;
            if (_isRefreshing)
            {
                _refreshPending = true;
                return;
            }
            _isRefreshing = true;
            Trace.TraceInformation("Dashboard REST refresh started.");
            try
            {
                do
                {
                    _refreshPending = false;
                    await RefreshDataOnceAsync();
                } while (_refreshPending && !_disposed && !IsDisposed && !Disposing);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private async Task RefreshDataOnceAsync()
        {
            try
            {
                try
                {
                    DashboardSummaryDto summary = await _service.GetSummaryAsync(null);
                    if (IsDisposed || Disposing) return;
                    if (summary == null || summary.RoomCounts == null ||
                        summary.AssistanceCounts == null || summary.Rooms == null ||
                        !summary.RoomCounts.TotalCount.HasValue ||
                        !summary.RoomCounts.AvailableCount.HasValue ||
                        !summary.RoomCounts.OccupiedCount.HasValue ||
                        !summary.AssistanceCounts.ActiveCount.HasValue ||
                        !summary.GeneratedAt.HasValue ||
                        !summary.HeartbeatTimeoutSeconds.HasValue ||
                        summary.HeartbeatTimeoutSeconds.Value <= 0)
                        throw new InvalidOperationException("The dashboard summary response is incomplete.");

                    cardTotal.MetricValue = summary.RoomCounts.TotalCount.Value.ToString();
                    cardAvailable.MetricValue = summary.RoomCounts.AvailableCount.Value.ToString();
                    cardOccupied.MetricValue = summary.RoomCounts.OccupiedCount.Value.ToString();
                    cardAssistance.MetricValue = summary.AssistanceCounts.ActiveCount.Value.ToString();
                    RenderRooms(summary.Rooms, summary.GeneratedAt.Value,
                        TimeSpan.FromSeconds(summary.HeartbeatTimeoutSeconds.Value));
                    lblPageDescription.Text = "Current room occupancy and system activity";
                    _hasSummaryData = true;
                    Trace.TraceInformation("Dashboard summary REST refresh completed.");
                }
                catch (Exception error)
                {
                    if (IsDisposed || Disposing) return;
                    Trace.TraceWarning("Dashboard summary refresh failed with {0}.", error.GetType().Name);
                    if (!_hasSummaryData)
                    {
                        ShowSummaryUnavailable();
                        ShowRoomMessage("Rooms unavailable");
                        lblPageDescription.Text = "Dashboard summary unavailable. Open this page again to retry.";
                    }
                    else
                    {
                        foreach (DashboardRoomCard card in new[] {
                            roomCard1, roomCard2, roomCard3, roomCard4, roomCard5 })
                            if (card.Visible) card.SetConnectivityUnavailable();
                        lblPageDescription.Text = "Room Node connection status is temporarily unavailable";
                    }
                }

                try
                {
                    NotificationPageDto page = await _service.GetRecentNotificationsAsync(null);
                    if (IsDisposed || Disposing) return;
                    if (page == null || page.Items == null)
                        throw new InvalidOperationException("The notifications response is incomplete.");
                    RenderNotifications(page.Items);
                    _hasActivityData = true;
                    Trace.TraceInformation("Dashboard activity REST refresh completed.");
                }
                catch (Exception error)
                {
                    if (IsDisposed || Disposing) return;
                    Trace.TraceWarning("Dashboard activity refresh failed with {0}.", error.GetType().Name);
                    if (!_hasActivityData) ShowActivityMessage("Recent activity unavailable");
                }
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Dashboard refresh failed with {0}.", error.GetType().Name);
            }
        }

        private void RealtimeService_OccupancyChanged(object sender,
            RealtimeEventReceivedEventArgs<OccupancyChangedData> args)
        {
            Trace.TraceInformation("Dashboard received occupancy.changed.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_AssistanceChanged(object sender,
            RealtimeEventReceivedEventArgs<AssistanceEventData> args)
        {
            Trace.TraceInformation("Dashboard received an assistance realtime event.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_NotificationCreated(object sender,
            RealtimeEventReceivedEventArgs<NotificationCreatedData> args)
        {
            Trace.TraceInformation("Dashboard received notification.created.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_DeviceStatusChanged(object sender,
            RealtimeEventReceivedEventArgs<DeviceStatusChangedData> args)
        {
            QueueRealtimeRefresh();
        }

        private void RealtimeService_ConnectionRestored(object sender,
            RealtimeConnectionRestoredEventArgs args)
        {
            Trace.TraceInformation("Dashboard received Socket.IO connection restoration.");
            QueueRealtimeRefresh();
        }

        private void RealtimeService_StateChanged(object sender,
            RealtimeConnectionStateChangedEventArgs args)
        {
            UpdateFallbackTimer();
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
            if (!Visible) return;
            _refreshPending = true;
            if (_isRefreshing || _eventRefreshTask != null && !_eventRefreshTask.IsCompleted) return;
            _eventRefreshTask = DebounceRealtimeRefreshAsync();
        }

        private async Task DebounceRealtimeRefreshAsync()
        {
            while (!_disposed && !IsDisposed && !Disposing && Visible)
            {
                await Task.Delay(125);
                if (!_refreshPending) return;
                _refreshPending = false;
                await RefreshDataAsync();
            }
        }

        private void UpdateFallbackTimer()
        {
            if (_refreshTimer == null || _disposed || IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(UpdateFallbackTimer)); }
                catch (InvalidOperationException) { }
                return;
            }
            if (Visible)
                _refreshTimer.Start();
            else
                _refreshTimer.Stop();
        }

        private void ShowSummaryUnavailable()
        {
            cardTotal.MetricValue = "--";
            cardAvailable.MetricValue = "--";
            cardOccupied.MetricValue = "--";
            cardAssistance.MetricValue = "--";
        }

        private void RenderRooms(IEnumerable<RoomModel> rooms,
            DateTimeOffset serverNow, TimeSpan heartbeatTimeout)
        {
            DashboardRoomCard[] cards = { roomCard1, roomCard2, roomCard3, roomCard4, roomCard5 };
            RoomModel[] visibleRooms = rooms
                .Where(room => room != null && room.is_active)
                .OrderBy(room => room.room_number)
                .Take(cards.Length)
                .ToArray();
            for (int index = 0; index < cards.Length; index++)
            {
                cards[index].Visible = index < visibleRooms.Length;
                if (index < visibleRooms.Length)
                    cards[index].SetRoom(visibleRooms[index], serverNow, heartbeatTimeout);
            }
            if (visibleRooms.Length == 0) ShowRoomMessage("No active rooms");
        }

        private void ShowRoomMessage(string message)
        {
            DashboardRoomCard[] cards = { roomCard1, roomCard2, roomCard3, roomCard4, roomCard5 };
            foreach (DashboardRoomCard card in cards) card.Visible = false;
            roomCard1.Visible = true;
            roomCard1.ShowMessage(message);
        }

        private void RenderNotifications(IEnumerable<NotificationDto> notifications)
        {
            NotificationDto[] recent = notifications
                .Where(item => item != null)
                .OrderByDescending(item => item.Id)
                .Take(5)
                .ToArray();
            if (recent.Length == 0)
            {
                ShowActivityMessage("No recent activity");
                return;
            }

            ClearActivityItems();
            foreach (NotificationDto notification in recent)
            {
                DateTime time = notification.CreatedAt ?? DateTime.MinValue;
                if (time.Kind == DateTimeKind.Unspecified && time != DateTime.MinValue)
                    time = DateTime.SpecifyKind(time, DateTimeKind.Utc);
                if (time != DateTime.MinValue) time = time.ToLocalTime();

                var item = new UcActivityItem
                {
                    Width = Math.Max(190, flpRecentActivity.ClientSize.Width -
                        flpRecentActivity.Padding.Horizontal - 12),
                    Margin = new Padding(0, 0, 0, 5)
                };
                item.SetData(GetActivityTitle(notification.Type), notification.Message ?? string.Empty,
                    time, GetActivityIcon(notification.Type), ActivityColor(notification.Type));
                flpRecentActivity.Controls.Add(item);
            }
        }

        private void ShowActivityMessage(string message)
        {
            ClearActivityItems();
            lblActivityMessage.Text = message;
            lblActivityMessage.Visible = true;
            flpRecentActivity.Controls.Add(lblActivityMessage);
        }

        private void ClearActivityItems()
        {
            foreach (Control item in flpRecentActivity.Controls.Cast<Control>().ToArray())
            {
                flpRecentActivity.Controls.Remove(item);
                if (item != lblActivityMessage && item != activityPreview) item.Dispose();
            }
            activityPreview.Visible = false;
            lblActivityMessage.Visible = false;
        }

        private void flpRecentActivity_SizeChanged(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;
            int width = Math.Max(190, flpRecentActivity.ClientSize.Width -
                flpRecentActivity.Padding.Horizontal - 12);
            foreach (UcActivityItem item in flpRecentActivity.Controls.OfType<UcActivityItem>())
                item.Width = width;
        }

        private static string GetActivityTitle(string type)
        {
            switch (type)
            {
                case "OCCUPANCY_CHANGED": return "Room occupancy";
                case "ASSISTANCE_REQUESTED": return "Assistance";
                case "EMERGENCY_BROADCAST": return "Emergency";
                case "GATEWAY_COMMAND_FAILED": return "Gateway failure";
                case "DEVICE_ONLINE": return "Device online";
                case "DEVICE_OFFLINE": return "Device offline";
                default: return "System activity";
            }
        }

        private static Image GetActivityIcon(string type)
        {
            switch (type)
            {
                case "ASSISTANCE_REQUESTED":
                case "EMERGENCY_BROADCAST": return DashboardIcons.Get(DashboardIconKind.Alert);
                case "GATEWAY_COMMAND_FAILED":
                case "DEVICE_OFFLINE": return DashboardIcons.Get(DashboardIconKind.Offline);
                case "DEVICE_ONLINE": return DashboardIcons.Get(DashboardIconKind.Available);
                case "OCCUPANCY_CHANGED": return DashboardIcons.Get(DashboardIconKind.Occupied);
                default: return Properties.Resources.icons8_home_24;
            }
        }

        private static Color ActivityColor(string type)
        {
            switch (type)
            {
                case "ASSISTANCE_REQUESTED":
                case "EMERGENCY_BROADCAST": return AppUiPalette.Red;
                case "GATEWAY_COMMAND_FAILED":
                case "DEVICE_OFFLINE": return AppUiPalette.Amber;
                case "DEVICE_ONLINE": return AppUiPalette.Green;
                default: return AppUiPalette.Accent;
            }
        }

        private void activityPreview_Load(object sender, EventArgs e)
        {

        }

        private void roomCard1_Load(object sender, EventArgs e)
        {

        }
    }
}
