namespace OccupancyMonitor.Forms
{
    partial class EditAssistanceRequestForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRequest;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.TextBox txtAdminNotes;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRequest = new System.Windows.Forms.Label();
            this.lblHelp = new System.Windows.Forms.Label();
            this.txtAdminNotes = new System.Windows.Forms.TextBox();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // layout
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.lblTitle, 0, 0);
            this.layout.Controls.Add(this.lblRequest, 0, 1);
            this.layout.Controls.Add(this.lblHelp, 0, 2);
            this.layout.Controls.Add(this.txtAdminNotes, 0, 3);
            this.layout.Controls.Add(this.actions, 0, 4);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.layout.RowCount = 5;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 43F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.layout.Name = "layout";
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Edit Assistance Request";
            // lblRequest
            this.lblRequest.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequest.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblRequest.Name = "lblRequest";
            this.lblRequest.Text = "Selected request";
            // lblHelp
            this.lblHelp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHelp.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Text = "Admin notes. The device event, room, and original timestamps are read-only.";
            // txtAdminNotes
            this.txtAdminNotes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAdminNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAdminNotes.MaxLength = 2000;
            this.txtAdminNotes.Multiline = true;
            this.txtAdminNotes.Name = "txtAdminNotes";
            this.txtAdminNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // actions
            this.actions.Controls.Add(this.btnSave);
            this.actions.Controls.Add(this.btnCancel);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actions.Name = "actions";
            // btnSave
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(105, 32);
            this.btnSave.Text = "Save Changes";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 32);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // EditAssistanceRequestForm
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 360);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(480, 320);
            this.Name = "EditAssistanceRequestForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Assistance Notes";
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
