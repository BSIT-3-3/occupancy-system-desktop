using System;
using System.Windows.Forms;

namespace OccupancyMonitor.Forms
{
    public partial class EditAssistanceRequestForm : Form
    {
        public EditAssistanceRequestForm()
        {
            InitializeComponent();
        }

        public EditAssistanceRequestForm(int requestId, string room, string adminNotes) : this()
        {
            lblRequest.Text = "Request #" + requestId + " · " + (room ?? "Room");
            txtAdminNotes.Text = adminNotes ?? string.Empty;
        }

        public string AdminNotes => string.IsNullOrWhiteSpace(txtAdminNotes.Text) ? null : txtAdminNotes.Text.Trim();

        private void btnSave_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
