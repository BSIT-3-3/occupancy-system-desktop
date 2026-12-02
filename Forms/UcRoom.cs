using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Krypton.Toolkit;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;
using OccupancyMonitor.Controls;

namespace OccupancyMonitor.Forms
{
    public partial class ucRoom : UserControl
    {
        private readonly RoomService _service;
        private readonly string _accessToken;
        private readonly Button _editButton;
        private readonly Button _deactivateButton;
        private List<RoomModel> _rooms = new List<RoomModel>();
        private readonly ClientGridSort<RoomManagementRow> _sort;

        public ucRoom()
        {
            InitializeComponent();
        }

        public ucRoom(RoomService service, string accessToken) : this()
        {
            _pager.PageChanged += (sender, args) => ApplyRoomFilters();
            _sort = new ClientGridSort<RoomManagementRow>(kdgvRooms, () => ApplyRoomFilters(true));




            _editButton = btnEdit;
            _deactivateButton = btnDelete;
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _accessToken = accessToken;
            kdgvRooms.AutoGenerateColumns = true;
            _editButton.Enabled = false;
            _deactivateButton.Enabled = false;
            kdgvRooms.SelectionChanged += RoomsGrid_SelectionChanged;

            cbStatusFilter.Items.AddRange(new object[] { "All Statuses", "Active", "Inactive" });
            cbStatusFilter.SelectedIndex = 0;
            cbStatusFilter.SelectedIndexChanged += RoomFilter_Changed;
            txtSearch.TextChanged += RoomFilter_Changed;
        }
        private async Task LoadRoomsAsync()
        {
            try
            {
                _rooms = await _service.GetRoomsAsync(_accessToken) ?? new List<RoomModel>();
                ApplyRoomFilters();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ApplyRoomFilters(bool resetPage = false)
        {
            var search = txtSearch.Text.Trim();
            var statusFilter = cbStatusFilter.SelectedItem as string;
            var filteredRooms = _rooms.Where(item =>
                (string.IsNullOrWhiteSpace(search) ||
                    Contains(item.room_number, search) ||
                    Contains(item.room_name, search) ||
                    Contains(item.occupancy_status, search)) &&
                (statusFilter == "All Statuses" || string.IsNullOrEmpty(statusFilter) ||
                    (statusFilter == "Active" && item.is_active) ||
                    (statusFilter == "Inactive" && !item.is_active)))
                .ToList();

            var rows = filteredRooms.Select(item => new RoomManagementRow
            {
                RoomId = item.room_id,
                Room = item.room_number + " - " + item.room_name,
                Device = "Unavailable",
                LastActivity = item.last_occupancy_update.HasValue
                    ? item.last_occupancy_update.Value.ToLocalTime().ToString("g", CultureInfo.CurrentCulture)
                    : "—",
                Occupancy = item.occupancy_status,
                Status = item.is_active ? "Active" : "Inactive"
            }).ToList();
            rows = _sort.Sort(rows);
            _pager.SetTotalItems(rows.Count, resetPage);
            rows = rows.Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize).ToList();

            kdgvRooms.SelectionChanged -= RoomsGrid_SelectionChanged;
            kdgvRooms.DataSource = null;
            kdgvRooms.DataSource = rows;
            ConfigureGridColumns();
            _sort.ApplySortGlyph();
            kdgvRooms.ClearSelection();
            kdgvRooms.SelectionChanged += RoomsGrid_SelectionChanged;
            UpdateSelectionActions();
        }

        private static bool Contains(string value, string term)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void RoomFilter_Changed(object sender, EventArgs e)
        {
            ApplyRoomFilters(true);
        }

        private void ConfigureGridColumns()
        {
            if (kdgvRooms.Columns.Count == 0) return;
            kdgvRooms.Columns[nameof(RoomManagementRow.RoomId)].HeaderText = "ID";
            kdgvRooms.Columns[nameof(RoomManagementRow.RoomId)].Visible = false;
            kdgvRooms.Columns[nameof(RoomManagementRow.Room)].HeaderText = "Room";
            kdgvRooms.Columns[nameof(RoomManagementRow.Device)].HeaderText = "Device";
            kdgvRooms.Columns[nameof(RoomManagementRow.LastActivity)].HeaderText = "Last Activity";
            kdgvRooms.Columns[nameof(RoomManagementRow.Occupancy)].HeaderText = "Occupancy";
            kdgvRooms.Columns[nameof(RoomManagementRow.Status)].HeaderText = "Status";
        }

        private RoomModel SelectedRoom
        {
            get
            {
                var row = kdgvRooms.SelectedRows.Count == 0
                    ? null
                    : kdgvRooms.SelectedRows[0].DataBoundItem as RoomManagementRow;
                return row == null ? null : _rooms.FirstOrDefault(item => item.room_id == row.RoomId);
            }
        }

        private void RoomsGrid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectionActions();
        }

        private void UpdateSelectionActions()
        {
            var selected = SelectedRoom != null;
            _editButton.Enabled = selected;
            _deactivateButton.Enabled = selected && SelectedRoom.is_active;
        }

        private async Task AddRoomAsync()
        {
            using (var editor = new RoomEditorForm())
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                try { await _service.CreateRoomAsync(editor.GetRequest(), _accessToken); await LoadRoomsAsync(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private async Task EditSelectedRoomAsync()
        {
            var selected = SelectedRoom;
            if (selected == null) return;
            using (var editor = new RoomEditorForm(selected))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                try { await _service.UpdateRoomAsync(selected.room_id, editor.GetRequest(), _accessToken); await LoadRoomsAsync(); }
                catch (Exception ex) { ShowError(ex); }
            }
        }

        private async Task DeactivateSelectedRoomAsync()
        {
            var selected = SelectedRoom;
            if (selected == null || MessageBox.Show(this, "Deactivate room " + selected.room_number + "?", "Confirm deactivation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { await _service.DeactivateRoomAsync(selected.room_id, _accessToken); await LoadRoomsAsync(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private async Task OpenDetailsAsync()
        {
            var selected = SelectedRoom;
            if (selected == null) return;
            using (var details = new RoomManagement(selected, _service, _accessToken)) details.ShowDialog(this);
            await LoadRoomsAsync();
        }

        private void ShowError(Exception ex)
        {
            var apiError = ex as ApiException;
            MessageBox.Show(this, apiError != null ? apiError.GetDisplayMessage() : ex.Message, "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private async void ucRoom_Load(object sender, EventArgs e)
        {
            if (_service == null) return;
            await LoadRoomsAsync();
        }


        private async void btnAdd_Click(object sender, EventArgs e)
        {
            await AddRoomAsync();
        }

        private async void btnEdit_Click(object sender, EventArgs e)
        {
            await EditSelectedRoomAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await DeactivateSelectedRoomAsync();
        }
    }
}
