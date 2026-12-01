using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Controls
{
    public sealed class NotificationBellControl : Button
    {
        private int _unreadCount;

        public NotificationBellControl()
        {
            Size = new Size(54, 40);
            BackColor = AppUiPalette.Surface;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            FlatAppearance.MouseOverBackColor = AppUiPalette.AccentSoft;
            Cursor = Cursors.Hand;
            AccessibleName = "Notifications";
            TabStop = true;
        }

        public void SetUnreadCount(int count)
        {
            _unreadCount = count;
            AccessibleDescription = count + " unread notifications";
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.DrawImage(Properties.Resources.bell_bold_duotone, new Rectangle(13, 8, 24, 24));
            if (_unreadCount <= 0) return;

            using (var brush = new SolidBrush(AppUiPalette.Red))
                e.Graphics.FillEllipse(brush, 34, 2, 18, 18);
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawString(_unreadCount > 9 ? "9+" : _unreadCount.ToString(), font, brush,
                    new RectangleF(34, 2, 18, 18), format);
            }
        }
    }

    public sealed class NotificationCenter : UserControl
    {
        private sealed class Preview
        {
            internal string Title;
            internal string Message;
            internal string Time;
            internal bool IsUnread;
        }

        private readonly List<Preview> _items = new List<Preview>
        {
            new Preview { Title = "Assistance requested", Message = "Room 103 requested help", Time = "2 min ago", IsUnread = true },
            new Preview { Title = "Room occupied", Message = "Room 102 status changed", Time = "18 min ago", IsUnread = true },
            new Preview { Title = "Device offline", Message = "Room 105 sensor lost connection", Time = "1 hr ago" }
        };
        private readonly FlowLayoutPanel _list;
        private readonly Label _unreadLabel;

        public event EventHandler UnreadCountChanged;

        public int UnreadCount => _items.Count(item => item.IsUnread);

        public NotificationCenter()
        {
            BackColor = AppUiPalette.Surface;
            Size = new Size(350, 304);
            Padding = new Padding(16);

            var title = new Label
            {
                Text = "Notifications",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = AppUiPalette.Text,
                AutoSize = true,
                Location = new Point(16, 15)
            };
            _unreadLabel = new Label
            {
                AutoSize = true,
                ForeColor = AppUiPalette.Muted,
                Font = new Font("Segoe UI", 9F),
                Location = new Point(17, 45)
            };
            _list = new FlowLayoutPanel
            {
                Location = new Point(12, 75),
                Size = new Size(325, 217),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = AppUiPalette.Surface
            };
            Controls.Add(title);
            Controls.Add(_unreadLabel);
            Controls.Add(_list);
            Render();
            _list.SizeChanged += (sender, args) => ResizeRows();
        }

        private void Render()
        {
            _unreadLabel.Text = UnreadCount == 0 ? "You're all caught up" : UnreadCount + " unread";
            _list.SuspendLayout();
            try
            {
                while (_list.Controls.Count > 0) _list.Controls[0].Dispose();
                foreach (Preview preview in _items)
                {
                    var row = new Panel
                    {
                        Height = 66,
                        Width = Math.Max(200, _list.ClientSize.Width - 8),
                        Margin = new Padding(0, 0, 0, 6),
                        BackColor = preview.IsUnread ? AppUiPalette.AccentSoft : AppUiPalette.Surface,
                        Cursor = Cursors.Hand
                    };
                    var title = new Label
                    {
                        Text = preview.Title,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        ForeColor = AppUiPalette.Text,
                        Location = new Point(10, 7),
                        Size = new Size(205, 20),
                        AutoEllipsis = true
                    };
                    var message = new Label
                    {
                        Text = preview.Message,
                        ForeColor = AppUiPalette.Muted,
                        Font = new Font("Segoe UI", 9F),
                        Location = new Point(10, 30),
                        Size = new Size(280, 20),
                        AutoEllipsis = true
                    };
                    var time = new Label
                    {
                        Text = preview.Time,
                        ForeColor = AppUiPalette.Muted,
                        Font = new Font("Segoe UI", 8F),
                        TextAlign = ContentAlignment.TopRight,
                        Anchor = AnchorStyles.Top | AnchorStyles.Right,
                        Location = new Point(row.Width - 93, 9),
                        Size = new Size(83, 18)
                    };
                    EventHandler read = (sender, args) =>
                    {
                        if (!preview.IsUnread) return;
                        preview.IsUnread = false;
                        row.BackColor = AppUiPalette.Surface;
                        _unreadLabel.Text = UnreadCount == 0 ? "You're all caught up" : UnreadCount + " unread";
                        UnreadCountChanged?.Invoke(this, EventArgs.Empty);
                    };
                    row.Click += read;
                    title.Click += read;
                    message.Click += read;
                    time.Click += read;
                    row.Controls.Add(title);
                    row.Controls.Add(message);
                    row.Controls.Add(time);
                    row.Tag = time;
                    _list.Controls.Add(row);
                }
            }
            finally
            {
                _list.ResumeLayout();
            }
        }

        private void ResizeRows()
        {
            foreach (Panel row in _list.Controls.OfType<Panel>())
            {
                row.Width = Math.Max(200, _list.ClientSize.Width - 8);
                var time = row.Tag as Label;
                if (time != null) time.Left = row.Width - time.Width - 10;
            }
        }
    }
}
