using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using OccupancyMonitor.Models;
using OccupancyMonitor.Services;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Forms
{
    public partial class RoomManagement : Form
    {
        private RoomModel _room;
        private readonly RoomService _service;

        public RoomManagement()
        {
            InitializeComponent();
            Text = "Room Details";
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
        }

        public RoomManagement(RoomModel room, RoomService service) : this()
        {
            _room = room;
            _service = service;
            BindRoom();
        }

        private void BindRoom()
        {
            label3.Text = _room.room_number + " - " + _room.room_name;
            label5.Text = label3.Text;
            label4.Text = _room.device == null ? "No device assigned" :
                (string.IsNullOrWhiteSpace(_room.device.device_name)
                    ? _room.device.device_id
                    : _room.device.device_name + " (" + _room.device.device_id + ")");
            label13.Text = _room.is_active ? "Active" : "Inactive";
            label14.Text = _room.occupancy_status ?? "Unknown";
            label15.Text = _room.last_occupancy_update.HasValue
                ? _room.last_occupancy_update.Value.ToLocalTime().ToString("g", CultureInfo.CurrentCulture)
                : "Unavailable";
            label18.Text = _room.device == null ? "No device assigned" :
                (_room.device.registration_status ?? "Unknown");
            label26.Text = _room.device == null ? "No device assigned" :
                (_room.device.current_status ?? "Unknown");
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void btnEditRoom_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EditRoomAsync();
        }

        private async void EditRoomAsync()
        {
            if (btnEditRoom.Enabled == false) return;
            using (var editor = new RoomEditorForm(_room))
            {
                if (editor.ShowDialog(this) != DialogResult.OK) return;
                var request = editor.GetRequest();
                btnEditRoom.Enabled = false;
                try
                {
                    await _service.UpdateRoomAsync(_room.room_id, request, null);
                    _room = await _service.GetRoomAsync(_room.room_id, null);
                    if (IsDisposed || Disposing || _room == null) return;
                    BindRoom();
                }
                catch (Exception ex)
                {
                    if (ex is AuthenticationSessionEndedException || IsDisposed || Disposing) return;
                    var apiError = ex as ApiException;
                    MessageBox.Show(this, apiError != null ? apiError.GetDisplayMessage() : ex.Message,
                        "Room Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    if (!IsDisposed && !Disposing) btnEditRoom.Enabled = true;
                }
            }
        }
    }
}
