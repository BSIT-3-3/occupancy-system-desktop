using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Linq;
using System.Windows.Forms;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Models;
using OccupancyMonitor.Models.Realtime;
using OccupancyMonitor.Services;
using OccupancyMonitor.Services.Realtime;

namespace OccupancyMonitor.Controls
{
    public sealed partial class NotificationCenter : UserControl
    {
        private NotificationService _service;
        private IRealtimeService _realtimeService;
        private readonly List<NotificationDto> _items = new List<NotificationDto>();
        private readonly HashSet<int> _markingRead = new HashSet<int>();
        private readonly HashSet<int> _deleting = new HashSet<int>();
        private readonly HashSet<int> _deletedIds = new HashSet<int>();
        private readonly HashSet<int> _knownIds = new HashSet<int>();
        private readonly HashSet<int> _unseenIds = new HashSet<int>();
        private readonly HashSet<int> _pendingEventIds = new HashSet<int>();
        private Timer _refreshTimer;
        private int _unreadCount;
        private int _initialUnseenCount;
        private int _cursor;
        private int _initialCursor;
        private bool _initialized;
        private bool _panelOpen;
        private bool _refreshing;
        private bool _refreshQueued;
        private TaskCompletionSource<bool> _refreshCompletion;
        private int _mutationVersion;
        private int _clearedThroughId;
        private bool _clearingAll;
        private readonly DateTime _sessionStartedAtUtc = DateTime.UtcNow;
        private string _statusText = "Loading notifications...";

        public event EventHandler UnreadCountChanged;
        public event EventHandler UnseenCountChanged;
        public event EventHandler NotificationsCleared;

        public int UnreadCount => _unreadCount;
        public int UnseenCount => _initialUnseenCount + _unseenIds.Count;

        public NotificationCenter()
        {
            InitializeComponent();
            if (!IsInDesignMode) Render();
            _list.SizeChanged += (sender, args) => ResizeRows();
        }

        private bool IsInDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            DesignMode || (Site != null && Site.DesignMode);

        public NotificationCenter(NotificationService service) : this()
        {
            ConfigureRuntime(service);
        }

        public void ConfigureRuntime(NotificationService service)
        {
            ConfigureRuntime(service, null);
        }

        public void ConfigureRuntime(NotificationService service,
            IRealtimeService realtimeService)
        {
            if (IsInDesignMode) return;
            if (_refreshTimer != null) throw new InvalidOperationException("Notifications are already configured.");
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _realtimeService = realtimeService;
            if (_realtimeService != null)
            {
                _realtimeService.NotificationCreated += RealtimeService_NotificationCreated;
                _realtimeService.ConnectionRestored += RealtimeService_ConnectionRestored;
            }

            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
            Disposed += NotificationCenter_Disposed;
        }

