namespace OccupancyMonitor.Forms
{
    partial class uccDeviceManagement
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
            this.txtDeviceId = new Krypton.Toolkit.KryptonTextBox();
            this.cbRoom = new Krypton.Toolkit.KryptonComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this._detailsButton = new System.Windows.Forms.Button();
            this._provisioningButton = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvDevices = new Krypton.Toolkit.KryptonDataGridView();
            this._pager = new OccupancyMonitor.Controls.PaginationBar();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDeviceCode = new Krypton.Toolkit.KryptonTextBox();
            this.txtDeviceName = new Krypton.Toolkit.KryptonTextBox();
            this.cbStatusFilter = new Krypton.Toolkit.KryptonComboBox();
            this.cbStatus = new Krypton.Toolkit.KryptonComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpCreatedAt = new Krypton.Toolkit.KryptonDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.cbRoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevices)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatusFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatus)).BeginInit();
            this.SuspendLayout();
            // 
            // txtDeviceId
            // 
            this.txtDeviceId.Location = new System.Drawing.Point(831, 91);
            this.txtDeviceId.Name = "txtDeviceId";
            this.txtDeviceId.Size = new System.Drawing.Size(165, 23);
            this.txtDeviceId.TabIndex = 23;
            // 
            // cbRoom
            // 
            this.cbRoom.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbRoom.DropDownWidth = 137;
            this.cbRoom.IntegralHeight = false;
            this.cbRoom.Location = new System.Drawing.Point(831, 212);
            this.cbRoom.Name = "cbRoom";
            this.cbRoom.Size = new System.Drawing.Size(165, 23);
            this.cbRoom.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbRoom.StateCommon.ComboBox.Border.Rounding = 2F;
            this.cbRoom.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbRoom.TabIndex = 29;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(752, 254);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 16);
            this.label5.TabIndex = 25;
            this.label5.Text = "Status:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(752, 94);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 13);
            this.label9.TabIndex = 30;
            this.label9.Text = "Device ID:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(42, 70);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(281, 27);
            this.txtSearch.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtSearch.StateCommon.Border.Rounding = 5F;
            this.txtSearch.TabIndex = 24;
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(901, 504);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(132, 36);
            this.btnCancel.TabIndex = 31;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(757, 504);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(132, 36);
            this.btnSave.TabIndex = 32;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(757, 558);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(276, 36);
            this.btnDelete.TabIndex = 28;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // _detailsButton
            this._detailsButton.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._detailsButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this._detailsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._detailsButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._detailsButton.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._detailsButton.Location = new System.Drawing.Point(757, 462);
            this._detailsButton.Name = "_detailsButton";
            this._detailsButton.Size = new System.Drawing.Size(276, 36);
            this._detailsButton.Text = "View Details";
            this._detailsButton.UseVisualStyleBackColor = false;
            // _provisioningButton
            this._provisioningButton.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._provisioningButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this._provisioningButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._provisioningButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._provisioningButton.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._provisioningButton.Location = new System.Drawing.Point(757, 510);
            this._provisioningButton.Name = "_provisioningButton";
            this._provisioningButton.Size = new System.Drawing.Size(276, 36);
            this._provisioningButton.Text = "Set Up Device";
            this._provisioningButton.UseVisualStyleBackColor = false;
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(757, 414);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(276, 36);
            this.btnEdit.TabIndex = 27;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(757, 366);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(276, 36);
            this.btnAdd.TabIndex = 26;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            // 
            // dgvDevices
            // 
            this.dgvDevices.AllowUserToAddRows = false;
            this.dgvDevices.AllowUserToDeleteRows = false;
            this.dgvDevices.AllowUserToResizeColumns = false;
            this.dgvDevices.AllowUserToResizeRows = false;
            this.dgvDevices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDevices.Location = new System.Drawing.Point(22, 112);
            this.dgvDevices.MultiSelect = false;
            this.dgvDevices.Name = "dgvDevices";
            this.dgvDevices.RowHeadersVisible = false;
            this.dgvDevices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDevices.Size = new System.Drawing.Size(672, 437);
            this.dgvDevices.TabIndex = 33;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(754, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(72, 13);
            this.label1.TabIndex = 34;
            this.label1.Text = "Device Code:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(754, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 35;
            this.label2.Text = "Device Name:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(752, 212);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 13);
            this.label3.TabIndex = 36;
            this.label3.Text = "Room:";
            // 
            // txtDeviceCode
            // 
            this.txtDeviceCode.Location = new System.Drawing.Point(832, 133);
            this.txtDeviceCode.Name = "txtDeviceCode";
            this.txtDeviceCode.Size = new System.Drawing.Size(165, 23);
            this.txtDeviceCode.TabIndex = 37;
            // 
            // txtDeviceName
            // 
            this.txtDeviceName.Location = new System.Drawing.Point(832, 171);
            this.txtDeviceName.Name = "txtDeviceName";
            this.txtDeviceName.Size = new System.Drawing.Size(165, 23);
            this.txtDeviceName.TabIndex = 38;
            // 
            // cbStatusFilter
            // 
            this.cbStatusFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatusFilter.DropDownWidth = 137;
            this.cbStatusFilter.IntegralHeight = false;
            this.cbStatusFilter.Location = new System.Drawing.Point(394, 70);
            this.cbStatusFilter.Name = "cbStatusFilter";
            this.cbStatusFilter.Size = new System.Drawing.Size(165, 23);
            this.cbStatusFilter.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbStatusFilter.StateCommon.ComboBox.Border.Rounding = 2F;
            this.cbStatusFilter.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbStatusFilter.TabIndex = 39;
            // 
            // cbStatus
            // 
            this.cbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.DropDownWidth = 137;
            this.cbStatus.IntegralHeight = false;
            this.cbStatus.Location = new System.Drawing.Point(831, 254);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(165, 23);
            this.cbStatus.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbStatus.StateCommon.ComboBox.Border.Rounding = 2F;
            this.cbStatus.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbStatus.TabIndex = 40;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(752, 295);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 16);
            this.label4.TabIndex = 42;
            this.label4.Text = "Register At:";
            // 
            // dtpCreatedAt
            // 
            this.dtpCreatedAt.CustomFormat = "yyyy-MM-dd";
            this.dtpCreatedAt.Enabled = false;
            this.dtpCreatedAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreatedAt.Location = new System.Drawing.Point(832, 295);
            this.dtpCreatedAt.Name = "dtpCreatedAt";
            this.dtpCreatedAt.Size = new System.Drawing.Size(165, 23);
            this.dtpCreatedAt.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.dtpCreatedAt.StateCommon.Border.Rounding = 2F;
            this.dtpCreatedAt.TabIndex = 43;
            // 
            // _pager
            // 
            this._pager.Location = new System.Drawing.Point(22, 555);
            this._pager.Name = "_pager";
            this._pager.Size = new System.Drawing.Size(672, 36);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblPageTitle.Location = new System.Drawing.Point(22, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Text = "Device Management";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblPageDescription.Location = new System.Drawing.Point(24, 44);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Text = "Register and manage Room Node devices.";
            // 
            // uccDeviceManagement
            // 
            // Shared editable styles
            this.dgvDevices.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDevices.AllowUserToAddRows = false;
            this.dgvDevices.AllowUserToDeleteRows = false;
            this.dgvDevices.AllowUserToResizeRows = false;
            this.dgvDevices.AllowUserToOrderColumns = false;
            this.dgvDevices.ReadOnly = true;
            this.dgvDevices.MultiSelect = false;
            this.dgvDevices.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDevices.RowHeadersVisible = false;
            this.dgvDevices.EnableHeadersVisualStyles = false;
            this.dgvDevices.BackgroundColor = System.Drawing.Color.White;
            this.dgvDevices.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDevices.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDevices.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDevices.GridColor = System.Drawing.Color.FromArgb(220, 228, 234);
            this.dgvDevices.ColumnHeadersHeight = 40;
            this.dgvDevices.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDevices.RowTemplate.Height = 38;
            this.dgvDevices.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDevices.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDevices.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDevices.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.dgvDevices.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.dgvDevices.RowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.RowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDevices.RowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.dgvDevices.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDevices.AlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDevices.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDevices.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDevices.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvDevices.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.dgvDevices.StateCommon.Background.Color1 = System.Drawing.Color.White;
            this.dgvDevices.StateCommon.Background.Color2 = System.Drawing.Color.White;
            this.dgvDevices.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDevices.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.dgvDevices.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White;
            this.dgvDevices.StateCommon.HeaderColumn.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvDevices.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvDevices.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(38, 50, 61);
            this.dgvDevices.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(216, 233, 244);
            this.dgvDevices.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.FromArgb(216, 233, 244);
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnEdit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnEdit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(143, 49, 57);
            this.btnDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(119, 40, 47);
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 1;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(225, 233, 239);
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(210, 222, 231);
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.UseVisualStyleBackColor = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.lblPageDescription);
            this.Controls.Add(this._pager);
            this.Controls.Add(this.dtpCreatedAt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbStatus);
            this.Controls.Add(this.cbStatusFilter);
            this.Controls.Add(this.txtDeviceName);
            this.Controls.Add(this.txtDeviceCode);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvDevices);
            this.Controls.Add(this.txtDeviceId);
            this.Controls.Add(this.cbRoom);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this._detailsButton);
            this.Controls.Add(this._provisioningButton);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Name = "uccDeviceManagement";
            this.Size = new System.Drawing.Size(1080, 630);
            this.Load += new System.EventHandler(this.uccDeviceManagement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.cbRoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDevices)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatusFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox txtDeviceId;
        private Krypton.Toolkit.KryptonComboBox cbRoom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private Krypton.Toolkit.KryptonTextBox txtSearch;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button _detailsButton;
        private System.Windows.Forms.Button _provisioningButton;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private Krypton.Toolkit.KryptonDataGridView dgvDevices;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Krypton.Toolkit.KryptonTextBox txtDeviceCode;
        private Krypton.Toolkit.KryptonTextBox txtDeviceName;
        private Krypton.Toolkit.KryptonComboBox cbStatusFilter;
        private Krypton.Toolkit.KryptonComboBox cbStatus;
        private System.Windows.Forms.Label label4;
        private Krypton.Toolkit.KryptonDateTimePicker dtpCreatedAt;
        private OccupancyMonitor.Controls.PaginationBar _pager;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
    }
}
