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
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public partial class Dashboard : UserControl
    {
        private DashboardService _service;
        private string _accessToken;
        private Timer _refreshTimer;
        private bool _isRefreshing;

        public Dashboard()
        {
            InitializeComponent();
        }

        public Dashboard(DashboardService service, string accessToken) : this()
        {
            ConfigureRuntime(service, accessToken);
        }

        private bool IsInDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            DesignMode || (Site != null && Site.DesignMode);

        public void ConfigureRuntime(DashboardService service, string accessToken)
        {
            if (IsInDesignMode) return;
            if (_refreshTimer != null)
                throw new InvalidOperationException("Dashboard runtime services are already configured.");
            _accessToken = accessToken;
            _service = service ?? throw new ArgumentNullException(nameof(service));
            ShowSummaryUnavailable();
            ShowRoomMessage("Rooms loading...");
            ShowActivityMessage("Recent activity loading...");
            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += async (sender, args) => await RefreshDataAsync();
            VisibleChanged += (sender, args) =>
            {
                if (Visible) _refreshTimer.Start();
                else _refreshTimer.Stop();
            };
            Disposed += (sender, args) => _refreshTimer.Dispose();
        }

        private async void Dashboard_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode || _service == null) return;
            await RefreshDataAsync();
        }

        public async Task RefreshDataAsync()
        {
            if (IsInDesignMode || _service == null || _isRefreshing || IsDisposed || Disposing) return;
            _isRefreshing = true;
            try
            {
                try
                {
                    DashboardSummaryDto summary = await _service.GetSummaryAsync(_accessToken);
                    if (IsDisposed || Disposing) return;
                    if (summary == null || summary.RoomCounts == null ||
                        summary.AssistanceCounts == null || summary.Rooms == null ||
                        !summary.RoomCounts.TotalCount.HasValue ||
                        !summary.RoomCounts.AvailableCount.HasValue ||
                        !summary.RoomCounts.OccupiedCount.HasValue ||
                        !summary.AssistanceCounts.ActiveCount.HasValue)
                        throw new InvalidOperationException("The dashboard summary response is incomplete.");

                    cardTotal.MetricValue = summary.RoomCounts.TotalCount.Value.ToString();
                    cardAvailable.MetricValue = summary.RoomCounts.AvailableCount.Value.ToString();
                    cardOccupied.MetricValue = summary.RoomCounts.OccupiedCount.Value.ToString();
                    cardAssistance.MetricValue = summary.AssistanceCounts.ActiveCount.Value.ToString();
                    RenderRooms(summary.Rooms);
                    lblPageDescription.Text = "Current room occupancy and system activity";
                }
                catch (Exception error)
                {
                    if (IsDisposed || Disposing) return;
                    Trace.TraceError("Dashboard summary request failed: {0}", error);
                    ShowSummaryUnavailable();
                    ShowRoomMessage("Rooms unavailable");
                    lblPageDescription.Text = "Dashboard summary unavailable. Open this page again to retry.";
                }

                try
                {
                    NotificationPageDto page = await _service.GetRecentNotificationsAsync(_accessToken);
                    if (IsDisposed || Disposing) return;
                    if (page == null || page.Items == null)
                        throw new InvalidOperationException("The notifications response is incomplete.");
                    RenderNotifications(page.Items);
                }
                catch (Exception error)
                {
                    if (IsDisposed || Disposing) return;
                    Trace.TraceError("Dashboard notifications request failed: {0}", error);
                    ShowActivityMessage("Recent activity unavailable");
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void ShowSummaryUnavailable()
        {
            cardTotal.MetricValue = "--";
            cardAvailable.MetricValue = "--";
            cardOccupied.MetricValue = "--";
            cardAssistance.MetricValue = "--";
        }

        private void RenderRooms(IEnumerable<RoomModel> rooms)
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
                if (index < visibleRooms.Length) cards[index].SetRoom(visibleRooms[index]);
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
    }
}
