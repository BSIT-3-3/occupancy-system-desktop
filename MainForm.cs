using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using Krypton.Toolkit;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor
{
    public partial class MainForm : Form
    {
        private Dashboard _dashboard;
        private ucRoom _room;
        private uccDeviceManagement _deviceManagement;
        private ucUserProfile _userManagement;
        private readonly DeviceMonitoringService _deviceMonitoringService;
        private readonly string _accessToken;
        private readonly IRealtimeService _realtimeService;
        private readonly Timer _deviceMonitoringTimer;
        private bool _isRefreshingDeviceMonitoring;
        private bool _deviceMonitoringRefreshQueued;
        private bool _hasLoadedDeviceMonitoringSummary;
        private ucDeviceMonitoring _roomMonitoring;
        private ucAssistanceRequest _assistanceRequests;
        private ucEmergencyControl _emergencyControl;
        private const int DeviceSubmenuExpandedHeight = 100;
        private readonly Timer _deviceSubmenuAnimationTimer;
        private bool _deviceSubmenuExpanded;
        private bool _isClosingForSessionEnd;
        private bool _sessionShutdownComplete;
        public IRealtimeService RealtimeService { get { return _realtimeService; } }
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(string accesstoken, ApiClient apiClient) : this(accesstoken, apiClient, null) { }

        public MainForm(string accesstoken, ApiClient apiClient, LoginUser currentUser)
            : this(accesstoken, apiClient, currentUser, apiClient == null ? null : new SocketIoRealtimeService(apiClient.BaseAddress)) { }

        public MainForm(string accesstoken, ApiClient apiClient, LoginUser currentUser, IRealtimeService realtimeService) : this()
        {
            _realtimeService = realtimeService;
            InitializeSharedHeader(apiClient, accesstoken);
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged += RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }
            kbtnAssistance.Click += kbtnAssistance_Click;
            _deviceSubmenuAnimationTimer = new Timer { Interval = 15 };
            _deviceSubmenuAnimationTimer.Tick += AnimateDeviceSubmenu;
            FormClosed += (sender, args) => _deviceSubmenuAnimationTimer.Dispose();
            FormClosing += MainForm_FormClosing;
            FormClosed += MainForm_FormClosed;
            FormClosed += (sender, args) => { if (_realtimeService != null) _realtimeService.Dispose(); };
            _accessToken = accesstoken;
            _deviceMonitoringService = new DeviceMonitoringService(apiClient);
            _deviceMonitoringTimer = new Timer { Interval = 30000 };
            _deviceMonitoringTimer.Tick += async (sender, args) => await RefreshDeviceMonitoringAsync();
            FormClosed += (sender, args) => _deviceMonitoringTimer.Stop();
            lblTotal.Text = "--";
            toolStripLabel2.Text = "--";
            lblInactive.Text = "--";
            lblConnection.Text = "Device status loading";
            var dashboardService = new DashboardService(apiClient);
            _dashboard = dashboard1;
            _dashboard.ConfigureRuntime(dashboardService, accesstoken, _realtimeService);
            var roomService = new RoomService(apiClient);
            _assistanceRequests = new ucAssistanceRequest(new AssistanceService(apiClient),
                roomService, _deviceMonitoringService, accesstoken,
                currentUser != null && string.Equals(currentUser.Role_Name, "ADMIN", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(currentUser.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase),
                _realtimeService);
            _room = new ucRoom(roomService, accesstoken, _realtimeService);
            _emergencyControl = new ucEmergencyControl(new EmergencyService(apiClient),
                roomService, _deviceMonitoringService, accesstoken, _realtimeService);
            kbtnEmergency.Click += kBtnActiveEmergency_Click;
            _deviceManagement = new uccDeviceManagement(new DeviceService(apiClient), roomService, accesstoken);
            UserService _userService = new UserService(apiClient);
            _userManagement = new ucUserProfile(_userService, accesstoken);
            ShowScreen(_dashboard);
            _roomMonitoring = new ucDeviceMonitoring(_deviceMonitoringService, accesstoken, _realtimeService);
            Visible = false;
        AutoSize = false;

        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            if (_deviceMonitoringService == null) return;
            if (_realtimeService != null)
            {
                try { await _realtimeService.ConnectAsync(_accessToken); }
                catch (Exception error) { Trace.TraceWarning("Realtime startup failed with {0}; REST operations remain available.", error.GetType().Name); }
            }
            kbtnDashboard.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kbtnDashboard.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kbtnDashboard.OverrideFocus.Border.Draw = InheritBool.False;

            await RefreshDeviceMonitoringAsync();
            await _notificationCenter.RefreshAsync();
            _deviceMonitoringTimer.Start();
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_sessionShutdownComplete || _realtimeService == null) return;
            e.Cancel = true;
            if (_isClosingForSessionEnd) return;

            _isClosingForSessionEnd = true;
            try
            {
                await _realtimeService.DisconnectAsync();
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Realtime shutdown failed with {0}.", error.GetType().Name);
            }
            finally
            {
                _realtimeService.Dispose();
                _sessionShutdownComplete = true;
                if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
            }
        }

        private async Task RefreshDeviceMonitoringAsync()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }
            if (_isRefreshingDeviceMonitoring)
            {
                _deviceMonitoringRefreshQueued = true;
                return;
            }

            _isRefreshingDeviceMonitoring = true;
            try
            {
                do
                {
                    _deviceMonitoringRefreshQueued = false;
                    try
                    {
                        Trace.TraceInformation("Device connectivity summary REST refresh started.");
                        DeviceMonitoringSummary summary = await _deviceMonitoringService.GetSummaryAsync(_accessToken);
                        if (IsDisposed || Disposing) return;
                        if (!IsValidSummary(summary))
                            throw new InvalidOperationException("The device monitoring response is incomplete or inconsistent.");

                        int registered = summary.registered_count.Value;
                        int active = summary.active_count.Value;
                        int online = summary.online_count.Value;
                        int offline = summary.offline_count.Value;
                        int unknown = summary.unknown_count.Value;

                        lblTotal.Text = registered.ToString();
                        toolStripLabel2.Text = active.ToString();
                        lblInactive.Text = (registered - active).ToString();
                        lblConnection.Text = string.Format(
                            "Online: {0} | Offline: {1} | Unknown: {2}", online, offline, unknown);
                        lblConnection.ToolTipText = "Device connection state from the monitoring API";
                        _hasLoadedDeviceMonitoringSummary = true;
                        Trace.TraceInformation("Device connectivity summary REST refresh completed.");
                    }
                    catch (ApiResponseDeserializationException error)
                    {
                        LogDeviceMonitoringFailure(error, error.StatusCode, error.ResponseBody);
                        if (!_hasLoadedDeviceMonitoringSummary) ShowDeviceMonitoringUnavailable();
                    }
                    catch (ApiException error)
                    {
                        LogDeviceMonitoringFailure(error, error.StatusCode, error.ResponseBody);
                        if (!_hasLoadedDeviceMonitoringSummary) ShowDeviceMonitoringUnavailable();
                    }
                    catch (TaskCanceledException error)
                    {
                        LogDeviceMonitoringFailure(error);
                        if (!_hasLoadedDeviceMonitoringSummary) ShowDeviceMonitoringUnavailable();
                    }
                    catch (Exception error)
                    {
                        LogDeviceMonitoringFailure(error);
                        if (!_hasLoadedDeviceMonitoringSummary) ShowDeviceMonitoringUnavailable();
                    }
                }
                while (_deviceMonitoringRefreshQueued && !IsDisposed && !Disposing);
            }
            finally
            {
                _isRefreshingDeviceMonitoring = false;
            }
        }

        private void RealtimeService_DeviceStatusChanged(object sender,
            RealtimeEventReceivedEventArgs<DeviceStatusChangedData> args)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<object, RealtimeEventReceivedEventArgs<DeviceStatusChangedData>>(RealtimeService_DeviceStatusChanged), sender, args); }
                catch (InvalidOperationException) { }
                return;
            }
            Trace.TraceInformation("MainForm received device.status_changed; refreshing connectivity summary.");
            _ = RefreshDeviceMonitoringAsync();
        }

        private void RealtimeService_ConnectionRestored(object sender, RealtimeConnectionRestoredEventArgs args)
        {
            if (IsDisposed || Disposing) return;
            Trace.TraceInformation("MainForm received Socket.IO restoration; refreshing device connectivity summary.");
            _ = RefreshDeviceMonitoringAsync();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (_notificationCenter != null)
                _notificationCenter.UnreadCountChanged -= NotificationCenter_UnreadCountChanged;
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged -= RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
            }
            _deviceMonitoringTimer.Dispose();
        }

        private void ShowDeviceMonitoringUnavailable()
        {
            if (IsDisposed || Disposing)
            {
                return;
            }

            lblTotal.Text = "--";
            toolStripLabel2.Text = "--";
            lblInactive.Text = "--";
            lblConnection.Text = "Device status unavailable";
            lblConnection.ToolTipText = "Could not load device status from the monitoring API";
        }

        private static void LogDeviceMonitoringFailure(
            Exception error,
            HttpStatusCode? statusCode = null,
            string responseBody = null)
        {
            string safeBody = string.IsNullOrWhiteSpace(responseBody)
                ? "<empty>"
                : Regex.Replace(
                    responseBody,
                    "(\\\"(?:access_token|refresh_token|token|password|device_key|authorization)\\\"\\s*:\\s*)\\\"[^\\\"]*\\\"",
                    "$1\\\"[REDACTED]\\\"",
                    RegexOptions.IgnoreCase);

            if (safeBody.Length > 2000)
            {
                safeBody = safeBody.Substring(0, 2000) + "…";
            }

            string status = statusCode.HasValue ? ((int)statusCode.Value).ToString() : "unavailable";
            string detail = error is ApiResponseDeserializationException && error.InnerException != null
                ? error.InnerException.GetType().Name + ": " + error.InnerException.Message
                : error.Message;

            Trace.TraceError(
                "Device monitoring summary request failed. ExceptionType={0}; Message={1}; HTTPStatus={2}; ResponseBody={3}",
                error.GetType().FullName,
                detail,
                status,
                safeBody);
        }

        private static bool IsValidSummary(DeviceMonitoringSummary summary)
        {
            if (summary == null ||
                !summary.registered_count.HasValue ||
                !summary.active_count.HasValue ||
                !summary.online_count.HasValue ||
                !summary.offline_count.HasValue ||
                !summary.unknown_count.HasValue)
            {
                return false;
            }

            int registered = summary.registered_count.Value;
            int active = summary.active_count.Value;
            int online = summary.online_count.Value;
            int offline = summary.offline_count.Value;
            int unknown = summary.unknown_count.Value;
            return registered >= 0 && active >= 0 && active <= registered &&
                online >= 0 && offline >= 0 && unknown >= 0 &&
                online + offline + unknown == active;
        }

        private void ShowScreen(UserControl screen)
        {
            if (_notificationPopup != null) _notificationPopup.Visible = false;
            foreach (UserControl currentScreen in plContent.Controls.OfType<UserControl>().ToList())
            {
                plContent.Controls.Remove(currentScreen);
            }

            screen.Dock = DockStyle.Fill;

            plContent.Controls.Add(screen);
            toolStrip1.BringToFront();
            if (_breadcrumb != null)
                _breadcrumb.Text = "Monitoring / " +
                    (screen == _assistanceRequests ? "Assistance" :
                     screen == _emergencyControl ? "Emergency" :
                     screen == _dashboard ? "Dashboard" :
                     screen == _room ? "Rooms" :
                     screen == _deviceManagement ? "Device Management" :
                     screen == _roomMonitoring ? "Device Monitoring" :
                     screen == _userManagement ? "Users" : "Overview");
        }

        private void InitializeSharedHeader(ApiClient apiClient, string accessToken)
        {
            _notificationPopup.Visible = false;
            _notificationCenter.ConfigureRuntime(new NotificationService(apiClient), accessToken, _realtimeService);
            UpdateNotificationBadge(_notificationCenter.UnreadCount);
            _notificationCenter.UnreadCountChanged += NotificationCenter_UnreadCountChanged;
            _notificationBell.Click += async (sender, args) =>
            {
                _notificationPopup.Visible = !_notificationPopup.Visible;
                if (_notificationPopup.Visible)
                {
                    _notificationPopup.BringToFront();
                    await _notificationCenter.RefreshAsync();
                }
            };
            PositionNotificationPopup();
            Resize += (sender, args) => PositionNotificationPopup();
        }

        private void NotificationCenter_UnreadCountChanged(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, EventArgs>(NotificationCenter_UnreadCountChanged), sender, e);
                return;
            }
            UpdateNotificationBadge(_notificationCenter.UnreadCount);
        }

        private void UpdateNotificationBadge(int unreadCount)
        {
            _notificationCountLabel.Text = unreadCount > 9 ? "9+" : unreadCount.ToString();
            _notificationCountLabel.Visible = unreadCount > 0;
            _notificationBell.ToolTipText = unreadCount + " unread notifications";
        }

        private void PositionNotificationPopup()
        {
            if (_notificationPopup == null) return;
            _notificationPopup.Location = new Point(
                Math.Max(kplNavBar.Right + 8, ClientSize.Width - _notificationPopup.Width - 14),
                tsTop.Bottom + 4);
        }

        private async void kbtnAssistance_Click(object sender, EventArgs e)
        {
            ShowScreen(_assistanceRequests);
            await _assistanceRequests.RefreshDataAsync();
        }

        private async void kbtnDashboard_Click(object sender, EventArgs e)
        {
            ShowScreen(_dashboard);
            await _dashboard.RefreshDataAsync();
        }

        private void kplNavBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void kBtnActiveEmergency_Click(object sender, EventArgs e)
        {
            ShowScreen(_emergencyControl);
            await _emergencyControl.ActivateAsync();
        }

        private void kbtnUserManagement_Click(object sender, EventArgs e)
        {
            ShowScreen(_userManagement);
        }

        private async void btnRoomManagement_Click(object sender, EventArgs e)
        {
            ShowScreen(_room);
            await _room.RefreshDataAsync();
        }

        private async void btnDeviceManagement_Click(object sender, EventArgs e)
        {
            ShowScreen(_deviceManagement);
            await _deviceManagement.RefreshDataAsync();
        }

        private async void btnDeviceMonitoring_Click(object sender, EventArgs e)
        {
            ShowScreen(_roomMonitoring);
            await _roomMonitoring.RefreshDataAsync();
        }

        private void btnDevice_Click(object sender, EventArgs e)
        {
            _deviceSubmenuExpanded = !_deviceSubmenuExpanded;
            if (_deviceSubmenuExpanded)
            {
                pnlThingsSubmenu.Visible = true;
            }

            _deviceSubmenuAnimationTimer.Start();
        }

        private void AnimateDeviceSubmenu(object sender, EventArgs e)
        {
            const int step = 10;
            int targetHeight = _deviceSubmenuExpanded ? DeviceSubmenuExpandedHeight : 0;
            int currentHeight = pnlThingsSubmenu.Height;
            pnlThingsSubmenu.Height = currentHeight < targetHeight
                ? Math.Min(currentHeight + step, targetHeight)
                : Math.Max(currentHeight - step, targetHeight);

            if (pnlThingsSubmenu.Height == targetHeight)
            {
                _deviceSubmenuAnimationTimer.Stop();
                if (!_deviceSubmenuExpanded)
                {
                    pnlThingsSubmenu.Visible = false;
                }
            }
        }

        private void kbtnEmergency_Click(object sender, EventArgs e)
        {

        }

        private void _notificationBell_Click(object sender, EventArgs e)
        {

        }
    }
}
