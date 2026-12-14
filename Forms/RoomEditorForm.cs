using System;
using System.Drawing;
using System.Windows.Forms;
using OccupancyMonitor.Models;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    internal sealed partial class RoomEditorForm : Form
    {
        private RoomModel _originalRoom;
        private void btnSave_Click(object sender, EventArgs e) { ValidateAndClose(); }

        public RoomEditorForm()
        {
            InitializeComponent();
            Text = "Add Room";
            lblTitle.Text = Text;
            FormClosing += RoomEditorForm_FormClosing;
        }

        public RoomEditorForm(RoomModel room) : this()
        {
            Text = room == null ? "Add Room" : "Edit Room";
            lblTitle.Text = Text;
            _originalRoom = room;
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
            if (_originalRoom != null && _originalRoom.is_active && !_isActive.Checked &&
                !ConfirmDeactivation(this, _originalRoom)) return;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void RoomEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK) return;
            if ((Owner as MainForm)?.IsSessionClosing == true ||
                (Owner?.Owner as MainForm)?.IsSessionClosing == true) return;
            bool changed = _originalRoom == null
                ? !string.IsNullOrWhiteSpace(_roomNumber.Text) ||
                  !string.IsNullOrWhiteSpace(_roomName.Text) || !_isActive.Checked
                : _roomNumber.Text != _originalRoom.room_number ||
                  _roomName.Text != _originalRoom.room_name ||
                  _isActive.Checked != _originalRoom.is_active;
            if (changed && MessageBox.Show(this, "Discard unsaved room changes?", "Cancel editing",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
                DialogResult = DialogResult.None;
            }
        }

        public RoomWriteRequest GetRequest()
        {
            return new RoomWriteRequest { room_number = _roomNumber.Text.Trim(), room_name = _roomName.Text.Trim(), is_active = _isActive.Checked };
        }

        public static bool ConfirmDeactivation(IWin32Window owner, RoomModel room)
        {
            string message = "Deactivate room " + room.room_number + "?";
            if (room.device != null)
                message += "\n\nIts assigned device (" + room.device.device_id +
                    ") will also be deactivated. Reactivating the room will not reactivate the device.";
            return MessageBox.Show(owner, message, "Confirm deactivation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

    }
}
