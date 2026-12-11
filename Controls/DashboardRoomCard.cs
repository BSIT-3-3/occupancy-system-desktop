using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Controls
{
    public partial class DashboardRoomCard : UserControl
    {
        public DashboardRoomCard()
        {
            InitializeComponent();
        }

        [Category("Dashboard")]
        public string RoomTitle
        {
            get => lblRoom.Text;
            set => lblRoom.Text = value;
        }

        [Category("Dashboard")]
        public string StatusText
        {
            get => lblStatus.Text;
            set => lblStatus.Text = value;
        }

        [Category("Dashboard")]
        public Color StatusColor
        {
            get => lblStatus.ForeColor;
            set => lblStatus.ForeColor = value;
        }

        [Category("Dashboard")]
        public Color StatusBackground
        {
            get => lblStatus.BackColor;
            set => lblStatus.BackColor = value;
        }

        public void SetRoom(RoomModel room)
        {
            RoomTitle = !string.IsNullOrWhiteSpace(room.room_number)
                ? "Room " + room.room_number
                : room.room_name ?? "Room";
            string state = room.occupancy_status;
            StatusText = string.IsNullOrWhiteSpace(state) ? "Unknown" :
                CultureInfo.CurrentCulture.TextInfo.ToTitleCase(
                    state.Replace('_', ' ').ToLowerInvariant());
            if (string.Equals(state, "AVAILABLE", StringComparison.OrdinalIgnoreCase))
            {
                StatusColor = AppUiPalette.Green;
                StatusBackground = AppUiPalette.GreenSoft;
            }
            else if (string.Equals(state, "OCCUPIED", StringComparison.OrdinalIgnoreCase))
            {
                StatusColor = AppUiPalette.Amber;
                StatusBackground = AppUiPalette.AmberSoft;
            }
            else
            {
                StatusColor = AppUiPalette.Muted;
                StatusBackground = AppUiPalette.Page;
            }
            picRoom.Visible = true;
            lblStatus.Visible = true;
        }

        public void ShowMessage(string message)
        {
            RoomTitle = message;
            StatusText = string.Empty;
            picRoom.Visible = false;
            lblStatus.Visible = false;
        }

        private void DashboardRoomCard_Load(object sender, EventArgs e)
        {

        }
    }
}
