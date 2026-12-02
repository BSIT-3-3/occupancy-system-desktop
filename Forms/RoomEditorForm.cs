using System;
using System.Drawing;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    internal sealed partial class RoomEditorForm : Form
    {
        private void btnSave_Click(object sender, EventArgs e) { ValidateAndClose(); }

        public RoomEditorForm()
        {
            InitializeComponent();
        }

        public RoomEditorForm(RoomModel room) : this()
        {
            Text = room == null ? "Add Room" : "Edit Room";
            _isActive.Checked = room == null || room.is_active;
            if (room != null) { _roomNumber.Text = room.room_number; _roomName.Text = room.room_name; }
        }

        private void ValidateAndClose()
        {
            if (string.IsNullOrWhiteSpace(_roomNumber.Text) || string.IsNullOrWhiteSpace(_roomName.Text))
            {
                MessageBox.Show(this, "Room number and room name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        public RoomWriteRequest GetRequest()
        {
            return new RoomWriteRequest { room_number = _roomNumber.Text.Trim(), room_name = _roomName.Text.Trim(), is_active = _isActive.Checked };
        }

    }
}