        public async Task<bool> RefreshAsync()
        {
            if (IsInDesignMode || _service == null || IsDisposed || Disposing) return false;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(async () => await RefreshAsync()));
                }
                catch (InvalidOperationException) { return false; }
                return false;
            }
            if (_refreshing)
            {
                _refreshQueued = true;
                return await _refreshCompletion.Task;
            }

            _refreshing = true;
            _refreshCompletion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            bool success = false;
            try
            {
                do
                {
                    _refreshQueued = false;
                    success = await RefreshOnceAsync();
                }
                while (_refreshQueued && !IsDisposed && !Disposing);
                return success;
            }
            finally
            {
                _refreshing = false;
                _refreshCompletion.TrySetResult(success);
            }
        }

        public Task<bool> OpenAsync()
        {
            _panelOpen = true;
            return RefreshAsync();
        }

        public void ClosePanel() { _panelOpen = false; }

        private async Task<bool> RefreshOnceAsync()
        {
            int mutationVersion = _mutationVersion;
            try
            {
                Trace.TraceInformation("Notification REST refresh started.");
                NotificationPageDto page = await _service.GetNotificationsAsync(null);
                if (IsDisposed || Disposing) return false;
                if (page == null || page.Items == null || !page.UnreadCount.HasValue ||
                    page.UnreadCount.Value < 0 ||
                    page.Items.Any(item => item == null || item.Id <= 0 || !item.IsRead.HasValue))
                    throw new InvalidOperationException("The notifications response is incomplete.");
                if (mutationVersion != _mutationVersion)
                {
                    _refreshQueued = true;
                    Trace.TraceInformation("Notification REST response discarded because a read/delete operation completed during refresh.");
                    return false;
                }

                await SynchronizeUnseenAsync(page);
                if (IsDisposed || Disposing) return false;
                if (mutationVersion != _mutationVersion)
                {
                    _refreshQueued = true;
                    return false;
                }

                _items.Clear();
                _items.AddRange(page.Items.Where(item => !_deletedIds.Contains(item.Id)));
                _unreadCount = Math.Max(0, page.UnreadCount.Value -
                    page.Items.Count(item => _deletedIds.Contains(item.Id) && item.IsRead == false));
                _statusText = null;
                Render();
                if (_panelOpen)
                {
                    _initialUnseenCount = 0;
                    foreach (var item in _items) _unseenIds.Remove(item.Id);
                }
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
                UnseenCountChanged?.Invoke(this, EventArgs.Empty);
                Trace.TraceInformation("Notification REST refresh completed: {0} record(s), unread_count={1}.",
                    _items.Count, _unreadCount);
                return true;
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return false;
                Trace.TraceError("Notification REST refresh failed: {0}.", error.GetType().Name);
                // Keep the last successful records and unread count on background failures.
                if (_items.Count == 0)
                {
                    _statusText = ErrorText(error);
                    Render();
                }
                return false;
            }
        }

        private async Task SynchronizeUnseenAsync(NotificationPageDto latest)
        {
            int latestId = latest.Items.Count == 0 ? 0 : latest.Items.Max(item => item.Id);
            int[] eventIds = _pendingEventIds.ToArray();
            if (!_initialized)
            {
                _initialUnseenCount = latest.UnreadCount.Value;
                _cursor = latestId;
                _initialCursor = latestId;
                _knownIds.UnionWith(latest.Items.Select(item => item.Id));
                _initialized = true;
                _pendingEventIds.ExceptWith(eventIds);
                return;
            }

            int nextCursor = _cursor;
            var discovered = new HashSet<int>();
            if (latestId > nextCursor)
            {
                while (true)
                {
                    NotificationPageDto page = await _service.GetNotificationsAfterAsync(nextCursor, null);
                    if (page?.Items == null || page.Items.Count > 100 ||
                        page.Items.Any(item => item == null || item.Id <= nextCursor))
                        throw new InvalidOperationException("The notification cursor response is incomplete.");
                    if (page.Items.Count == 0) break;
                    int advanced = page.Items.Max(item => item.Id);
                    if (page.NextCursor != advanced)
                        throw new InvalidOperationException("The notification cursor did not advance correctly.");
                    discovered.UnionWith(page.Items.Select(item => item.Id));
                    nextCursor = advanced;
                    if (page.Items.Count < 100) break;
                }
            }
            foreach (var item in latest.Items)
                if (!_knownIds.Contains(item.Id) &&
                    (item.Id > _initialCursor ||
                     item.CreatedAt?.ToUniversalTime() >= _sessionStartedAtUtc))
                    discovered.Add(item.Id);
            foreach (int id in eventIds)
            {
                if (_knownIds.Contains(id) || discovered.Contains(id) || _deletedIds.Contains(id)) continue;
                try
                {
                    NotificationDto item = await _service.GetNotificationAsync(id, null);
                    if (item != null && item.Id == id &&
                        (id > _initialCursor || item.CreatedAt?.ToUniversalTime() >= _sessionStartedAtUtc))
                        discovered.Add(id);
                }
                catch (ApiException error) when (error.StatusCode == HttpStatusCode.NotFound)
                {
                    // A notification deleted before its event was processed is not unseen.
                }
            }
            if (IsDisposed || Disposing) return;
            foreach (int id in discovered)
                if (!_knownIds.Contains(id) && !_deletedIds.Contains(id)) _unseenIds.Add(id);
            _knownIds.UnionWith(discovered);
            _knownIds.UnionWith(latest.Items.Select(item => item.Id));
            _pendingEventIds.ExceptWith(eventIds);
            _cursor = Math.Max(_cursor, nextCursor);
        }

        private async void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (Parent != null && !IsDisposed && !Disposing) await RefreshAsync();
        }

        private void RealtimeService_NotificationCreated(object sender,
            RealtimeEventReceivedEventArgs<NotificationCreatedData> args)
        {
            if (IsDisposed || Disposing || args == null || args.Envelope == null || args.Envelope.data == null) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, RealtimeEventReceivedEventArgs<NotificationCreatedData>>(
                    RealtimeService_NotificationCreated), sender, args);
                return;
            }
            Trace.TraceInformation("Notification-created event received for notification_id={0}; refreshing authoritative data.",
                args.Envelope.data.notification_id);
            int notificationId = args.Envelope.data.notification_id;
            if (notificationId <= _clearedThroughId || _knownIds.Contains(notificationId) ||
                !_pendingEventIds.Add(notificationId)) return;
            _ = RefreshAsync();
        }

        private void RealtimeService_ConnectionRestored(object sender,
            RealtimeConnectionRestoredEventArgs args)
        {
            if (IsDisposed || Disposing || args == null || !args.IsReconnection) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, RealtimeConnectionRestoredEventArgs>(
                    RealtimeService_ConnectionRestored), sender, args);
                return;
            }
            Trace.TraceInformation("Notification synchronization requested after Socket.IO reconnection.");
            _ = RefreshAsync();
        }

        private void NotificationCenter_Disposed(object sender, EventArgs e)
        {
            if (_realtimeService != null)
            {
                _realtimeService.NotificationCreated -= RealtimeService_NotificationCreated;
                _realtimeService.ConnectionRestored -= RealtimeService_ConnectionRestored;
                _realtimeService = null;
            }
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer.Tick -= RefreshTimer_Tick;
                _refreshTimer.Dispose();
                _refreshTimer = null;
            }
            _knownIds.Clear();
            _unseenIds.Clear();
            _pendingEventIds.Clear();
            _initialUnseenCount = 0;
            Disposed -= NotificationCenter_Disposed;
        }

        private async Task MarkReadAsync(NotificationDto item)
        {
            if (item.IsRead != false || _deleting.Contains(item.Id) ||
                !_items.Contains(item) || !_markingRead.Add(item.Id)) return;
            try
            {
                NotificationReadResultDto result = await _service.MarkReadAsync(item.Id, null);
                if (IsDisposed || Disposing || !_items.Contains(item)) return;
                if (result == null || result.Id != item.Id || result.IsRead != true ||
                    !result.UnreadCount.HasValue || result.UnreadCount.Value < 0)
                    throw new InvalidOperationException("The read confirmation is incomplete.");

                item.IsRead = true;
                _mutationVersion++;
                if (_refreshing) _refreshQueued = true;
                _unreadCount = result.UnreadCount.Value;
                _statusText = null;
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing || !_items.Contains(item)) return;
                Trace.TraceError("Marking notification read failed: {0}", error);
                _statusText = ErrorText(error);
                _unreadLabel.Text = _statusText;
            }
            finally
            {
                _markingRead.Remove(item.Id);
            }
        }

        private async Task DeleteAsync(NotificationDto item)
        {
            if (_service == null || !_deleting.Add(item.Id)) return;
            try
            {
                await _service.DeleteNotificationAsync(item.Id, null);
                if (IsDisposed || Disposing) return;

                _deletedIds.Add(item.Id);
                _unseenIds.Remove(item.Id);
                _pendingEventIds.Remove(item.Id);
                _mutationVersion++;
                if (_refreshing) _refreshQueued = true;
                int removed = _items.RemoveAll(notification => notification.Id == item.Id);
                if (removed > 0 && item.IsRead == false)
                    _unreadCount = Math.Max(0, _unreadCount - 1);
                _statusText = null;
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
                UnseenCountChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                Trace.TraceError("Deleting notification failed: {0}", error);
                _statusText = ErrorText(error);
                _unreadLabel.Text = _statusText;
            }
            finally
            {
                _deleting.Remove(item.Id);
            }
        }

        private async void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_service == null || _clearingAll ||
                (_items.Count == 0 && _unreadCount == 0)) return;
            if (MessageBox.Show(FindForm(),
                "Clear all notifications for every administrator? This cannot be undone. " +
                "Room activity, assistance requests, emergencies, and audit records remain available.",
                "Clear notifications", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes) return;
            _clearingAll = true;
            btnClearAll.Enabled = false;
            try
            {
                NotificationClearResultDto result = await _service.ClearAllAsync(null);
                if (IsDisposed || Disposing) return;
                if (result == null || !result.ClearedCount.HasValue ||
                    !result.ClearedThroughId.HasValue || result.ClearedCount.Value < 0 ||
                    result.ClearedThroughId.Value < 0)
                    throw new InvalidOperationException("The notification clear confirmation is incomplete.");
                _clearedThroughId = Math.Max(_clearedThroughId, result.ClearedThroughId.Value);
                _knownIds.RemoveWhere(id => id <= _clearedThroughId);
                _unseenIds.RemoveWhere(id => id <= _clearedThroughId);
                _pendingEventIds.RemoveWhere(id => id <= _clearedThroughId);
                _deletedIds.RemoveWhere(id => id <= _clearedThroughId);
                _initialUnseenCount = 0;
                _cursor = Math.Max(_cursor, _clearedThroughId);
                _initialCursor = Math.Max(_initialCursor, _clearedThroughId);
                _initialized = true;
                _items.Clear();
                _unreadCount = 0;
                _mutationVersion++;
                if (_refreshing) _refreshQueued = true;
                _statusText = null;
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
                UnseenCountChanged?.Invoke(this, EventArgs.Empty);
                NotificationsCleared?.Invoke(this, EventArgs.Empty);
                await RefreshAsync();
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                Trace.TraceError("Clearing notifications failed: {0}", error.GetType().Name);
                _statusText = ErrorText(error);
                _unreadLabel.Text = _statusText;
            }
            finally
            {
                _clearingAll = false;
                if (!IsDisposed && !Disposing) Render();
            }
        }

        private void Render()
        {
            btnClearAll.Enabled = !_clearingAll && _service != null &&
                (_items.Count > 0 || _unreadCount > 0);
            _unreadLabel.Text = _statusText ??
                (_unreadCount == 0 ? "You're all caught up" : _unreadCount + " unread");
            _list.SuspendLayout();
            try
            {
                if (_previewRow.Parent == _list) _list.Controls.Remove(_previewRow);
                _previewRow.Visible = false;
                foreach (Control control in _list.Controls.Cast<Control>().Where(item => item != _emptyLabel).ToList())
                    control.Dispose();
                _emptyLabel.Text = _statusText == null ? "No notifications yet" : string.Empty;
                _emptyLabel.Visible = _items.Count == 0;
                if (_items.Count == 0)
                {
                    return;
                }
                foreach (NotificationDto notification in _items)
                {
                    var row = new NotificationRow
                    {
                        Width = Math.Max(200, _list.ClientSize.Width - 8),
                        Margin = new Padding(0, 0, 0, 6)
                    };
                    row.SetData(TitleFor(notification.Type), notification.Message,
                        notification.CreatedAt, notification.IsRead == false);
                    row.DeleteRequested += async (sender, args) => await DeleteAsync(notification);
                    row.OpenRequested += async (sender, args) => await MarkReadAsync(notification);
                    _list.Controls.Add(row);
                }
            }
            finally
            {
                _list.ResumeLayout();
            }
        }

        private static string TitleFor(string type)
        {
            switch (type)
            {
                case "OCCUPANCY_CHANGED": return "Occupancy changed";
                case "ASSISTANCE_REQUESTED": return "Assistance requested";
                case "EMERGENCY_BROADCAST": return "Emergency broadcast";
                case "GATEWAY_COMMAND_FAILED": return "Broadcast delivery failed";
                case "DEVICE_ONLINE": return "Device online";
                case "DEVICE_OFFLINE": return "Device offline";
                default: return string.IsNullOrWhiteSpace(type)
                    ? "System notification" : type.Replace('_', ' ');
            }
        }

        private static string ErrorText(Exception error)
        {
            var api = error as ApiException;
            if (api != null)
            {
                if (api.StatusCode == HttpStatusCode.Unauthorized ||
                    api.StatusCode == HttpStatusCode.Forbidden)
                    return "Sign in as an administrator to view notifications.";
                return "Notifications unavailable: " + api.GetDisplayMessage();
            }
            if (error is HttpRequestException || error is TaskCanceledException)
                return "Cannot connect to the notification server.";
            return "Notifications unavailable: " + error.Message;
        }

        private void ResizeRows()
        {
            foreach (NotificationRow row in _list.Controls.OfType<NotificationRow>())
                row.Width = Math.Max(200, _list.ClientSize.Width - 8);
        }

        private void _unreadLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
