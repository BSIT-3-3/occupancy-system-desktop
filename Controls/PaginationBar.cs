using System;
using System.Windows.Forms;

namespace OccupancyMonitor.Controls
{
    public partial class PaginationBar : UserControl
    {
        private int _total;
        private int _current = 1;

        public event EventHandler PageChanged;
        public int CurrentPage => _current;
        public int PageSize => (int)_size.SelectedItem;
        public int TotalItems => _total;
        public int TotalPages => Math.Max(1, (_total + PageSize - 1) / PageSize);

        public PaginationBar() : this(10, 25, 50) { }

        public PaginationBar(params int[] sizes)
        {
            InitializeComponent();
            if (sizes == null || sizes.Length == 0) sizes = new[] { 10, 25, 50 };
            _size.Items.Clear();
            foreach (int size in sizes)
                if (size > 0 && !_size.Items.Contains(size)) _size.Items.Add(size);
            if (_size.Items.Count == 0) _size.Items.Add(10);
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
