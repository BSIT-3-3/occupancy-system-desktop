namespace OccupancyMonitor.Forms
{
    partial class DeviceProvisioningForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox _details;
        private System.Windows.Forms.Label _usbPrompt;
        private System.Windows.Forms.ComboBox _usbPorts;
        private System.Windows.Forms.Label _notice;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private System.Windows.Forms.Button _provision;
        private System.Windows.Forms.Button _resume;
        private System.Windows.Forms.Button _usbInstall;
        private System.Windows.Forms.Button _activate;
        private System.Windows.Forms.Button _cancel;
        private System.Windows.Forms.Button _checkConnection;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this._details = new System.Windows.Forms.TextBox();
            this._usbPrompt = new System.Windows.Forms.Label();
            this._usbPorts = new System.Windows.Forms.ComboBox();
            this._notice = new System.Windows.Forms.Label();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this._provision = new System.Windows.Forms.Button();
            this._resume = new System.Windows.Forms.Button();
            this._usbInstall = new System.Windows.Forms.Button();
            this._activate = new System.Windows.Forms.Button();
            this._cancel = new System.Windows.Forms.Button();
            this._checkConnection = new System.Windows.Forms.Button();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Room Node setup";
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblDescription.Location = new System.Drawing.Point(26, 59);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Follow the steps below to prepare and activate this physical Room Node.";
            // _details
            this._details.BackColor = System.Drawing.Color.White;
            this._details.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._details.Location = new System.Drawing.Point(24, 92);
            this._details.Multiline = true;
            this._details.Name = "_details";
            this._details.ReadOnly = true;
            this._details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._details.Size = new System.Drawing.Size(694, 174);
            this._details.Text = "Room Node setup status appears here.";
            // _usbPrompt
            this._usbPrompt.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this._usbPrompt.Location = new System.Drawing.Point(24, 282);
            this._usbPrompt.Name = "_usbPrompt";
            this._usbPrompt.Size = new System.Drawing.Size(694, 22);
            this._usbPrompt.Text = "Connect your Room Node, then select its USB device:";
            // _usbPorts
            this._usbPorts.DisplayMember = "DisplayName";
            this._usbPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._usbPorts.Location = new System.Drawing.Point(24, 307);
            this._usbPorts.Name = "_usbPorts";
            this._usbPorts.Size = new System.Drawing.Size(694, 25);
            // _notice
            this._notice.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this._notice.Location = new System.Drawing.Point(24, 349);
            this._notice.Name = "_notice";
            this._notice.Size = new System.Drawing.Size(694, 91);
            this._notice.Text = "Loading device setup status...";
            // actions
            this.actions.Controls.Add(this._provision);
            this.actions.Controls.Add(this._resume);
            this.actions.Controls.Add(this._usbInstall);
            this.actions.Controls.Add(this._activate);
            this.actions.Controls.Add(this._cancel);
            this.actions.Controls.Add(this._checkConnection);
            this.actions.Location = new System.Drawing.Point(24, 458);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(694, 88);
            // _provision
            this._provision.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this._provision.FlatAppearance.BorderSize = 0;
            this._provision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._provision.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._provision.ForeColor = System.Drawing.Color.White;
            this._provision.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._provision.Name = "_provision";
            this._provision.Size = new System.Drawing.Size(165, 34);
            this._provision.Text = "Provision Device";
            this._provision.UseVisualStyleBackColor = false;
            // _resume
            this._resume.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._resume.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._resume.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._resume.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._resume.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._resume.Name = "_resume";
            this._resume.Size = new System.Drawing.Size(165, 34);
            this._resume.Text = "Continue Setup";
            this._resume.UseVisualStyleBackColor = false;
            // _usbInstall
            this._usbInstall.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this._usbInstall.FlatAppearance.BorderSize = 0;
            this._usbInstall.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._usbInstall.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._usbInstall.ForeColor = System.Drawing.Color.White;
            this._usbInstall.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._usbInstall.Name = "_usbInstall";
            this._usbInstall.Size = new System.Drawing.Size(165, 34);
            this._usbInstall.Text = "Set Up Device";
            this._usbInstall.UseVisualStyleBackColor = false;
            // _activate
            this._activate.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this._activate.FlatAppearance.BorderSize = 0;
            this._activate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._activate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._activate.ForeColor = System.Drawing.Color.White;
            this._activate.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._activate.Name = "_activate";
            this._activate.Size = new System.Drawing.Size(165, 34);
            this._activate.Text = "Activate";
            this._activate.UseVisualStyleBackColor = false;
            // _cancel
            this._cancel.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._cancel.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._cancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(165, 34);
            this._cancel.Text = "Cancel Setup";
            this._cancel.UseVisualStyleBackColor = false;
            // _checkConnection
            this._checkConnection.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._checkConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._checkConnection.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._checkConnection.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._checkConnection.Margin = new System.Windows.Forms.Padding(0, 0, 8, 7);
            this._checkConnection.Name = "_checkConnection";
            this._checkConnection.Size = new System.Drawing.Size(165, 34);
            this._checkConnection.Text = "Check Connection";
            this._checkConnection.UseVisualStyleBackColor = false;
            // DeviceProvisioningForm
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(742, 562);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this._details);
            this.Controls.Add(this._usbPrompt);
            this.Controls.Add(this._usbPorts);
            this.Controls.Add(this._notice);
            this.Controls.Add(this.actions);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DeviceProvisioningForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Set Up Room Node";
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
