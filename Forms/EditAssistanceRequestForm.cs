using System;
using System.Windows.Forms;

namespace OccupancyMonitor.Forms
{
    public partial class EditAssistanceRequestForm : Form
    {
        private string _originalNotes;
        public EditAssistanceRequestForm()
        {
            InitializeComponent();
            Text = "Edit Assistance Notes";
            lblTitle.Text = "Edit Assistance Notes";
            FormClosing += EditAssistanceRequestForm_FormClosing;
        }

        public EditAssistanceRequestForm(int requestId, string room, string adminNotes) : this()
        {
            lblRequest.Text = "Request #" + requestId + " · " + (room ?? "Room");
            txtAdminNotes.Text = adminNotes ?? string.Empty;
            _originalNotes = txtAdminNotes.Text;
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

        private void EditAssistanceRequestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK || txtAdminNotes.Text == _originalNotes) return;
            if ((Owner as MainForm)?.IsSessionClosing == true) return;
            if (MessageBox.Show(this, "Discard unsaved note changes?", "Cancel editing",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                e.Cancel = true;
                DialogResult = DialogResult.None;
            }
        }
    }
}
