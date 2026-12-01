using System;
using System.Drawing;
using System.Windows.Forms;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Controls
{
    public sealed class PaginationBar : UserControl
    {
        private readonly Label _range;
        private readonly Label _page;
        private readonly ComboBox _size;
        private readonly Button _previous;
        private readonly Button _next;
        private int _total;
        private int _current = 1;

        public event EventHandler PageChanged;
        public int CurrentPage => _current;
        public int PageSize => (int)_size.SelectedItem;
        public int TotalItems => _total;
        public int TotalPages => Math.Max(1, (_total + PageSize - 1) / PageSize);

        public PaginationBar(params int[] sizes)
        {
            if (sizes == null || sizes.Length == 0) sizes = new[] { 10, 25, 50 };
            Height = 36;
            BackColor = AppUiPalette.Surface;
            _range = new Label
            {
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8F), ForeColor = AppUiPalette.Muted,
                Padding = new Padding(8, 0, 0, 0)
            };
            Controls.Add(_range);

            var nav = new FlowLayoutPanel
            {
                Dock = DockStyle.Right, Width = 322, Height = 36,
                WrapContents = false, FlowDirection = FlowDirection.LeftToRight,
                BackColor = AppUiPalette.Surface, Padding = new Padding(0, 3, 0, 0)
            };
            Controls.Add(nav);
            nav.Controls.Add(new Label
            {
                Text = "Rows", Width = 34, Height = 28,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppUiPalette.Muted, Font = new Font("Segoe UI", 8F)
            });
            _size = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList, Width = 53,
                Font = new Font("Segoe UI", 8F), Margin = new Padding(0, 2, 8, 0),
                AccessibleName = "Rows per page"
            };
            foreach (int size in sizes)
                if (size > 0 && !_size.Items.Contains(size)) _size.Items.Add(size);
            if (_size.Items.Count == 0) _size.Items.Add(10);
            nav.Controls.Add(_size);
            _previous = new Button { Text = "Previous", Size = new Size(72, 27), Margin = new Padding(0, 1, 4, 0) };
            _next = new Button { Text = "Next", Size = new Size(58, 27), Margin = new Padding(4, 1, 0, 0) };
            AppButtonStyle.Apply(_previous, AppButtonType.Secondary);
            AppButtonStyle.Apply(_next, AppButtonType.Secondary);
            _page = new Label
            {
                Width = 77, Height = 28, TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = AppUiPalette.Text, Font = new Font("Segoe UI", 8F)
            };
            nav.Controls.Add(_previous);
            nav.Controls.Add(_page);
            nav.Controls.Add(_next);
            _size.SelectedIndex = 0;
            _size.SelectedIndexChanged += (sender, args) =>
            {
                _current = 1;
                UpdateDisplay();
                PageChanged?.Invoke(this, EventArgs.Empty);
            };
            _previous.Click += (sender, args) => GoToPage(_current - 1);
            _next.Click += (sender, args) => GoToPage(_current + 1);
            UpdateDisplay();
        }

        public void SetTotalItems(int total, bool resetPage = false)
        {
            _total = Math.Max(0, total);
            if (resetPage) _current = 1;
            _current = Math.Min(_current, TotalPages);
            UpdateDisplay();
        }

        public void ShowItemAt(int index)
        {
            if (index < 0 || index >= _total) return;
            _current = index / PageSize + 1;
            UpdateDisplay();
        }

        public void AttachBelow(DataGridView grid)
        {
            if (grid == null || grid.Parent == null)
                throw new ArgumentException("The grid must have a parent before pagination is attached.", nameof(grid));
            Control parent = grid.Parent;
            parent.Controls.Add(this);
            parent.Resize += (sender, args) => PositionBelow(grid);
            PositionBelow(grid);
            BringToFront();
        }

        private void PositionBelow(DataGridView grid)
        {
            int top = Math.Max(grid.Top + 160, grid.Parent.ClientSize.Height - Height - 10);
            Location = new Point(grid.Left, top);
            Width = grid.Width;
            grid.Height = Math.Max(150, top - grid.Top - 5);
        }

        private void GoToPage(int page)
        {
            int next = Math.Max(1, Math.Min(page, TotalPages));
            if (next == _current) return;
            _current = next;
            UpdateDisplay();
            PageChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateDisplay()
        {
            int start = _total == 0 ? 0 : (_current - 1) * PageSize + 1;
            int end = Math.Min(_total, _current * PageSize);
            _range.Text = _total == 0 ? "No records" : string.Format("Showing {0}–{1} of {2}", start, end, _total);
            _page.Text = string.Format("Page {0} of {1}", _current, TotalPages);
            _previous.Enabled = _current > 1;
            _next.Enabled = _current < TotalPages;
        }
    }
}
