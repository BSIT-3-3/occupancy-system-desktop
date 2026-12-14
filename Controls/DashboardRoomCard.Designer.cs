namespace OccupancyMonitor.Controls
{
    partial class DashboardRoomCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picRoom;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picRoom = new System.Windows.Forms.PictureBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblHeartBeat = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).BeginInit();
            this.SuspendLayout();
            // 
            // picRoom
            // 
            this.picRoom.BackColor = System.Drawing.Color.White;
            this.picRoom.Image = global::OccupancyMonitor.Properties.Resources.icons8_home_24;
            this.picRoom.Location = new System.Drawing.Point(8, 8);
            this.picRoom.Name = "picRoom";
            this.picRoom.Size = new System.Drawing.Size(22, 22);
            this.picRoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRoom.TabIndex = 0;
            this.picRoom.TabStop = false;
            // 
            // lblRoom
            // 
            this.lblRoom.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRoom.AutoEllipsis = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.lblRoom.Location = new System.Drawing.Point(36, 5);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Size = new System.Drawing.Size(133, 27);
            this.lblRoom.TabIndex = 1;
            this.lblRoom.Text = "Room";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblStatus.Location = new System.Drawing.Point(16, 40);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.lblStatus.Size = new System.Drawing.Size(55, 19);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "Status";
            // 
            // lblHeartBeat
            // 
            this.lblHeartBeat.AutoSize = false;
            this.lblHeartBeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblHeartBeat.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblHeartBeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblHeartBeat.AccessibleDescription = "Room Node connection based on its last heartbeat";
            this.lblHeartBeat.Location = new System.Drawing.Point(16, 65);
            this.lblHeartBeat.Name = "lblHeartBeat";
            this.lblHeartBeat.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.lblHeartBeat.Size = new System.Drawing.Size(161, 19);
            this.lblHeartBeat.TabIndex = 3;
            this.lblHeartBeat.Text = "Room Node: Unknown";
            this.lblHeartBeat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DashboardRoomCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.lblHeartBeat);
            this.Controls.Add(this.picRoom);
            this.Controls.Add(this.lblRoom);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardRoomCard";
            this.Size = new System.Drawing.Size(193, 92);
            this.Load += new System.EventHandler(this.DashboardRoomCard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblHeartBeat;
    }
}
