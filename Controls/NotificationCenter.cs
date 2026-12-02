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
using OccupancyMonitor.Services;

namespace OccupancyMonitor.Controls
{
    public sealed partial class NotificationCenter : UserControl
    {
        private NotificationService _service;
        private string _accessToken;
        private readonly List<NotificationDto> _items = new List<NotificationDto>();
        private readonly HashSet<int> _markingRead = new HashSet<int>();
        private readonly HashSet<int> _deleting = new HashSet<int>();
        private readonly HashSet<int> _deletedIds = new HashSet<int>();
        private Timer _refreshTimer;
        private int _unreadCount;
        private bool _refreshing;
        private string _statusText = "Loading notifications...";

        public event EventHandler UnreadCountChanged;

        public int UnreadCount => _unreadCount;

        public NotificationCenter()
        {
            InitializeComponent();
            if (!IsInDesignMode) Render();
            _list.SizeChanged += (sender, args) => ResizeRows();
        }

        private bool IsInDesignMode => LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            DesignMode || (Site != null && Site.DesignMode);

        public NotificationCenter(NotificationService service, string accessToken) : this()
        {
            ConfigureRuntime(service, accessToken);
        }

        public void ConfigureRuntime(NotificationService service, string accessToken)
        {
            if (IsInDesignMode) return;
            if (_refreshTimer != null) throw new InvalidOperationException("Notifications are already configured.");
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _accessToken = accessToken;

            _refreshTimer = new Timer { Interval = 30000 };
            _refreshTimer.Tick += async (sender, args) =>
            {
                if (Parent != null) await RefreshAsync();
            };
            _refreshTimer.Start();
            Disposed += (sender, args) => _refreshTimer.Dispose();
        }

        public async Task RefreshAsync()
        {
            if (IsInDesignMode || _service == null) return;
            if (_refreshing || IsDisposed || Disposing) return;
            _refreshing = true;
            try
            {
                NotificationPageDto page = await _service.GetNotificationsAsync(_accessToken);
                if (IsDisposed || Disposing) return;
                if (page == null || page.Items == null || !page.UnreadCount.HasValue ||
                    page.UnreadCount.Value < 0 ||
                    page.Items.Any(item => item == null || item.Id <= 0 || !item.IsRead.HasValue))
                    throw new InvalidOperationException("The notifications response is incomplete.");

                _items.Clear();
                _items.AddRange(page.Items.Where(item => !_deletedIds.Contains(item.Id)));
                _unreadCount = Math.Max(0, page.UnreadCount.Value -
                    page.Items.Count(item => _deletedIds.Contains(item.Id) && item.IsRead == false));
                _statusText = null;
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                Trace.TraceError("Notifications request failed: {0}", error);
                _items.Clear();
                _unreadCount = 0;
                _statusText = ErrorText(error);
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
            }
            finally
            {
                _refreshing = false;
            }
        }

        private async Task MarkReadAsync(NotificationDto item)
        {
            if (item.IsRead != false || _deleting.Contains(item.Id) ||
                !_items.Contains(item) || !_markingRead.Add(item.Id)) return;
            try
            {
                NotificationReadResultDto result = await _service.MarkReadAsync(item.Id, _accessToken);
                if (IsDisposed || Disposing || !_items.Contains(item)) return;
                if (result == null || result.Id != item.Id || result.IsRead != true ||
                    !result.UnreadCount.HasValue || result.UnreadCount.Value < 0)
                    throw new InvalidOperationException("The read confirmation is incomplete.");

                item.IsRead = true;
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
                await _service.DeleteNotificationAsync(item.Id, _accessToken);
                if (IsDisposed || Disposing) return;

                _deletedIds.Add(item.Id);
                int removed = _items.RemoveAll(notification => notification.Id == item.Id);
                if (removed > 0 && item.IsRead == false)
                    _unreadCount = Math.Max(0, _unreadCount - 1);
                _statusText = null;
                Render();
                UnreadCountChanged?.Invoke(this, EventArgs.Empty);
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

        private void Render()
        {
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
