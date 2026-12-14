namespace OccupancyMonitor.Forms
{
    partial class ActionReasonForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnDestructive;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnDestructive = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(390, 35);
            this.lblTitle.Text = "Confirm action";
            // lblDescription
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblDescription.Location = new System.Drawing.Point(26, 60);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(388, 42);
            this.lblDescription.Text = "Review the action before continuing.";
            // lblReason
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblReason.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblReason.Location = new System.Drawing.Point(26, 111);
            this.lblReason.Name = "lblReason";
            this.lblReason.Text = "Reason (optional)";
            // txtReason
            this.txtReason.Location = new System.Drawing.Point(26, 134);
            this.txtReason.MaxLength = 500;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(388, 23);
            // lblFeedback
            this.lblFeedback.ForeColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.lblFeedback.Location = new System.Drawing.Point(26, 165);
            this.lblFeedback.Name = "lblFeedback";
            this.lblFeedback.Size = new System.Drawing.Size(388, 22);
            // btnConfirm
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.Location = new System.Drawing.Point(219, 202);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(93, 34);
            this.btnConfirm.Text = "Confirm";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.Confirm_Click);
            // btnDestructive
            this.btnDestructive.BackColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnDestructive.FlatAppearance.BorderSize = 0;
            this.btnDestructive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDestructive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDestructive.ForeColor = System.Drawing.Color.White;
            this.btnDestructive.Location = new System.Drawing.Point(219, 202);
            this.btnDestructive.Name = "btnDestructive";
            this.btnDestructive.Size = new System.Drawing.Size(93, 34);
            this.btnDestructive.Text = "Delete";
            this.btnDestructive.UseVisualStyleBackColor = false;
            this.btnDestructive.Visible = false;
            this.btnDestructive.Click += new System.EventHandler(this.Confirm_Click);
            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnCancel.Location = new System.Drawing.Point(321, 202);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 34);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // ActionReasonForm
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(440, 256);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.lblFeedback);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnDestructive);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ActionReasonForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Confirm action";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
