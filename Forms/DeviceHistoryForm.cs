using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;

namespace OccupancyMonitor.Forms
{
    public partial class DeviceHistoryForm : Form
    {
        private DeviceMonitoringService _service;
        private string _accessToken;
        private string _deviceId;
        private List<DeviceStatusHistoryModel> _history = new List<DeviceStatusHistoryModel>();
        private bool _loading;

        public DeviceHistoryForm()
        {
            InitializeComponent();
            cboEventType.SelectedIndex = 0;
            lblState.Text = "History loads when this dialog opens.";
            pager.PageChanged += (sender, args) => ApplyFilters();
        }

        public DeviceHistoryForm(DeviceMonitoringService service, string accessToken, string deviceId) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _accessToken = accessToken;
            _deviceId = deviceId ?? throw new ArgumentNullException(nameof(deviceId));
            lblDevice.Text = "Device " + deviceId + " · Connectivity transitions";
        }

        private async void DeviceHistoryForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime || DesignMode || _service == null) return;
            await RefreshHistoryAsync();
        }

        private async Task RefreshHistoryAsync()
        {
            if (_loading) return;
            _loading = true;
            btnRefresh.Enabled = false;
            lblState.Text = "Loading history...";
            try
            {
                List<DeviceStatusHistoryModel> rows = await _service.GetDeviceHistoryAsync(_deviceId, _accessToken);
                if (IsDisposed || Disposing) return;
                if (rows == null || rows.Any(row => row == null || row.device_id != _deviceId))
                    throw new InvalidOperationException("The device history response is incomplete.");
                _history = rows.OrderByDescending(row => row.changed_at)
                    .ThenByDescending(row => row.device_status_id).ToList();
                ApplyFilters(true);
            }
            catch (Exception error)
            {
                if (IsDisposed || Disposing) return;
                Trace.TraceError("Device history request failed: {0}", error);
                _history.Clear();
                gridHistory.DataSource = null;
                pager.SetTotalItems(0);
                lblState.Text = "Device history unavailable: " + error.Message;
            }
            finally
            {
                _loading = false;
                if (!IsDisposed) btnRefresh.Enabled = true;
            }
        }

        private void ApplyFilters(bool resetPage = false)
        {
            IEnumerable<DeviceStatusHistoryModel> rows = _history;
            if (dtpFrom.Checked)
                rows = rows.Where(row => row.changed_at.HasValue &&
                    row.changed_at.Value.ToLocalTime().Date >= dtpFrom.Value.Date);
            if (dtpTo.Checked)
                rows = rows.Where(row => row.changed_at.HasValue &&
                    row.changed_at.Value.ToLocalTime().Date <= dtpTo.Value.Date);
            string type = cboEventType.SelectedItem as string;
            if (type == "Online" || type == "Offline")
                rows = rows.Where(row => string.Equals(row.new_status, type, StringComparison.OrdinalIgnoreCase));
            List<DeviceStatusHistoryModel> filtered = rows.ToList();
            pager.SetTotalItems(filtered.Count, resetPage);
            gridHistory.DataSource = filtered
                .Skip((pager.CurrentPage - 1) * pager.PageSize)
                .Take(pager.PageSize)
                .Select(row => new HistoryDisplayRow
                {
                    When = row.changed_at.HasValue ? row.changed_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "Unknown",
                    EventType = string.Equals(row.new_status, "ONLINE", StringComparison.OrdinalIgnoreCase)
                        ? "Device connected" : string.Equals(row.new_status, "OFFLINE", StringComparison.OrdinalIgnoreCase)
                        ? "Device disconnected" : "Status changed",
                    Description = (row.previous_status ?? "Unknown") + " → " + (row.new_status ?? "Unknown") +
                        (string.IsNullOrWhiteSpace(row.reason) ? "" : " · " + row.reason.Replace('_', ' ').ToLowerInvariant()),
                    Result = row.new_status ?? "Unknown"
                }).ToList();
            lblState.Text = filtered.Count == 0 ? "No recorded transitions match these filters."
                : filtered.Count + " recorded transition" + (filtered.Count == 1 ? "" : "s") +
                  (_history.Count >= 500 ? " (latest 500 returned by server)" : "");
        }

        private void FiltersChanged(object sender, EventArgs e)
        {
            if (_service != null) ApplyFilters(true);
        }
        private async void btnRefresh_Click(object sender, EventArgs e) => await RefreshHistoryAsync();
        private void btnClose_Click(object sender, EventArgs e) => Close();

        private sealed class HistoryDisplayRow
        {
            public string When { get; set; }
            public string EventType { get; set; }
            public string Description { get; set; }
            public string Result { get; set; }
        }
    }
}
