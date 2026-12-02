using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Controls
{
    public partial class NotificationRow : UserControl
    {
        public event EventHandler OpenRequested;
        public event EventHandler DeleteRequested;

        public NotificationRow()
        {
            InitializeComponent();
        }

        [Category("Notification")]
        public string NotificationTitle
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        [Category("Notification")]
        public string NotificationMessage
        {
            get => lblMessage.Text;
            set => lblMessage.Text = value;
        }

        [Category("Notification")]
        public string Timestamp
        {
            get => lblTime.Text;
            set => lblTime.Text = value;
        }

        public void SetData(string title, string message, DateTime? createdAt, bool unread)
        {
            NotificationTitle = title;
            NotificationMessage = message ?? string.Empty;
            Timestamp = createdAt.HasValue ? createdAt.Value.ToLocalTime().ToString("MMM d, h:mm tt") : string.Empty;
            BackColor = unread ? AppUiPalette.AccentSoft : AppUiPalette.Surface;
            btnDelete.BackColor = BackColor;
            Cursor = unread ? Cursors.Hand : Cursors.Default;
        }

        private void OpenClicked(object sender, EventArgs e)
        {
            OpenRequested?.Invoke(this, EventArgs.Empty);
        }

        private void DeleteClicked(object sender, EventArgs e)
        {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
