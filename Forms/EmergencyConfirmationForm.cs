using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    internal sealed partial class EmergencyConfirmationForm : Form
    {
        public EmergencyConfirmationForm()
        {
            InitializeComponent();
        }

        internal EmergencyConfirmationForm(List<string> roomNames, int offlineCount, string message)
            : this()
        {
            lblRecipientCount.Text = roomNames.Count + " target " +
                (roomNames.Count == 1 ? "room" : "rooms") + ":";
            txtRooms.Text = string.Join(", ", roomNames);
            txtMessage.Text = message;
            lblWarning.Text = offlineCount == 0
                ? "All selected devices currently report online."
                : offlineCount + " selected " + (offlineCount == 1 ? "room has" : "rooms have") +
                  " offline/unknown devices. Delivery may remain pending; this broadcast still targets them.";
            lblWarning.ForeColor = offlineCount == 0 ? AppUiPalette.Muted : AppUiPalette.Amber;
        }
    }
}
