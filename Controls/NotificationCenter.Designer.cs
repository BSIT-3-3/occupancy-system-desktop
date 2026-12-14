namespace OccupancyMonitor.Controls
{
    partial class NotificationCenter
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label _unreadLabel;
        private System.Windows.Forms.Button btnClearAll;
        private System.Windows.Forms.FlowLayoutPanel _list;
        private System.Windows.Forms.Label _emptyLabel;
        private OccupancyMonitor.Controls.NotificationRow _previewRow;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this._unreadLabel = new System.Windows.Forms.Label();
            this.btnClearAll = new System.Windows.Forms.Button();
            this._list = new System.Windows.Forms.FlowLayoutPanel();
            this._emptyLabel = new System.Windows.Forms.Label();
            this._previewRow = new OccupancyMonitor.Controls.NotificationRow();
            this._list.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(122, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Notifications";
            // 
            // _unreadLabel
            // 
            this._unreadLabel.AutoEllipsis = true;
            this._unreadLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._unreadLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._unreadLabel.Location = new System.Drawing.Point(17, 45);
            this._unreadLabel.Name = "_unreadLabel";
            this._unreadLabel.Size = new System.Drawing.Size(316, 20);
            this._unreadLabel.TabIndex = 1;
            this._unreadLabel.Text = "Loading notifications...";
            this._unreadLabel.Click += new System.EventHandler(this._unreadLabel_Click);
            // btnClearAll
            this.btnClearAll.BackColor = System.Drawing.Color.White;
            this.btnClearAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnClearAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearAll.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnClearAll.ForeColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnClearAll.Location = new System.Drawing.Point(245, 15);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(88, 29);
            this.btnClearAll.TabIndex = 2;
            this.btnClearAll.Text = "Clear All";
            this.btnClearAll.UseVisualStyleBackColor = false;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // _list
            // 
            this._list.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._list.AutoScroll = true;
            this._list.BackColor = System.Drawing.Color.White;
            this._list.Controls.Add(this._emptyLabel);
            this._list.Controls.Add(this._previewRow);
            this._list.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._list.Location = new System.Drawing.Point(12, 75);
            this._list.Name = "_list";
            this._list.Size = new System.Drawing.Size(325, 217);
            this._list.TabIndex = 2;
            this._list.WrapContents = false;
            // 
            // _emptyLabel
            // 
            this._emptyLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._emptyLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._emptyLabel.Location = new System.Drawing.Point(10, 8);
            this._emptyLabel.Margin = new System.Windows.Forms.Padding(10, 8, 0, 0);
            this._emptyLabel.Name = "_emptyLabel";
            this._emptyLabel.Size = new System.Drawing.Size(300, 28);
            this._emptyLabel.TabIndex = 0;
            this._emptyLabel.Text = "No notifications yet";
            this._emptyLabel.Visible = false;
            // _previewRow
            this._previewRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 6);
            this._previewRow.Name = "_previewRow";
            this._previewRow.NotificationTitle = "Notification title";
            this._previewRow.NotificationMessage = "Short notification message";
            this._previewRow.Timestamp = "Time";
            this._previewRow.Size = new System.Drawing.Size(317, 66);
            // 
            // NotificationCenter
            // 
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this._unreadLabel);
            this.Controls.Add(this._list);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "NotificationCenter";
            this.Padding = new System.Windows.Forms.Padding(16);
            this.Size = new System.Drawing.Size(350, 304);
            this._list.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
