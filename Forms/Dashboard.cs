using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;

namespace OccupancyMonitor.Forms
{
    public partial class Dashboard : UserControl
    {
        private readonly DashboardService _service;
        private readonly string _accessToken;
        private readonly Timer _refreshTimer;
        private bool _isRefreshing;

        public Dashboard(DashboardService service, string accessToken)
        {
            InitializeComponent();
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
            await RefreshDataAsync();
        }

        public async Task RefreshDataAsync()
        {
            if (_isRefreshing || IsDisposed || Disposing) return;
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
                    {
                        throw new InvalidOperationException("The dashboard summary response is incomplete.");
                    }

                    lblTotalRooms.Text = summary.RoomCounts.TotalCount.Value.ToString();
                    lblAvailableRooms.Text = summary.RoomCounts.AvailableCount.Value.ToString();
                    lblOccupiedRooms.Text = summary.RoomCounts.OccupiedCount.Value.ToString();
                    lblAssistanceRooms.Text = summary.AssistanceCounts.ActiveCount.Value.ToString();
                    RenderRooms(summary.Rooms);
                    label5.Text = "Here is the current overview to all monitored rooms and system activities";
                }
                catch (Exception error)
                {
                    if (IsDisposed || Disposing) return;
                    Trace.TraceError("Dashboard summary request failed: {0}", error);
                    ShowSummaryUnavailable();
                    ShowRoomMessage("Rooms unavailable");
                    label5.Text = "Dashboard summary unavailable. Open this page again to retry.";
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
            lblTotalRooms.Text = "--";
            lblAvailableRooms.Text = "--";
            lblOccupiedRooms.Text = "--";
            lblAssistanceRooms.Text = "--";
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

                var item = new UcActivityItem();
                item.SetData(
                    GetActivityTitle(notification.Type),
                    notification.Message ?? string.Empty,
                    time,
                    GetActivityIcon(notification.Type));
                flpRecentActivity.Controls.Add(item);
            }
        }

        private void ShowActivityMessage(string message)
        {
            ClearActivityItems();
            flpRecentActivity.Controls.Add(new Label
            {
                AutoSize = true,
                MaximumSize = new Size(flpRecentActivity.ClientSize.Width - 20, 0),
                Text = message
            });
        }

        private void ClearActivityItems()
        {
            while (flpRecentActivity.Controls.Count > 0)
                flpRecentActivity.Controls[0].Dispose();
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
                case "ASSISTANCE_REQUESTED": return Properties.Resources.AssistanceIcon;
                case "EMERGENCY_BROADCAST":
                case "GATEWAY_COMMAND_FAILED": return Properties.Resources.EmergencyIcon;
                case "DEVICE_OFFLINE": return Properties.Resources.OfflineIcon;
                case "DEVICE_ONLINE": return Properties.Resources.AvailableIcon;
                case "OCCUPANCY_CHANGED": return Properties.Resources.OccupiedIcon;
                default: return Properties.Resources.home;
            }
        }

        private void RenderRooms(IEnumerable<RoomModel> rooms)
        {
            KryptonPanel[] panels = { pnlRoom1, pnlRoom2, pnlRoom3, pnlRoom4, pnlRoom5 };
            Label[] names = { lblRoom1, lblRoom2, lblRoom3, lblRoom4, lblRoom5 };
            Label[] statuses = { lblRoom1Status, lblRoom2Status, lblRoom3Status, lblRoom4Status, lblRoom5Status };
            RoomModel[] visibleRooms = rooms
                .Where(room => room != null && room.is_active)
                .OrderBy(room => room.room_number)
                .Take(panels.Length)
                .ToArray();

            for (int index = 0; index < panels.Length; index++)
            {
                panels[index].Visible = index < visibleRooms.Length;
                if (index >= visibleRooms.Length) continue;

                RoomModel room = visibleRooms[index];
                names[index].Text = !string.IsNullOrWhiteSpace(room.room_number)
                    ? "Room " + room.room_number
                    : room.room_name ?? "Room";
                statuses[index].Text = string.IsNullOrWhiteSpace(room.occupancy_status)
                    ? "Unknown"
                    : CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                        room.occupancy_status.Replace('_', ' ').ToLowerInvariant());
            }

            if (visibleRooms.Length == 0) ShowRoomMessage("No active rooms");
        }

        private void ShowRoomMessage(string message)
        {
            KryptonPanel[] panels = { pnlRoom1, pnlRoom2, pnlRoom3, pnlRoom4, pnlRoom5 };
            foreach (KryptonPanel panel in panels) panel.Visible = false;
            pnlRoom1.Visible = true;
            lblRoom1.Text = message;
            lblRoom1Status.Text = string.Empty;
        }
    }
}
