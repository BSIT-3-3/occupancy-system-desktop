using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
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
        internal bool IsSessionClosing => _isClosingForSessionEnd;
        private Dashboard _dashboard;
        private ucRoom _room;
        private uccDeviceManagement _deviceManagement;
        private ucUserProfile _userManagement;
        private readonly bool _canManageUsers;
        private readonly DeviceMonitoringService _deviceMonitoringService;
        private readonly LoginService _loginService;
        private readonly IAuthenticationSession _session;
        private readonly IRealtimeService _realtimeService;
        private readonly Timer _deviceMonitoringTimer;
        private bool _isRefreshingDeviceMonitoring;
        private bool _deviceMonitoringRefreshQueued;
        private ucDeviceMonitoring _roomMonitoring;
        private ucAssistanceRequest _assistanceRequests;
        private ucEmergencyControl _emergencyControl;
        private const int DeviceSubmenuExpandedHeight = 100;
        private readonly Timer _deviceSubmenuAnimationTimer;
        private bool _deviceSubmenuExpanded;
        private bool _isClosingForSessionEnd;
        private bool _sessionShutdownComplete;
        private bool _sessionResourcesReleased;
        public IRealtimeService RealtimeService { get { return _realtimeService; } }
        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IAuthenticationSession session, LoginService loginService, ApiClient apiClient,
            LoginUser currentUser, IRealtimeService realtimeService) : this()
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _canManageUsers = currentUser != null &&
                string.Equals(currentUser.Role_Name, "ADMIN", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(currentUser.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase);
            kbtnUserManagement.Visible = _canManageUsers;
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
            _realtimeService = realtimeService;
            _session.AuthenticationEnded += Session_AuthenticationEnded;
            InitializeSharedHeader(apiClient);
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged += RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }
            kbtnAssistance.Click += kbtnAssistance_Click;
            _deviceSubmenuAnimationTimer = new Timer { Interval = 15 };
            _deviceSubmenuAnimationTimer.Tick += AnimateDeviceSubmenu;
            FormClosing += MainForm_FormClosing;
            FormClosed += MainForm_FormClosed;
            _deviceMonitoringService = new DeviceMonitoringService(apiClient);
            _deviceMonitoringTimer = new Timer { Interval = 30000 };
            _deviceMonitoringTimer.Tick += async (sender, args) => await RefreshDeviceMonitoringAsync();
            lblTotal.Text = "--";
            toolStripLabel2.Text = "--";
            lblInactive.Text = "--";
            lblConnection.Text = "Room Node status: Loading";
            var dashboardService = new DashboardService(apiClient);
            _dashboard = dashboard1;
            _dashboard.ConfigureRuntime(dashboardService, _realtimeService);
            var roomService = new RoomService(apiClient);
            _assistanceRequests = new ucAssistanceRequest(new AssistanceService(apiClient),
                roomService, _deviceMonitoringService,
                currentUser != null && string.Equals(currentUser.Role_Name, "ADMIN", StringComparison.OrdinalIgnoreCase)
                    && string.Equals(currentUser.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase),
                _realtimeService);
            _room = new ucRoom(roomService, _realtimeService);
            _room.RoomDeleted += async (sender, args) => await _dashboard.RefreshDataAsync();
            _emergencyControl = new ucEmergencyControl(new EmergencyService(apiClient),
                roomService, _deviceMonitoringService, _realtimeService);
            kbtnEmergency.Click += kBtnActiveEmergency_Click;
            _deviceManagement = new uccDeviceManagement(new DeviceService(apiClient), roomService,
                _deviceMonitoringService, _realtimeService);
            if (_canManageUsers)
                _userManagement = new ucUserProfile(new UserService(apiClient));
            ShowScreen(_dashboard);
            _roomMonitoring = new ucDeviceMonitoring(_deviceMonitoringService, _realtimeService);
            Visible = false;
        AutoSize = false;

        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            if (_deviceMonitoringService == null) return;
            if (_realtimeService != null)
            {
                try { await _realtimeService.ConnectAsync(); }
                catch (Exception error) { Trace.TraceWarning("Realtime startup failed with {0}; REST operations remain available.", error.GetType().Name); }
            }
            if (!_session.IsActive) { Close(); return; }
            kbtnDashboard.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kbtnDashboard.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            kbtnDashboard.OverrideFocus.Border.Draw = InheritBool.False;

            await RefreshDeviceMonitoringAsync();
            if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
            await _notificationCenter.RefreshAsync();
            if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
            _deviceMonitoringTimer.Start();
        }

        private void Session_AuthenticationEnded(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => Session_AuthenticationEnded(sender, e))); }
                catch (InvalidOperationException) { }
                return;
            }
            if (!IsHandleCreated) return;
            Trace.TraceWarning("Authentication session ended; returning to login.");
            Close();
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_sessionShutdownComplete || _loginService == null) return;
            e.Cancel = true;
            if (_isClosingForSessionEnd) return;
            if (_session.IsActive &&
                ((_deviceManagement != null && _deviceManagement.HasOpenEditor) ||
                 (_userManagement != null && _userManagement.HasOpenEditor)) &&
                MessageBox.Show(this, "An editor is open. Discard unsaved changes and sign out?",
                    "Confirm sign out", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes) return;

            _isClosingForSessionEnd = true;
            _deviceMonitoringTimer.Stop();
            _deviceSubmenuAnimationTimer.Stop();
            Enabled = false;
            string logoutToken = _session.BeginLogout();
            try
            {
                if (!string.IsNullOrWhiteSpace(logoutToken))
                {
                    using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
                    {
                        await _loginService.LogoutAsync(logoutToken, timeout.Token);
                        Trace.TraceInformation("Desktop logout revoked the server session.");
                    }
                }
            }
            catch (Exception error)
            {
                Trace.TraceWarning("Server logout failed with {0}; local sign-out will continue.",
                    error.GetType().Name);
            }
            finally
            {
                if (_realtimeService != null)
                {
                    try { await _realtimeService.DisconnectAsync(); }
                    catch (Exception error)
                    {
                        Trace.TraceWarning("Realtime shutdown failed with {0}.", error.GetType().Name);
                    }
                }
                _sessionShutdownComplete = true;
                if (!IsDisposed && IsHandleCreated) BeginInvoke(new Action(Close));
                else ReleaseSessionResources();
            }
        }

        private async Task RefreshDeviceMonitoringAsync()
        {
            if (IsDisposed || Disposing || _isClosingForSessionEnd)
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
                        DeviceMonitoringSummary summary = await _deviceMonitoringService.GetSummaryAsync(null);
                        if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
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
                            "Room Nodes  Online: {0}  |  Offline: {1}  |  Unknown: {2}",
                            online, offline, unknown);
                        lblConnection.ToolTipText =
                            "Room Node connectivity from verified heartbeats. This does not indicate Gateway or backend health.";
                        Trace.TraceInformation("Device connectivity summary REST refresh completed.");
                    }
                    catch (ApiResponseDeserializationException error)
                    {
                        LogDeviceMonitoringFailure(error, error.StatusCode, error.ResponseBody);
                        ShowDeviceMonitoringUnavailable();
                    }
                    catch (ApiException error)
                    {
                        LogDeviceMonitoringFailure(error, error.StatusCode, error.ResponseBody);
                        ShowDeviceMonitoringUnavailable();
                    }
                    catch (TaskCanceledException error)
                    {
                        LogDeviceMonitoringFailure(error);
                        ShowDeviceMonitoringUnavailable();
                    }
                    catch (Exception error)
                    {
                        LogDeviceMonitoringFailure(error);
                        ShowDeviceMonitoringUnavailable();
                    }
                }
                while (_deviceMonitoringRefreshQueued && !IsDisposed && !Disposing &&
                    !_isClosingForSessionEnd);
            }
            finally
            {
                _isRefreshingDeviceMonitoring = false;
            }
        }

        private void RealtimeService_DeviceStatusChanged(object sender,
            RealtimeEventReceivedEventArgs<DeviceStatusChangedData> args)
        {
            if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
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
            if (IsDisposed || Disposing || _isClosingForSessionEnd) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<object, RealtimeConnectionRestoredEventArgs>(
                    RealtimeService_ConnectionRestored), sender, args); }
                catch (InvalidOperationException) { }
                return;
            }
            Trace.TraceInformation("MainForm received Socket.IO restoration; refreshing device connectivity summary.");
            _ = RefreshDeviceMonitoringAsync();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ReleaseSessionResources();
        }

        private void ReleaseSessionResources()
        {
            if (_sessionResourcesReleased) return;
            _sessionResourcesReleased = true;
            if (_session != null) _session.AuthenticationEnded -= Session_AuthenticationEnded;
            if (_notificationCenter != null)
            {
                _notificationCenter.UnseenCountChanged -= NotificationCenter_UnseenCountChanged;
                _notificationCenter.NotificationsCleared -= NotificationCenter_NotificationsCleared;
            }
            if (_realtimeService != null)
            {
                _realtimeService.DeviceStatusChanged -= RealtimeService_DeviceStatusChanged;
                _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
            }
            foreach (Form dialog in OwnedForms.ToArray())
            {
                try { if (!dialog.IsDisposed) dialog.Close(); }
                catch (Exception error)
                {
                    Trace.TraceWarning("Owned dialog cleanup failed with {0}.", error.GetType().Name);
                }
            }
            foreach (UserControl module in new UserControl[]
            {
                _dashboard, _room, _assistanceRequests, _roomMonitoring,
                _emergencyControl, _deviceManagement, _userManagement, _notificationCenter
            }.Where(module => module != null).Distinct())
            {
                try { if (!module.IsDisposed) module.Dispose(); }
                catch (Exception error)
                {
                    Trace.TraceWarning("Session module cleanup failed with {0}.", error.GetType().Name);
                }
            }
            if (_deviceMonitoringTimer != null) _deviceMonitoringTimer.Dispose();
            if (_deviceSubmenuAnimationTimer != null) _deviceSubmenuAnimationTimer.Dispose();
            if (_realtimeService != null) _realtimeService.Dispose();
            if (_session != null) _session.Dispose();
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
            lblConnection.Text = "Room Node status: Unknown";
            lblConnection.ToolTipText = "Could not load current Room Node status from the monitoring API";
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
            if (screen == null || (screen == _userManagement && !_canManageUsers)) return;
            if (_notificationPopup != null) _notificationPopup.Visible = false;
            _notificationCenter?.ClosePanel();
            foreach (UserControl currentScreen in plContent.Controls.OfType<UserControl>().ToList())
            {
                plContent.Controls.Remove(currentScreen);
            }

            screen.Dock = DockStyle.Fill;

            plContent.Controls.Add(screen);
            toolStrip1.BringToFront();
            UpdateActiveNavigation(screen);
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

        private void UpdateActiveNavigation(UserControl screen)
        {
            var entries = new[]
            {
                new { Button = kbtnDashboard, Selected = screen == _dashboard },
                new { Button = btnRoomManagement, Selected = screen == _room },
                new { Button = kbtnAssistance, Selected = screen == _assistanceRequests },
                new { Button = btnDevice, Selected = screen == _deviceManagement || screen == _roomMonitoring },
                new { Button = btnDeviceManagement, Selected = screen == _deviceManagement },
                new { Button = btnDeviceMonitoring, Selected = screen == _roomMonitoring },
                new { Button = kbtnEmergency, Selected = screen == _emergencyControl },
                new { Button = kbtnUserManagement, Selected = screen == _userManagement && _canManageUsers }
            };
            foreach (var entry in entries)
            {
                Color background = entry.Selected
                    ? Color.FromArgb(45, 96, 126) : Color.FromArgb(39, 60, 78);
                entry.Button.StateNormal.Back.Color1 = background;
                entry.Button.StateNormal.Back.Color2 = background;
            }
        }

        private void InitializeSharedHeader(ApiClient apiClient)
        {
            _notificationPopup.Visible = false;
            _notificationCenter.ConfigureRuntime(new NotificationService(apiClient), _realtimeService);
            UpdateNotificationBadge(_notificationCenter.UnseenCount);
            _notificationCenter.UnseenCountChanged += NotificationCenter_UnseenCountChanged;
            _notificationCenter.NotificationsCleared += NotificationCenter_NotificationsCleared;
            _notificationBell.Click += async (sender, args) =>
            {
                _notificationPopup.Visible = !_notificationPopup.Visible;
                if (_notificationPopup.Visible)
                {
                    _notificationPopup.BringToFront();
                    await _notificationCenter.OpenAsync();
                }
                else _notificationCenter.ClosePanel();
            };
            PositionNotificationPopup();
            Resize += (sender, args) => PositionNotificationPopup();
        }

        private void NotificationCenter_UnseenCountChanged(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, EventArgs>(NotificationCenter_UnseenCountChanged), sender, e);
                return;
            }
            UpdateNotificationBadge(_notificationCenter.UnseenCount);
        }

        private void NotificationCenter_NotificationsCleared(object sender, EventArgs e)
        {
            if (_dashboard != null && !IsDisposed && !Disposing)
                _ = _dashboard.RefreshDataAsync();
        }

        private void UpdateNotificationBadge(int unseenCount)
        {
            _notificationCountLabel.Text = unseenCount > 9 ? "9+" : unseenCount.ToString();
            _notificationCountLabel.Visible = unseenCount > 0;
            _notificationBell.ToolTipText = unseenCount + " new notifications";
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

        private async void kbtnUserManagement_Click(object sender, EventArgs e)
        {
            if (!_canManageUsers || _userManagement == null || !_session.IsActive) return;
            ShowScreen(_userManagement);
            await _userManagement.RefreshDataAsync();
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
