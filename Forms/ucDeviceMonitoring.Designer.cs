namespace OccupancyMonitor.Forms
{
    partial class ucDeviceMonitoring
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.kryptonPanel1 = new Krypton.Toolkit.KryptonPanel();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.lblOnline = new Krypton.Toolkit.KryptonLabel();
            this.lblOffile = new Krypton.Toolkit.KryptonLabel();
            this.kryptonPanel2 = new Krypton.Toolkit.KryptonPanel();
            this.dgvDeviceMonitoring = new Krypton.Toolkit.KryptonDataGridView();
            this.deviceIdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roomColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.registrationStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.currentStatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lastCommunicationColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._pager = new OccupancyMonitor.Controls.PaginationBar();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.btnViewHistory = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.cbFilterStatus = new Krypton.Toolkit.KryptonComboBox();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).BeginInit();
            this.kryptonPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).BeginInit();
            this.kryptonPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeviceMonitoring)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbFilterStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.kryptonLabel1);
            this.kryptonPanel1.Controls.Add(this.lblOnline);
            this.kryptonPanel1.StateCommon.Color1 = System.Drawing.Color.White;
            this.kryptonPanel1.StateCommon.Color2 = System.Drawing.Color.White;
            this.kryptonPanel1.Location = new System.Drawing.Point(35, 82);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(191, 102);
            this.kryptonPanel1.TabIndex = 0;
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(47, 18);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(86, 20);
            this.kryptonLabel1.TabIndex = 1;
            this.kryptonLabel1.Values.Text = "Device Online";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(50, 18);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(87, 20);
            this.kryptonLabel2.TabIndex = 2;
            this.kryptonLabel2.Values.Text = "Device Offline";
            // 
            // lblOnline
            // 
            this.lblOnline.Location = new System.Drawing.Point(80, 54);
            this.lblOnline.Name = "lblOnline";
            this.lblOnline.Size = new System.Drawing.Size(17, 20);
            this.lblOnline.TabIndex = 3;
            this.lblOnline.Values.Text = "--";
            // 
            // lblOffile
            // 
            this.lblOffile.Location = new System.Drawing.Point(99, 54);
            this.lblOffile.Name = "lblOffile";
            this.lblOffile.Size = new System.Drawing.Size(17, 20);
            this.lblOffile.TabIndex = 4;
            this.lblOffile.Values.Text = "--";
            // 
            // kryptonPanel2
            // 
            this.kryptonPanel2.Controls.Add(this.lblOffile);
            this.kryptonPanel2.Controls.Add(this.kryptonLabel2);
            this.kryptonPanel2.StateCommon.Color1 = System.Drawing.Color.White;
            this.kryptonPanel2.StateCommon.Color2 = System.Drawing.Color.White;
            this.kryptonPanel2.Location = new System.Drawing.Point(266, 82);
            this.kryptonPanel2.Name = "kryptonPanel2";
            this.kryptonPanel2.Size = new System.Drawing.Size(191, 102);
            this.kryptonPanel2.TabIndex = 1;
            // 
            // dgvDeviceMonitoring
            // 
            this.dgvDeviceMonitoring.AutoGenerateColumns = false;
            this.dgvDeviceMonitoring.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.deviceIdColumn, this.deviceNameColumn, this.roomColumn, this.registrationStatusColumn, this.currentStatusColumn, this.lastCommunicationColumn });
            this.dgvDeviceMonitoring.Location = new System.Drawing.Point(35, 238);
            this.dgvDeviceMonitoring.Name = "dgvDeviceMonitoring";
            this.dgvDeviceMonitoring.Size = new System.Drawing.Size(730, 307);
            this.dgvDeviceMonitoring.TabIndex = 2;
            this.deviceIdColumn.Name = "deviceIdColumn";
            this.deviceIdColumn.HeaderText = "Device ID";
            this.deviceIdColumn.DataPropertyName = "DeviceId";
            this.deviceIdColumn.FillWeight = 75F;
            this.deviceNameColumn.Name = "deviceNameColumn";
            this.deviceNameColumn.HeaderText = "Room Node";
            this.deviceNameColumn.DataPropertyName = "DeviceName";
            this.deviceNameColumn.FillWeight = 90F;
            this.roomColumn.Name = "roomColumn";
            this.roomColumn.HeaderText = "Room";
            this.roomColumn.DataPropertyName = "Room";
            this.roomColumn.FillWeight = 70F;
            this.registrationStatusColumn.Name = "registrationStatusColumn";
            this.registrationStatusColumn.HeaderText = "Registration";
            this.registrationStatusColumn.DataPropertyName = "RegistrationStatus";
            this.registrationStatusColumn.FillWeight = 75F;
            this.currentStatusColumn.Name = "currentStatusColumn";
            this.currentStatusColumn.HeaderText = "Connection Status";
            this.currentStatusColumn.DataPropertyName = "CurrentStatus";
            this.currentStatusColumn.FillWeight = 125F;
            this.lastCommunicationColumn.Name = "lastCommunicationColumn";
            this.lastCommunicationColumn.HeaderText = "Last Communication";
            this.lastCommunicationColumn.DataPropertyName = "LastCommunication";
            this.lastCommunicationColumn.FillWeight = 115F;
            // 
            // btnViewHistory
            // 
            this.btnViewHistory.Location = new System.Drawing.Point(815, 404);
            this.btnViewHistory.Name = "btnViewHistory";
            this.btnViewHistory.Size = new System.Drawing.Size(167, 36);
            this.btnViewHistory.TabIndex = 11;
            this.btnViewHistory.Text = "View History";
            this.btnViewHistory.UseVisualStyleBackColor = true;
            this.btnViewHistory.Click += new System.EventHandler(this.btnViewHistory_Click);
            // 
            // btnViewDetails
            // 
            this.btnViewDetails.Location = new System.Drawing.Point(815, 464);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(167, 36);
            this.btnViewDetails.TabIndex = 12;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = true;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // cbFilterStatus
            // 
            this.cbFilterStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterStatus.DropDownWidth = 137;
            this.cbFilterStatus.IntegralHeight = false;
            this.cbFilterStatus.Location = new System.Drawing.Point(427, 201);
            this.cbFilterStatus.Name = "cbFilterStatus";
            this.cbFilterStatus.Size = new System.Drawing.Size(141, 25);
            this.cbFilterStatus.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbFilterStatus.StateCommon.ComboBox.Border.Rounding = 5F;
            this.cbFilterStatus.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbFilterStatus.TabIndex = 15;
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(59, 201);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(281, 27);
            this.txtSearch.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtSearch.StateCommon.Border.Rounding = 5F;
            this.txtSearch.TabIndex = 13;
            // 
            // _pager
            // 
            this._pager.Location = new System.Drawing.Point(35, 552);
            this._pager.Name = "_pager";
            this._pager.Size = new System.Drawing.Size(730, 36);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblPageTitle.Location = new System.Drawing.Point(35, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Text = "Device Monitoring";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblPageDescription.Location = new System.Drawing.Point(37, 44);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Text = "Monitor registered Room Nodes and connection status.";
            // 
            // ucDeviceMonitoring
            // 
            // Shared editable styles
            this.dgvDeviceMonitoring.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeviceMonitoring.AllowUserToAddRows = false;
            this.dgvDeviceMonitoring.AllowUserToDeleteRows = false;
            this.dgvDeviceMonitoring.AllowUserToResizeRows = false;
            this.dgvDeviceMonitoring.AllowUserToOrderColumns = false;
            this.dgvDeviceMonitoring.ReadOnly = true;
            this.dgvDeviceMonitoring.MultiSelect = false;
            this.dgvDeviceMonitoring.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeviceMonitoring.RowHeadersVisible = false;
            this.dgvDeviceMonitoring.EnableHeadersVisualStyles = false;
            this.dgvDeviceMonitoring.BackgroundColor = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDeviceMonitoring.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDeviceMonitoring.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDeviceMonitoring.GridColor = System.Drawing.Color.FromArgb(220, 228, 234);
            this.dgvDeviceMonitoring.ColumnHeadersHeight = 40;
            this.dgvDeviceMonitoring.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDeviceMonitoring.RowTemplate.Height = 38;
            this.dgvDeviceMonitoring.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDeviceMonitoring.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDeviceMonitoring.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.dgvDeviceMonitoring.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.RowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.RowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDeviceMonitoring.RowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.dgvDeviceMonitoring.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDeviceMonitoring.AlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDeviceMonitoring.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDeviceMonitoring.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvDeviceMonitoring.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.dgvDeviceMonitoring.StateCommon.Background.Color1 = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.StateCommon.Background.Color2 = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDeviceMonitoring.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDeviceMonitoring.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White;
            this.dgvDeviceMonitoring.StateCommon.HeaderColumn.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDeviceMonitoring.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDeviceMonitoring.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDeviceMonitoring.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDeviceMonitoring.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.FromArgb(216, 233, 244);
            this.btnViewHistory.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnViewHistory.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnViewHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewHistory.FlatAppearance.BorderSize = 1;
            this.btnViewHistory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnViewHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(225, 233, 239);
            this.btnViewHistory.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(210, 222, 231);
            this.btnViewHistory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewHistory.UseVisualStyleBackColor = false;
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnViewDetails.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnViewDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnViewDetails.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblPageDescription);
            this.Controls.Add(this._pager);
            this.Controls.Add(this.cbFilterStatus);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnViewDetails);
            this.Controls.Add(this.btnViewHistory);
            this.Controls.Add(this.dgvDeviceMonitoring);
            this.Controls.Add(this.kryptonPanel2);
            this.Controls.Add(this.kryptonPanel1);
            this.Name = "ucDeviceMonitoring";
            this.Size = new System.Drawing.Size(1037, 612);
            this.Load += new System.EventHandler(this.ucDeviceMonitoring_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel1)).EndInit();
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPanel2)).EndInit();
            this.kryptonPanel2.ResumeLayout(false);
            this.kryptonPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeviceMonitoring)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbFilterStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonPanel kryptonPanel1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonLabel lblOnline;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private Krypton.Toolkit.KryptonLabel lblOffile;
        private Krypton.Toolkit.KryptonPanel kryptonPanel2;
        private Krypton.Toolkit.KryptonDataGridView dgvDeviceMonitoring;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceIdColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roomColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn registrationStatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn currentStatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lastCommunicationColumn;
        private OccupancyMonitor.Controls.PaginationBar _pager;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Button btnViewHistory;
        private System.Windows.Forms.Button btnViewDetails;
        private Krypton.Toolkit.KryptonComboBox cbFilterStatus;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
    }
}
