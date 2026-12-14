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

        public void SetRoom(RoomModel room, DateTimeOffset serverNow,
            TimeSpan heartbeatTimeout)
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
            lblHeartBeat.Visible = true;
            SetConnectivity(room.device, serverNow, heartbeatTimeout);
        }

        private void SetConnectivity(RoomAssignedDeviceModel device,
            DateTimeOffset serverNow, TimeSpan heartbeatTimeout)
        {
            string state = "Unknown";
            if (device != null && string.Equals(device.registration_status,
                "REGISTERED", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(device.current_status, "OFFLINE",
                    StringComparison.OrdinalIgnoreCase)) state = "Offline";
                else if (string.Equals(device.current_status, "ONLINE",
                    StringComparison.OrdinalIgnoreCase))
                {
                    var last = device.last_communication_at;
                    state = !last.HasValue || last.Value > serverNow.AddSeconds(5)
                        ? "Unknown"
                        : serverNow - last.Value > heartbeatTimeout ? "Offline" : "Online";
                }
            }
            lblHeartBeat.Text = "Room Node: " + state;
            lblHeartBeat.ForeColor = state == "Online" ? AppUiPalette.Green
                : state == "Offline" ? AppUiPalette.Red : AppUiPalette.Muted;
            lblHeartBeat.BackColor = state == "Online" ? AppUiPalette.GreenSoft
                : state == "Offline" ? Color.FromArgb(250, 236, 237) : AppUiPalette.Page;
        }

        public void SetConnectivityUnavailable()
        {
            lblHeartBeat.Text = "Room Node: Unknown";
            lblHeartBeat.ForeColor = AppUiPalette.Muted;
            lblHeartBeat.BackColor = AppUiPalette.Page;
        }

        public void ShowMessage(string message)
        {
            RoomTitle = message;
            StatusText = string.Empty;
            picRoom.Visible = false;
            lblStatus.Visible = false;
            lblHeartBeat.Visible = false;
        }

        private void DashboardRoomCard_Load(object sender, EventArgs e)
        {

        }
    }
}
