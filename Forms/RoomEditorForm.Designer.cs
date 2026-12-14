namespace OccupancyMonitor.Forms
{
    partial class RoomEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblRoomNumber;
        private System.Windows.Forms.Label lblRoomName;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox _roomNumber;
        private System.Windows.Forms.TextBox _roomName;
        private System.Windows.Forms.CheckBox _isActive;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblRoomNumber = new System.Windows.Forms.Label();
            this.lblRoomName = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this._roomNumber = new System.Windows.Forms.TextBox();
            this._roomName = new System.Windows.Forms.TextBox();
            this._isActive = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Room information";
            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblDescription.Location = new System.Drawing.Point(26, 58);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Text = "Enter the room details used throughout the system.";
            // 
            // lblRoomNumber
            // 
            this.lblRoomNumber.AutoSize = true;
            this.lblRoomNumber.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblRoomNumber.Location = new System.Drawing.Point(26, 109);
            this.lblRoomNumber.Name = "lblRoomNumber";
            this.lblRoomNumber.Text = "Room number";
            // 
            // lblRoomName
            // 
            this.lblRoomName.AutoSize = true;
            this.lblRoomName.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblRoomName.Location = new System.Drawing.Point(26, 153);
            this.lblRoomName.Name = "lblRoomName";
            this.lblRoomName.Text = "Room name";
            // 
            // _roomNumber
            // 
            this._roomNumber.Location = new System.Drawing.Point(145, 104);
            this._roomNumber.MaxLength = 50;
            this._roomNumber.Name = "_roomNumber";
            this._roomNumber.Size = new System.Drawing.Size(215, 24);
            // 
            // _roomName
            // 
            this._roomName.Location = new System.Drawing.Point(145, 148);
            this._roomName.MaxLength = 50;
            this._roomName.Name = "_roomName";
            this._roomName.Size = new System.Drawing.Size(215, 24);
            // 
            // _isActive
            // 
            this._isActive.AutoSize = true;
            this._isActive.Checked = true;
            this._isActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this._isActive.Location = new System.Drawing.Point(145, 190);
            this._isActive.Name = "_isActive";
            this._isActive.Text = "Active";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(180, 239);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 32);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnCancel.Location = new System.Drawing.Point(275, 239);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 32);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // RoomEditorForm
            // 
            this.AcceptButton = this.btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(390, 292);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblRoomNumber);
            this.Controls.Add(this.lblRoomName);
            this.Controls.Add(this._roomNumber);
            this.Controls.Add(this._roomName);
            this.Controls.Add(this._isActive);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RoomEditorForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Room information";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
