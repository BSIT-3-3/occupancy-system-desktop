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
        private System.Windows.Forms.DataGridViewTextBoxColumn colWhen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEventType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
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
            this.colWhen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEventType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            // layout
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.header, 0, 0);
            this.layout.Controls.Add(this.filters, 0, 1);
            this.layout.Controls.Add(this.gridHistory, 0, 2);
            this.layout.Controls.Add(this.footer, 0, 3);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.layout.RowCount = 4;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.layout.Name = "layout";
            // header
            this.header.Controls.Add(this.lblTitle);
            this.header.Controls.Add(this.lblDevice);
            this.header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.header.Name = "header";
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Device History";
            // lblDevice
            this.lblDevice.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblDevice.AutoEllipsis = true;
            this.lblDevice.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblDevice.Location = new System.Drawing.Point(2, 39);
            this.lblDevice.Name = "lblDevice";
            this.lblDevice.Size = new System.Drawing.Size(760, 20);
            this.lblDevice.Text = "Connectivity transitions for the selected device";
            // filters
            this.filters.Controls.Add(this.labelFrom);
            this.filters.Controls.Add(this.dtpFrom);
            this.filters.Controls.Add(this.labelTo);
            this.filters.Controls.Add(this.dtpTo);
            this.filters.Controls.Add(this.labelEventType);
            this.filters.Controls.Add(this.cboEventType);
            this.filters.Controls.Add(this.btnRefresh);
            this.filters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filters.Name = "filters";
            this.filters.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.filters.WrapContents = true;
            // labelFrom
            this.labelFrom.AutoSize = true;
            this.labelFrom.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelFrom.Name = "labelFrom";
            this.labelFrom.Text = "From";
            // dtpFrom
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.ShowCheckBox = true;
            this.dtpFrom.Checked = false;
            this.dtpFrom.Size = new System.Drawing.Size(125, 24);
            this.dtpFrom.ValueChanged += new System.EventHandler(this.FiltersChanged);
            // labelTo
            this.labelTo.AutoSize = true;
            this.labelTo.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelTo.Name = "labelTo";
            this.labelTo.Text = "To";
            // dtpTo
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.ShowCheckBox = true;
            this.dtpTo.Checked = false;
            this.dtpTo.Size = new System.Drawing.Size(125, 24);
            this.dtpTo.ValueChanged += new System.EventHandler(this.FiltersChanged);
            // labelEventType
            this.labelEventType.AutoSize = true;
            this.labelEventType.Margin = new System.Windows.Forms.Padding(0, 8, 5, 0);
            this.labelEventType.Name = "labelEventType";
            this.labelEventType.Text = "Event";
            // cboEventType
            this.cboEventType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEventType.Items.AddRange(new object[] { "All transitions", "Online", "Offline" });
            this.cboEventType.Margin = new System.Windows.Forms.Padding(0, 3, 14, 0);
            this.cboEventType.Name = "cboEventType";
            this.cboEventType.Size = new System.Drawing.Size(135, 24);
            this.cboEventType.SelectedIndexChanged += new System.EventHandler(this.FiltersChanged);
            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(85, 29);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // gridHistory
            this.gridHistory.AllowUserToAddRows = false;
            this.gridHistory.AllowUserToDeleteRows = false;
            this.gridHistory.AutoGenerateColumns = false;
            this.gridHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridHistory.BackgroundColor = System.Drawing.Color.White;
            this.gridHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colWhen, this.colEventType, this.colDescription, this.colResult });
            this.gridHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHistory.MultiSelect = false;
            this.gridHistory.Name = "gridHistory";
            this.gridHistory.ReadOnly = true;
            this.gridHistory.RowHeadersVisible = false;
            this.gridHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            // columns
            this.colWhen.DataPropertyName = "When";
            this.colWhen.HeaderText = "Date and Time";
            this.colWhen.Name = "colWhen";
            this.colWhen.FillWeight = 105F;
            this.colEventType.DataPropertyName = "EventType";
            this.colEventType.HeaderText = "Event Type";
            this.colEventType.Name = "colEventType";
            this.colEventType.FillWeight = 100F;
            this.colDescription.DataPropertyName = "Description";
            this.colDescription.HeaderText = "Description";
            this.colDescription.Name = "colDescription";
            this.colDescription.FillWeight = 180F;
            this.colResult.DataPropertyName = "Result";
            this.colResult.HeaderText = "Status";
            this.colResult.Name = "colResult";
            this.colResult.FillWeight = 65F;
            // footer
            this.footer.Controls.Add(this.lblState);
            this.footer.Controls.Add(this.pager);
            this.footer.Controls.Add(this.btnClose);
            this.footer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footer.Name = "footer";
            // lblState
            this.lblState.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblState.AutoEllipsis = true;
            this.lblState.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblState.Location = new System.Drawing.Point(0, 4);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(730, 20);
            this.lblState.Text = "History loads when this dialog opens.";
            // pager
            this.pager.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.pager.Location = new System.Drawing.Point(0, 28);
            this.pager.Name = "pager";
            this.pager.Size = new System.Drawing.Size(380, 34);
            // btnClose
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnClose.Location = new System.Drawing.Point(674, 28);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(105, 32);
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // DeviceHistoryForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.ClientSize = new System.Drawing.Size(820, 620);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(700, 440);
            this.Name = "DeviceHistoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Device History";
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
