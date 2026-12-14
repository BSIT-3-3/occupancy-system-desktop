namespace OccupancyMonitor.Forms
{
    partial class DeviceHistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.FlowLayoutPanel filters;
        private System.Windows.Forms.Label labelFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label labelTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label labelEventType;
        private System.Windows.Forms.ComboBox cboEventType;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView gridHistory;
        private System.Windows.Forms.Panel footer;
        private System.Windows.Forms.Label lblState;
        private OccupancyMonitor.Controls.PaginationBar pager;
        private System.Windows.Forms.Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.header = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDevice = new System.Windows.Forms.Label();
            this.filters = new System.Windows.Forms.FlowLayoutPanel();
            this.labelFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.labelTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.labelEventType = new System.Windows.Forms.Label();
            this.cboEventType = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.gridHistory = new System.Windows.Forms.DataGridView();
            this.footer = new System.Windows.Forms.Panel();
            this.lblState = new System.Windows.Forms.Label();
            this.pager = new OccupancyMonitor.Controls.PaginationBar();
            this.btnClose = new System.Windows.Forms.Button();
            this.layout.SuspendLayout();
            this.header.SuspendLayout();
            this.filters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).BeginInit();
            this.footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // layout
            // 
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.header, 0, 0);
            this.layout.Controls.Add(this.filters, 0, 1);
            this.layout.Controls.Add(this.gridHistory, 0, 2);
            this.layout.Controls.Add(this.footer, 0, 3);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.layout.Size = new System.Drawing.Size(820, 620);
            this.layout.TabIndex = 0;
            // 
            // header
            // 
            this.header.Controls.Add(this.lblTitle);
            this.header.Controls.Add(this.lblDevice);
            this.header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.header.Location = new System.Drawing.Point(21, 17);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(778, 56);
            this.header.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(171, 31);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Room Node History";
            // 
            // lblDevice
            // 
            this.lblDevice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDevice.AutoEllipsis = true;
            this.lblDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblDevice.Location = new System.Drawing.Point(2, 39);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(778, 20);
            this.lblDevice.TabIndex = 1;
            this.lblDevice.Text = "Connectivity transitions for the selected device";
            // 
            // filters
            // 
            this.filters.Controls.Add(this.labelFrom);
            this.filters.Controls.Add(this.dtpFrom);
            this.filters.Controls.Add(this.labelTo);
            this.filters.Controls.Add(this.dtpTo);
            this.filters.Controls.Add(this.labelEventType);
            this.filters.Controls.Add(this.cboEventType);
            this.filters.Controls.Add(this.btnRefresh);
            this.filters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filters.Location = new System.Drawing.Point(21, 79);
            this.filters.Name = "filters";
            this.filters.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.filters.Size = new System.Drawing.Size(778, 58);
            this.filters.TabIndex = 1;
            // 
            // labelFrom
            // 
            this.labelFrom.AutoSize = true;
            this.labelFrom.Location = new System.Drawing.Point(0, 18);
            this.labelFrom.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Size = new System.Drawing.Size(35, 15);
            this.labelFrom.TabIndex = 0;
            this.labelFrom.Text = "From";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Checked = false;
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(40, 13);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Size = new System.Drawing.Size(125, 23);
            this.dtpFrom.TabIndex = 1;
            this.dtpFrom.ValueChanged += new System.EventHandler(this.FiltersChanged);
            // 
            // labelTo
            // 
            this.labelTo.AutoSize = true;
            this.labelTo.Location = new System.Drawing.Point(179, 18);
            this.labelTo.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelTo.Name = "labelTo";
            this.labelTo.Size = new System.Drawing.Size(20, 15);
            this.labelTo.TabIndex = 2;
            this.labelTo.Text = "To";
            // 
            // dtpTo
            // 
            this.dtpTo.Checked = false;
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(204, 13);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Size = new System.Drawing.Size(125, 23);
            this.dtpTo.TabIndex = 3;
            this.dtpTo.ValueChanged += new System.EventHandler(this.FiltersChanged);
            // 
            // labelEventType
            // 
            this.labelEventType.AutoSize = true;
            this.labelEventType.Location = new System.Drawing.Point(343, 18);
            this.labelEventType.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelEventType.Name = "labelEventType";
            this.labelEventType.Size = new System.Drawing.Size(36, 15);
            this.labelEventType.TabIndex = 4;
            this.labelEventType.Text = "Event";
            // 
            // cboEventType
            // 
            this.cboEventType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEventType.Items.AddRange(new object[] {
            "All transitions",
            "Online",
            "Offline"});
            this.cboEventType.Location = new System.Drawing.Point(384, 13);
            this.cboEventType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.cboEventType.Name = "cboEventType";
            this.cboEventType.Size = new System.Drawing.Size(135, 23);
            this.cboEventType.TabIndex = 5;
            this.cboEventType.SelectedIndexChanged += new System.EventHandler(this.FiltersChanged);
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(533, 12);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(85, 29);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // gridHistory
            // 
            this.gridHistory.AllowUserToAddRows = false;
            this.gridHistory.AllowUserToDeleteRows = false;
            this.gridHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridHistory.BackgroundColor = System.Drawing.Color.White;
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.Location = new System.Drawing.Point(21, 143);
            this.gridHistory.MultiSelect = false;
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.ReadOnly = true;
            this.gridHistory.RowHeadersVisible = false;
            this.gridHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridHistory.Size = new System.Drawing.Size(778, 388);
            this.gridHistory.TabIndex = 2;
            // 
            // footer
            // 
            this.footer.Controls.Add(this.lblState);
            this.footer.Controls.Add(this.pager);
            this.footer.Controls.Add(this.btnClose);
            this.footer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footer.Location = new System.Drawing.Point(21, 537);
            this.footer.Name = "footer";
            this.footer.Size = new System.Drawing.Size(778, 66);
            this.footer.TabIndex = 3;
            // 
            // lblState
            // 
            this.lblState.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblState.AutoEllipsis = true;
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblState.Location = new System.Drawing.Point(0, 4);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(778, 20);
            this.lblState.TabIndex = 0;
            this.lblState.Text = "History loads when this dialog opens.";
            // 
            // pager
            // 
            this.pager.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pager.BackColor = System.Drawing.Color.White;
            this.pager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pager.Location = new System.Drawing.Point(0, 29);
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(380, 34);
            this.pager.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnClose.Location = new System.Drawing.Point(673, 29);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(105, 32);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // DeviceHistoryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(820, 620);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(700, 440);
            this.Name = "DeviceHistoryForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Room Node History";
            this.Load += new System.EventHandler(this.DeviceHistoryForm_Load);
            this.layout.ResumeLayout(false);
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.filters.ResumeLayout(false);
            this.filters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHistory)).EndInit();
            this.footer.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
