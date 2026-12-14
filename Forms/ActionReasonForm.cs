using System;
using System.Windows.Forms;

namespace OccupancyMonitor.Forms
{
    internal sealed partial class ActionReasonForm : Form
    {
        private readonly bool _required;

        internal string Reason => txtReason.Text.Trim();

        public ActionReasonForm()
        {
            InitializeComponent();
        }

        internal ActionReasonForm(string title, string description, string actionText,
            bool required, bool destructive) : this()
        {
            Text = title;
            lblTitle.Text = title;
            lblDescription.Text = description;
            lblReason.Text = required ? "Reason (required)" : "Reason (optional)";
            _required = required;
            btnConfirm.Text = actionText;
            btnConfirm.Visible = !destructive;
            btnDestructive.Text = actionText;
            btnDestructive.Visible = destructive;
            AcceptButton = destructive ? btnDestructive : btnConfirm;
        }

        private void Confirm_Click(object sender, EventArgs e)
        {
            if (_required && string.IsNullOrWhiteSpace(txtReason.Text))
            {
                lblFeedback.Text = "Enter a reason before continuing.";
                txtReason.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
