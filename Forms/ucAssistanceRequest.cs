using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using OccupancyMonitor.Controls;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public partial class ucAssistanceRequest : UserControl
    {
        private enum RequestStatus { Pending, Acknowledged, Resolved }
        private static readonly Font NormalTabFont = new Font("Segoe UI", 9F);
        private static readonly Font ActiveTabFont = new Font("Segoe UI", 9F, FontStyle.Bold);

        private sealed class SampleRequest
        {
            internal string Id;
            internal string Room;
            internal string DeviceId;
            internal DateTime RequestedAt;
            internal DateTime? AcknowledgedAt;
            internal DateTime? ResolvedAt;
            internal RequestStatus Status;
        }

        private readonly List<SampleRequest> _requests = new List<SampleRequest>();
        private readonly Dictionary<string, Button> _tabs = new Dictionary<string, Button>();
        private Label _pendingCount;
        private Label _acknowledgedCount;
        private Label _resolvedCount;
        private PaginationBar _pager;
        private Label _detailId;
        private Label _detailRoom;
        private Label _detailStatus;
        private Label _detailTime;
        private Label _detailDevice;
        private Label _detailDeviceStatus;
        private FlowLayoutPanel _timeline;
        private DataGridView _grid;
        private TextBox _search;
        private ComboBox _roomFilter;
        private Button _acknowledgeButton;
        private Button _resolveButton;
        private SampleRequest _selected;
        private string _activeTab = "All Requests";
        private bool _searchHint = true;
        private bool _updatingGrid;
        private int _sortColumn = -1;
        private bool _sortAscending = true;

        public ucAssistanceRequest()
        {
            InitializeComponent();
            BackColor = AppUiPalette.Page;
            BuildSampleRequests();
            BuildLayout();
            UpdateSummary();
            ApplyFilters();
        }

        private void BuildSampleRequests()
        {
            DateTime now = DateTime.Now;
            DateTime resolvedToday = DateTime.Today.AddMinutes(
                Math.Max(0, (now - DateTime.Today).TotalMinutes - 30));
            DateTime resolvedEarlier = DateTime.Today.AddMinutes(
                Math.Max(0, (now - DateTime.Today).TotalMinutes - 75));
            _requests.Add(new SampleRequest { Id = "AST-015", Room = "Room 103", DeviceId = "DEV-003", RequestedAt = now.AddMinutes(-8), Status = RequestStatus.Pending });
            _requests.Add(new SampleRequest { Id = "AST-014", Room = "Room 105", DeviceId = "DEV-005", RequestedAt = now.AddMinutes(-24), Status = RequestStatus.Pending });
            _requests.Add(new SampleRequest { Id = "AST-013", Room = "Room 101", DeviceId = "DEV-001", RequestedAt = now.AddMinutes(-50), AcknowledgedAt = now.AddMinutes(-38), Status = RequestStatus.Acknowledged });
            _requests.Add(new SampleRequest { Id = "AST-012", Room = "Room 107", DeviceId = "DEV-007", RequestedAt = resolvedToday.AddMinutes(-55), AcknowledgedAt = resolvedToday.AddMinutes(-35), ResolvedAt = resolvedToday, Status = RequestStatus.Resolved });
            _requests.Add(new SampleRequest { Id = "AST-011", Room = "Room 104", DeviceId = "DEV-004", RequestedAt = resolvedEarlier.AddMinutes(-50), AcknowledgedAt = resolvedEarlier.AddMinutes(-30), ResolvedAt = resolvedEarlier, Status = RequestStatus.Resolved });
            _requests.Add(new SampleRequest { Id = "AST-010", Room = "Room 106", DeviceId = "DEV-006", RequestedAt = resolvedEarlier.AddMinutes(-70), AcknowledgedAt = resolvedEarlier.AddMinutes(-40), ResolvedAt = resolvedEarlier, Status = RequestStatus.Resolved });
            _requests.Add(new SampleRequest { Id = "AST-009", Room = "Room 102", DeviceId = "DEV-002", RequestedAt = resolvedEarlier.AddMinutes(-100), AcknowledgedAt = resolvedEarlier.AddMinutes(-65), ResolvedAt = resolvedEarlier, Status = RequestStatus.Resolved });
            _requests.Add(new SampleRequest { Id = "AST-008", Room = "Room 108", DeviceId = "DEV-008", RequestedAt = resolvedEarlier.AddMinutes(-130), AcknowledgedAt = resolvedEarlier.AddMinutes(-85), ResolvedAt = resolvedEarlier, Status = RequestStatus.Resolved });
        }

        private void BuildLayout()
        {
            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(18, 14, 18, 16),
                BackColor = AppUiPalette.Page
            };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);

            var heading = new Panel { Dock = DockStyle.Fill };
            heading.Controls.Add(new Label
            {
                Text = "Assistance Requests",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = AppUiPalette.Text,
                AutoSize = true,
                Location = new Point(0, 0)
            });
            heading.Controls.Add(new Label
            {
                Text = "Monitor and respond to assistance requests from rooms.  •  Sample data",
                Font = new Font("Segoe UI", 9F),
                ForeColor = AppUiPalette.Muted,
                AutoSize = true,
                Location = new Point(2, 39)
            });
            root.Controls.Add(heading, 0, 0);

            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1, Margin = new Padding(0, 0, 0, 12) };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            cards.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _pendingCount = AddSummaryCard(cards, 0, "Pending", "Awaiting acknowledgment", AppUiPalette.Amber, AppUiPalette.AmberSoft, "◷");
            _acknowledgedCount = AddSummaryCard(cards, 1, "Acknowledged", "Currently attending", AppUiPalette.Accent, AppUiPalette.AccentSoft, "◷");
            _resolvedCount = AddSummaryCard(cards, 2, "Resolved Today", "Completed requests", AppUiPalette.Green, AppUiPalette.GreenSoft, "✓");
            root.Controls.Add(cards, 0, 1);

            var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 63));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            split.Controls.Add(BuildRequestsPanel(), 0, 0);
            split.Controls.Add(BuildDetailsPanel(), 1, 0);
            root.Controls.Add(split, 0, 2);
        }

        private Label AddSummaryCard(TableLayoutPanel parent, int column, string title, string caption, Color color, Color soft, string symbol)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = AppUiPalette.Surface,
                Margin = new Padding(column == 0 ? 0 : 5, 0, column == 2 ? 0 : 5, 0)
            };
            AddSoftBorder(card);
            var icon = new Label
            {
                Text = symbol,
                Font = new Font("Segoe UI Symbol", 17F),
                ForeColor = color,
                BackColor = soft,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(40, 40),
                Location = new Point(14, 13)
            };
            card.Controls.Add(icon);
            card.Controls.Add(new Label { Text = title, Font = new Font("Segoe UI", 9F), ForeColor = AppUiPalette.Muted, AutoSize = true, Location = new Point(64, 9) });
            var count = new Label { Text = "0", Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = color, AutoSize = true, Location = new Point(63, 22) };
            card.Controls.Add(count);
            card.Controls.Add(new Label { Text = caption, Font = new Font("Segoe UI", 8F), ForeColor = AppUiPalette.Muted, AutoSize = true, Location = new Point(64, 51) });
            parent.Controls.Add(card, column, 0);
            return count;
        }

        private Control BuildRequestsPanel()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = AppUiPalette.Surface,
                Margin = new Padding(0, 0, 10, 0)
            };
            AddSoftBorder(panel);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            var tabs = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(8, 5, 0, 0), Margin = Padding.Empty };
            foreach (string name in new[] { "All Requests", "Pending", "Acknowledged", "Resolved" })
            {
                var button = new Button
                {
                    Text = name,
                    Tag = name,
                    Width = name == "All Requests" ? 112 : name == "Acknowledged" ? 120 : 93,
                    Height = 32,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 8, 0)
                };
                button.FlatAppearance.BorderSize = 0;
                button.Click += (sender, args) => { _activeTab = (string)button.Tag; UpdateTabs(); ApplyFilters(true); };
                button.Paint += (sender, args) =>
                {
                    if (_activeTab == (string)button.Tag)
                    {
                        using (var brush = new SolidBrush(AppUiPalette.Accent))
                            args.Graphics.FillRectangle(brush, 0, button.Height - 3, button.Width, 3);
                    }
                };
                _tabs.Add(name, button);
                tabs.Controls.Add(button);
            }
            panel.Controls.Add(tabs, 0, 0);
            UpdateTabs();

            var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(8, 5, 8, 6), Margin = Padding.Empty };
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
            filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _search = new TextBox
            {
                Dock = DockStyle.Fill,
                Text = "Search room or request ID...",
                ForeColor = AppUiPalette.Muted,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 0, 8, 0),
                BorderStyle = BorderStyle.FixedSingle
            };
            _search.GotFocus += (sender, args) =>
            {
                if (!_searchHint) return;
                _searchHint = false;
                _search.Clear();
                _search.ForeColor = AppUiPalette.Text;
            };
            _search.LostFocus += (sender, args) =>
            {
                if (_search.TextLength > 0) return;
                _searchHint = true;
                _search.Text = "Search room or request ID...";
                _search.ForeColor = AppUiPalette.Muted;
            };
            _search.TextChanged += (sender, args) => { if (!_searchHint) ApplyFilters(true); };
            filters.Controls.Add(_search, 0, 0);
            _roomFilter = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F),
                Margin = Padding.Empty
            };
            _roomFilter.Items.Add("All rooms");
            foreach (string room in _requests.Select(item => item.Room).Distinct().OrderBy(room => room)) _roomFilter.Items.Add(room);
            _roomFilter.SelectedIndex = 0;
            _roomFilter.SelectedIndexChanged += (sender, args) => ApplyFilters(true);
            filters.Controls.Add(_roomFilter, 1, 0);
            panel.Controls.Add(filters, 0, 1);

            _grid = new DataGridView { Dock = DockStyle.Fill, Margin = Padding.Empty, AutoGenerateColumns = false };
            AppDataGridViewStyle.Apply(_grid);
            _grid.RowTemplate.Height = 48;
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Request / Room", FillWeight = 38 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Time", FillWeight = 20 });
            _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Status", FillWeight = 24 });
            _grid.Columns.Add(new DataGridViewLinkColumn { HeaderText = "Action", Text = "View", UseColumnTextForLinkValue = true, FillWeight = 18, LinkColor = AppUiPalette.Accent, ActiveLinkColor = AppUiPalette.Accent });
            for (int index = 0; index < 3; index++)
                _grid.Columns[index].SortMode = DataGridViewColumnSortMode.Programmatic;
            _grid.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
            _grid.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.ColumnHeaderMouseClick += (sender, args) =>
            {
                if (args.ColumnIndex < 0 || args.ColumnIndex > 2) return;
                _sortAscending = _sortColumn != args.ColumnIndex || !_sortAscending;
                _sortColumn = args.ColumnIndex;
                ApplyFilters(true);
            };
            _grid.CellClick += (sender, args) =>
            {
                if (args.RowIndex < 0) return;
                _selected = _grid.Rows[args.RowIndex].Tag as SampleRequest;
                UpdateDetails();
            };
            _grid.SelectionChanged += (sender, args) =>
            {
                if (_updatingGrid || _grid.CurrentRow == null) return;
                _selected = _grid.CurrentRow.Tag as SampleRequest;
                UpdateDetails();
            };
            panel.Controls.Add(_grid, 0, 2);

            _pager = new PaginationBar(5, 10, 25) { Dock = DockStyle.Fill, Margin = Padding.Empty };
            _pager.PageChanged += (sender, args) => ApplyFilters();
            panel.Controls.Add(_pager, 0, 3);
            return panel;
        }

        private Control BuildDetailsPanel()
        {
            var details = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 7,
                BackColor = AppUiPalette.Surface,
                Padding = new Padding(12, 10, 12, 10),
                Margin = Padding.Empty
            };
            AddSoftBorder(details);
            details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 27));
            details.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
            details.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

            var header = new Panel { Dock = DockStyle.Fill };
            header.Controls.Add(new Label { Text = "REQUEST DETAILS", ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 9F, FontStyle.Bold), AutoSize = true, Location = new Point(0, 1) });
            _detailId = new Label { ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 9F), TextAlign = ContentAlignment.MiddleRight, Dock = DockStyle.Right, Width = 105 };
            header.Controls.Add(_detailId);
            details.Controls.Add(header, 0, 0);

            var callout = new Panel { Dock = DockStyle.Fill, BackColor = AppUiPalette.AmberSoft, Margin = new Padding(0, 0, 0, 5) };
            callout.Controls.Add(new PictureBox { Image = Properties.Resources.icons8_notification_50, SizeMode = PictureBoxSizeMode.Zoom, BackColor = AppUiPalette.AmberSoft, Size = new Size(27, 29), Location = new Point(10, 13) });
            _detailRoom = new Label { Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = AppUiPalette.Text, AutoSize = true, Location = new Point(47, 8) };
            _detailStatus = new Label { Font = new Font("Segoe UI", 8F), ForeColor = AppUiPalette.Amber, AutoSize = true, Location = new Point(48, 30) };
            callout.Controls.Add(_detailRoom);
            callout.Controls.Add(_detailStatus);
            details.Controls.Add(callout, 0, 1);

            var facts = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Margin = Padding.Empty };
            facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            facts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 3; i++) facts.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            AddFact(facts, 0, "Requested at", out _detailTime);
            AddFact(facts, 1, "Device ID", out _detailDevice);
            AddFact(facts, 2, "Device status", out _detailDeviceStatus);
            details.Controls.Add(facts, 0, 2);
            details.Controls.Add(new Label { Text = "Activity timeline", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = AppUiPalette.Text, TextAlign = ContentAlignment.BottomLeft }, 0, 3);
            _timeline = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Margin = new Padding(0, 4, 0, 6) };
            details.Controls.Add(_timeline, 0, 4);

            _acknowledgeButton = new Button { Text = "Acknowledge Request", Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 4) };
            AppButtonStyle.Apply(_acknowledgeButton, AppButtonType.Primary);
            _acknowledgeButton.Click += (sender, args) => ChangeSelectedStatus(RequestStatus.Acknowledged);
            details.Controls.Add(_acknowledgeButton, 0, 5);
            _resolveButton = new Button { Text = "Mark as Resolved", Dock = DockStyle.Fill, Margin = Padding.Empty };
            AppButtonStyle.Apply(_resolveButton, AppButtonType.Secondary);
            _resolveButton.Click += (sender, args) => ChangeSelectedStatus(RequestStatus.Resolved);
            details.Controls.Add(_resolveButton, 0, 6);
            return details;
        }

        private static void AddFact(TableLayoutPanel facts, int row, string name, out Label value)
        {
            facts.Controls.Add(new Label { Text = name, Dock = DockStyle.Fill, ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 8F), TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            value = new Label { Dock = DockStyle.Fill, ForeColor = AppUiPalette.Text, Font = new Font("Segoe UI", 8F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleRight };
            facts.Controls.Add(value, 1, row);
        }

        private void UpdateSummary()
        {
            int pending = _requests.Count(item => item.Status == RequestStatus.Pending);
            _pendingCount.Text = pending.ToString();
            _acknowledgedCount.Text = _requests.Count(item => item.Status == RequestStatus.Acknowledged).ToString();
            _resolvedCount.Text = _requests.Count(item => item.ResolvedAt.HasValue && item.ResolvedAt.Value.Date == DateTime.Today).ToString();
            _tabs["Pending"].Text = "Pending (" + pending + ")";
        }

        private void UpdateTabs()
        {
            foreach (KeyValuePair<string, Button> entry in _tabs)
            {
                bool selected = entry.Key == _activeTab;
                entry.Value.ForeColor = selected ? AppUiPalette.Accent : AppUiPalette.Muted;
                entry.Value.BackColor = AppUiPalette.Surface;
                entry.Value.Font = selected ? ActiveTabFont : NormalTabFont;
                entry.Value.Invalidate();
            }
        }

        private void ApplyFilters(bool resetPage = false)
        {
            if (_grid == null) return;
            string query = _searchHint || _search == null ? string.Empty : _search.Text.Trim();
            string room = _roomFilter == null || _roomFilter.SelectedIndex <= 0 ? null : _roomFilter.SelectedItem as string;
            IEnumerable<SampleRequest> filtered = _requests.Where(item =>
                (_activeTab == "All Requests" || item.Status.ToString() == _activeTab) &&
                (room == null || item.Room == room) &&
                (query.Length == 0 || item.Room.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 item.Id.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0));

            SampleRequest[] visible = SortRequests(filtered);
            _pager.SetTotalItems(visible.Length, resetPage);
            SampleRequest[] page = visible
                .Skip((_pager.CurrentPage - 1) * _pager.PageSize)
                .Take(_pager.PageSize)
                .ToArray();
            string previousId = _selected == null ? null : _selected.Id;
            _updatingGrid = true;
            _grid.Rows.Clear();
            foreach (SampleRequest item in page)
            {
                int index = _grid.Rows.Add(item.Room + "\n#" + item.Id, item.RequestedAt.ToString("h:mm tt"), item.Status.ToString(), "View");
                _grid.Rows[index].Tag = item;
                var statusCell = _grid.Rows[index].Cells[2];
                statusCell.Style.ForeColor = StatusColor(item.Status);
                statusCell.Style.BackColor = StatusBackground(item.Status);
            }
            _grid.ClearSelection();
            SampleRequest next = page.FirstOrDefault(item => item.Id == previousId) ?? page.FirstOrDefault();
            _selected = next;
            if (next != null)
            {
                DataGridViewRow row = _grid.Rows.Cast<DataGridViewRow>().First(item => ReferenceEquals(item.Tag, next));
                row.Selected = true;
                _grid.CurrentCell = row.Cells[0];
            }
            _updatingGrid = false;
            for (int index = 0; index < 3; index++)
                _grid.Columns[index].HeaderCell.SortGlyphDirection = index == _sortColumn
                    ? (_sortAscending ? SortOrder.Ascending : SortOrder.Descending)
                    : SortOrder.None;
            UpdateDetails();
        }

        private SampleRequest[] SortRequests(IEnumerable<SampleRequest> requests)
        {
            switch (_sortColumn)
            {
                case 0:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.Room, StringComparer.OrdinalIgnoreCase)
                        : requests.OrderByDescending(item => item.Room, StringComparer.OrdinalIgnoreCase))
                        .ThenBy(item => item.Id).ToArray();
                case 1:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.RequestedAt)
                        : requests.OrderByDescending(item => item.RequestedAt))
                        .ThenBy(item => item.Id).ToArray();
                case 2:
                    return (_sortAscending
                        ? requests.OrderBy(item => item.Status.ToString())
                        : requests.OrderByDescending(item => item.Status.ToString()))
                        .ThenByDescending(item => item.RequestedAt).ToArray();
                default:
                    return requests.OrderByDescending(item => item.RequestedAt).ToArray();
            }
        }

        private void UpdateDetails()
        {
            SampleRequest item = _selected;
            _detailId.Text = item == null ? string.Empty : "#" + item.Id;
            _detailRoom.Text = item == null ? "Select a request" : item.Room;
            _detailStatus.Text = item == null ? string.Empty : item.Status == RequestStatus.Pending ? "Awaiting acknowledgment" : item.Status.ToString();
            _detailTime.Text = item == null ? "—" : item.RequestedAt.ToString("h:mm tt");
            _detailDevice.Text = item == null ? "—" : item.DeviceId;
            _detailDeviceStatus.Text = item == null ? "—" : "Online (sample)";
            _detailDeviceStatus.ForeColor = item == null ? AppUiPalette.Muted : AppUiPalette.Green;
            _acknowledgeButton.Enabled = item != null && item.Status == RequestStatus.Pending;
            _resolveButton.Enabled = item != null && item.Status == RequestStatus.Acknowledged;
            _timeline.SuspendLayout();
            while (_timeline.Controls.Count > 0) _timeline.Controls[0].Dispose();
            if (item != null)
            {
                AddTimelineEvent("Assistance button pressed", item.RequestedAt, AppUiPalette.Amber);
                if (item.AcknowledgedAt.HasValue) AddTimelineEvent("Request acknowledged", item.AcknowledgedAt.Value, AppUiPalette.Accent);
                if (item.ResolvedAt.HasValue) AddTimelineEvent("Request resolved", item.ResolvedAt.Value, AppUiPalette.Green);
            }
            _timeline.ResumeLayout();
        }

        private void AddTimelineEvent(string description, DateTime time, Color color)
        {
            var row = new Panel { Height = 31, Width = Math.Max(220, _timeline.ClientSize.Width - 8), Margin = Padding.Empty };
            row.Controls.Add(new Label { Text = "●", ForeColor = color, Font = new Font("Segoe UI", 9F), Location = new Point(1, 1), Size = new Size(17, 20) });
            row.Controls.Add(new Label { Text = description, ForeColor = AppUiPalette.Text, Font = new Font("Segoe UI", 8F), Location = new Point(19, 0), Size = new Size(row.Width - 19, 17), AutoEllipsis = true });
            row.Controls.Add(new Label { Text = time.ToString("h:mm tt") + " · " + _selected.Room, ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 7.5F), Location = new Point(19, 16), Size = new Size(row.Width - 19, 15) });
            _timeline.Controls.Add(row);
        }

        private void ChangeSelectedStatus(RequestStatus status)
        {
            if (_selected == null || _selected.Status == RequestStatus.Resolved) return;
            if (status == RequestStatus.Acknowledged && _selected.Status != RequestStatus.Pending) return;
            if (status == RequestStatus.Resolved && _selected.Status != RequestStatus.Acknowledged) return;
            DateTime now = DateTime.Now;
            if (status == RequestStatus.Acknowledged) _selected.AcknowledgedAt = now;
            if (status == RequestStatus.Resolved) _selected.ResolvedAt = now;
            _selected.Status = status;
            UpdateSummary();
            ApplyFilters();
        }

        private static Color StatusColor(RequestStatus status)
        {
            return status == RequestStatus.Pending ? AppUiPalette.Amber :
                status == RequestStatus.Acknowledged ? AppUiPalette.Accent : AppUiPalette.Green;
        }

        private static Color StatusBackground(RequestStatus status)
        {
            return status == RequestStatus.Pending ? AppUiPalette.AmberSoft :
                status == RequestStatus.Acknowledged ? AppUiPalette.AccentSoft : AppUiPalette.GreenSoft;
        }

        private static void AddSoftBorder(Control control)
        {
            control.Paint += (sender, args) =>
                ControlPaint.DrawBorder(args.Graphics, control.ClientRectangle, AppUiPalette.Border, ButtonBorderStyle.Solid);
        }
    }
}
