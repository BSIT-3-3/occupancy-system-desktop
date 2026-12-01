using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class ucDeviceMonitoring : UserControl
    {
        private const int RefreshIntervalMilliseconds = 15000;
        private static readonly Font StatusFont = new Font("Segoe UI", 9F, FontStyle.Bold);
        private readonly Timer _refreshTimer;
        private readonly PaginationBar _pager;
        private readonly ClientGridSort<DeviceMonitoringDisplayRow> _sort;
        private DeviceMonitoringService _monitoringService;
        private string _accessToken;
        private List<DeviceMonitoringStatusModel> _devices = new List<DeviceMonitoringStatusModel>();
        private bool _isRefreshing;

        public ucDeviceMonitoring()
        {
            InitializeComponent();
            _pager = new PaginationBar();
            _pager.AttachBelow(dgvDeviceMonitoring);
            _pager.PageChanged += (sender, args) => ApplyFilters();
            _sort = new ClientGridSort<DeviceMonitoringDisplayRow>(dgvDeviceMonitoring, () => ApplyFilters(true));
            InitializeMonitoringUi();

            _refreshTimer = new Timer { Interval = RefreshIntervalMilliseconds };
            _refreshTimer.Tick += async (sender, args) => await RefreshDataAsync();
            Disposed += (sender, args) =>
            {
                _refreshTimer.Stop();
                _refreshTimer.Dispose();
            };
        }

        public ucDeviceMonitoring(DeviceMonitoringService monitoringService, string accessToken)
            : this()
        {
            _monitoringService = monitoringService ?? throw new ArgumentNullException(nameof(monitoringService));
            _accessToken = accessToken;
        }

        private void InitializeMonitoringUi()
        {
            AppDataGridViewStyle.Apply(dgvDeviceMonitoring);
            AppButtonStyle.Apply(btnViewHistory, AppButtonType.Secondary);
            AppButtonStyle.Apply(btnViewDetails, AppButtonType.Primary);
            lblOnline.Values.Text = "--";
            lblOffile.Values.Text = "--";
            dgvDeviceMonitoring.AutoGenerateColumns = false;
            dgvDeviceMonitoring.AllowUserToAddRows = false;
            dgvDeviceMonitoring.ReadOnly = true;
            dgvDeviceMonitoring.MultiSelect = false;
            dgvDeviceMonitoring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeviceMonitoring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "deviceIdColumn",
                HeaderText = "Device ID",
                DataPropertyName = "DeviceId",
                FillWeight = 75
            });
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "deviceNameColumn",
                HeaderText = "Room Node",
                DataPropertyName = "DeviceName",
                FillWeight = 90
            });
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "roomColumn",
                HeaderText = "Room",
                DataPropertyName = "Room",
                FillWeight = 70
            });
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "registrationStatusColumn",
                HeaderText = "Registration",
                DataPropertyName = "RegistrationStatus",
                FillWeight = 75
            });
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "currentStatusColumn",
                HeaderText = "Connection Status",
                DataPropertyName = "CurrentStatus",
                FillWeight = 125
            });
            dgvDeviceMonitoring.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "lastCommunicationColumn",
                HeaderText = "Last Communication",
                DataPropertyName = "LastCommunication",
                FillWeight = 115
            });
            dgvDeviceMonitoring.CellFormatting += dgvDeviceMonitoring_CellFormatting;

            cbFilterStatus.Items.Clear();
            cbFilterStatus.Items.AddRange(new object[] { "All Statuses", "ONLINE", "OFFLINE", "UNKNOWN" });
            cbFilterStatus.SelectedIndex = 0;
            cbFilterStatus.SelectedIndexChanged += (sender, args) => ApplyFilters(true);
            txtSearch.TextChanged += (sender, args) => ApplyFilters(true);
        }

        private async void ucDeviceMonitoring_Load(object sender, EventArgs e)
        {
            if (_monitoringService == null)
            {
                return;
            }

            await RefreshDataAsync();
            _refreshTimer.Start();
        }

        public async Task RefreshDataAsync()
        {
            if (_monitoringService == null || _isRefreshing || IsDisposed || Disposing)
            {
                return;
            }

            _isRefreshing = true;
            lblOnline.Values.Text = "--";
            lblOffile.Values.Text = "--";
            dgvDeviceMonitoring.AccessibleDescription = "Loading device monitoring data.";
            try
            {
                List<DeviceMonitoringStatusModel> devices =
                    await _monitoringService.GetDeviceStatusesAsync(_accessToken);
                if (IsDisposed || Disposing)
                {
                    return;
                }

                if (devices == null)
                {
                    throw new InvalidOperationException("The device monitoring endpoint returned an empty response.");
                }

                _devices = devices;
                UpdateStatusCounts();
                ApplyFilters();
                dgvDeviceMonitoring.AccessibleDescription = _devices.Count == 0
                    ? "No devices were returned by the monitoring API."
                    : "Device monitoring data refreshed successfully.";
            }
            catch (Exception error)
            {
                Trace.TraceError(
                    "Device monitoring list refresh failed. ExceptionType={0}; Message={1}",
                    error.GetType().FullName,
                    error.Message);
                if (!IsDisposed && !Disposing)
                {
                    _devices.Clear();
                    lblOnline.Values.Text = "--";
                    lblOffile.Values.Text = "--";
                    dgvDeviceMonitoring.DataSource = null;
                    _pager.SetTotalItems(0);
                    dgvDeviceMonitoring.AccessibleDescription = "Device monitoring data is unavailable.";
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private void UpdateStatusCounts()
        {
            lblOnline.Values.Text = _devices.Count(device => IsStatus(device, "ONLINE")).ToString();
            lblOffile.Values.Text = _devices.Count(device => IsStatus(device, "OFFLINE")).ToString();
        }

        private void ApplyFilters(bool resetPage = false)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim();
            string status = cbFilterStatus.SelectedItem as string;

            var rows = _devices
                .Where(device => status == "All Statuses" || string.IsNullOrWhiteSpace(status) || IsStatus(device, status))
                .Where(device => MatchesSearch(device, search))
                .Select(CreateDisplayRow)
                .ToList();

            rows = _sort.Sort(rows);

            _pager.SetTotalItems(rows.Count, resetPage);
            dgvDeviceMonitoring.DataSource = rows
                .Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize)
                .ToList();
            _sort.ApplySortGlyph();
        }

        private static bool IsStatus(DeviceMonitoringStatusModel device, string status)
        {
            return device != null && string.Equals(
                device.current_status,
                status,
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool MatchesSearch(DeviceMonitoringStatusModel device, string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return true;
            }

            return Contains(device.device_id, search) ||
                Contains(device.device_code, search) ||
                Contains(device.device_name, search) ||
                Contains(device.room?.room_number, search) ||
                Contains(device.room?.room_name, search) ||
                Contains(device.current_status, search) ||
                Contains(device.registration_status, search);
        }

        private static bool Contains(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static DeviceMonitoringDisplayRow CreateDisplayRow(DeviceMonitoringStatusModel device)
        {
            string connectionStatus = string.IsNullOrWhiteSpace(device.current_status)
                ? "UNKNOWN"
                : device.current_status.ToUpperInvariant();
            if (connectionStatus == "OFFLINE")
            {
                connectionStatus = "OFFLINE - stopped communicating";
            }

            return new DeviceMonitoringDisplayRow
            {
                DeviceId = device.device_id,
                DeviceName = string.IsNullOrWhiteSpace(device.device_name) ? device.device_code : device.device_name,
                Room = device.room == null
                    ? "Unassigned"
                    : string.Join(" - ", new[] { device.room.room_number, device.room.room_name }.Where(part => !string.IsNullOrWhiteSpace(part))),
                RegistrationStatus = device.registration_status,
                CurrentStatus = connectionStatus,
                LastCommunication = device.last_communication_at.HasValue
                    ? device.last_communication_at.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss")
                    : "Never"
            };
        }

        private void dgvDeviceMonitoring_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDeviceMonitoring.Columns[e.ColumnIndex].Name != "currentStatusColumn")
            {
                return;
            }

            string status = Convert.ToString(e.Value);
            if (status.StartsWith("OFFLINE", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.Firebrick;
                e.CellStyle.Font = StatusFont;
            }
            else if (status.StartsWith("ONLINE", StringComparison.OrdinalIgnoreCase))
            {
                e.CellStyle.ForeColor = Color.SeaGreen;
                e.CellStyle.Font = StatusFont;
            }
        }

        private sealed class DeviceMonitoringDisplayRow
        {
            public string DeviceId { get; set; }
            public string DeviceName { get; set; }
            public string Room { get; set; }
            public string RegistrationStatus { get; set; }
            public string CurrentStatus { get; set; }
            public string LastCommunication { get; set; }
        }
    }
}
