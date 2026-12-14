using System.Windows.Forms;
using Krypton.Toolkit;

namespace OccupancyMonitor.Forms
{
    partial class ucRoom
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private KryptonDataGridView kdgvRooms;

        private KryptonComboBox cbStatusFilter;
        private Label label1;
        private KryptonTextBox txtSearch;
        private KryptonDateTimePicker dtpCreatedAt;
        private KryptonComboBox cbStatus;
        private Label label7;
        private Label label5;
        private GroupBox groupBox1;
        private Button btnCancel;
        private Button btnSave;
        private KryptonTextBox txtRoomName;
        private KryptonTextBox txtRoomID;
        private Button btnDelete;
        private Button btnPermanentlyDelete;
        private Button btnEdit;
        private Button btnAdd;
        private Label label9;
        private Label label10;
        private Label lblPageTitle;
        private Label lblPageDescription;
        private OccupancyMonitor.Controls.PaginationBar _pager;

        private void InitializeComponent()
        {
            this.kdgvRooms = new Krypton.Toolkit.KryptonDataGridView();
            this.cbStatusFilter = new Krypton.Toolkit.KryptonComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSearch = new Krypton.Toolkit.KryptonTextBox();
            this.dtpCreatedAt = new Krypton.Toolkit.KryptonDateTimePicker();
            this.cbStatus = new Krypton.Toolkit.KryptonComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtRoomName = new Krypton.Toolkit.KryptonTextBox();
            this.txtRoomID = new Krypton.Toolkit.KryptonTextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPermanentlyDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this._pager = new OccupancyMonitor.Controls.PaginationBar();
            ((System.ComponentModel.ISupportInitialize)(this.kdgvRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatusFilter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatus)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // kdgvRooms
            // 
            this.kdgvRooms.AllowUserToAddRows = false;
            this.kdgvRooms.AllowUserToDeleteRows = false;
            this.kdgvRooms.AllowUserToResizeColumns = false;
            this.kdgvRooms.AllowUserToResizeRows = false;
            this.kdgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.kdgvRooms.Location = new System.Drawing.Point(14, 116);
            this.kdgvRooms.MultiSelect = false;
            this.kdgvRooms.Name = "kdgvRooms";
            this.kdgvRooms.RowHeadersVisible = false;
            this.kdgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.kdgvRooms.Size = new System.Drawing.Size(694, 432);
            this.kdgvRooms.TabIndex = 0;
            // 
            // cbStatusFilter
            // 
            this.cbStatusFilter.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatusFilter.DropDownWidth = 137;
            this.cbStatusFilter.IntegralHeight = false;
            this.cbStatusFilter.Location = new System.Drawing.Point(420, 74);
            this.cbStatusFilter.Name = "cbStatusFilter";
            this.cbStatusFilter.Size = new System.Drawing.Size(141, 25);
            this.cbStatusFilter.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbStatusFilter.StateCommon.ComboBox.Border.Rounding = 5F;
            this.cbStatusFilter.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbStatusFilter.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(374, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(48, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "Status:";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(52, 74);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(281, 27);
            this.txtSearch.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.txtSearch.StateCommon.Border.Rounding = 5F;
            this.txtSearch.TabIndex = 5;
            // 
            // dtpCreatedAt
            // 
            this.dtpCreatedAt.CustomFormat = "yyyy-MM-dd";
            this.dtpCreatedAt.Enabled = false;
            this.dtpCreatedAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpCreatedAt.Location = new System.Drawing.Point(114, 236);
            this.dtpCreatedAt.Name = "dtpCreatedAt";
            this.dtpCreatedAt.Size = new System.Drawing.Size(165, 23);
            this.dtpCreatedAt.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.dtpCreatedAt.StateCommon.Border.Rounding = 2F;
            this.dtpCreatedAt.TabIndex = 15;
            // 
            // cbStatus
            // 
            this.cbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.DropDownWidth = 137;
            this.cbStatus.IntegralHeight = false;
            this.cbStatus.Location = new System.Drawing.Point(114, 189);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(165, 23);
            this.cbStatus.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.cbStatus.StateCommon.ComboBox.Border.Rounding = 2F;
            this.cbStatus.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.cbStatus.TabIndex = 14;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(15, 236);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(74, 16);
            this.label7.TabIndex = 9;
            this.label7.Text = "Created At:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(15, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 16);
            this.label5.TabIndex = 7;
            this.label5.Text = "Status:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.dtpCreatedAt);
            this.groupBox1.Controls.Add(this.txtRoomName);
            this.groupBox1.Controls.Add(this.txtRoomID);
            this.groupBox1.Controls.Add(this.cbStatus);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.btnPermanentlyDelete);
            this.groupBox1.Controls.Add(this.btnEdit);
            this.groupBox1.Controls.Add(this.btnAdd);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Location = new System.Drawing.Point(715, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(314, 602);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Room Details";
            // 
            // btnCancel
            // 
            this.btnCancel.Enabled = false;
            this.btnCancel.Location = new System.Drawing.Point(162, 518);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(132, 36);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.Location = new System.Drawing.Point(18, 518);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(132, 36);
            this.btnSave.TabIndex = 22;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // txtRoomName
            // 
            this.txtRoomName.Location = new System.Drawing.Point(114, 139);
            this.txtRoomName.Name = "txtRoomName";
            this.txtRoomName.Size = new System.Drawing.Size(165, 23);
            this.txtRoomName.TabIndex = 4;
            // 
            // txtRoomID
            // 
            this.txtRoomID.Location = new System.Drawing.Point(114, 103);
            this.txtRoomID.Name = "txtRoomID";
            this.txtRoomID.Size = new System.Drawing.Size(165, 23);
            this.txtRoomID.TabIndex = 3;
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(18, 424);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(276, 36);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "Deactivate";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // btnPermanentlyDelete
            this.btnPermanentlyDelete.Location = new System.Drawing.Point(18, 470);
            this.btnPermanentlyDelete.Name = "btnPermanentlyDelete";
            this.btnPermanentlyDelete.Size = new System.Drawing.Size(276, 36);
            this.btnPermanentlyDelete.TabIndex = 23;
            this.btnPermanentlyDelete.Text = "Delete Permanently";
            this.btnPermanentlyDelete.UseVisualStyleBackColor = false;
            this.btnPermanentlyDelete.Click += new System.EventHandler(this.btnPermanentlyDelete_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(18, 376);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(276, 36);
            this.btnEdit.TabIndex = 11;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(18, 328);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(276, 36);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(15, 107);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(49, 13);
            this.label9.TabIndex = 17;
            this.label9.Text = "RoomID:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(15, 143);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(69, 13);
            this.label10.TabIndex = 18;
            this.label10.Text = "Room Name:";
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lblPageTitle.Location = new System.Drawing.Point(14, 8);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Text = "Rooms";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblPageDescription.Location = new System.Drawing.Point(16, 44);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Text = "View and manage registered rooms.";
            // 
            // _pager
            // 
            this._pager.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this._pager.Location = new System.Drawing.Point(14, 554);
            this._pager.Name = "_pager";
            this._pager.Size = new System.Drawing.Size(694, 36);
            // 
            // ucRoom
            // 
            // Shared editable styles
            this.kdgvRooms.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.kdgvRooms.AllowUserToAddRows = false;
            this.kdgvRooms.AllowUserToDeleteRows = false;
            this.kdgvRooms.AllowUserToResizeRows = false;
            this.kdgvRooms.AllowUserToOrderColumns = false;
            this.kdgvRooms.ReadOnly = true;
            this.kdgvRooms.MultiSelect = false;
            this.kdgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.kdgvRooms.RowHeadersVisible = false;
            this.kdgvRooms.EnableHeadersVisualStyles = false;
            this.kdgvRooms.BackgroundColor = System.Drawing.Color.White;
            this.kdgvRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kdgvRooms.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.kdgvRooms.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.kdgvRooms.GridColor = System.Drawing.Color.FromArgb(220, 228, 234);
            this.kdgvRooms.ColumnHeadersHeight = 40;
            this.kdgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.kdgvRooms.RowTemplate.Height = 38;
            this.kdgvRooms.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kdgvRooms.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.kdgvRooms.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.kdgvRooms.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.kdgvRooms.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;
            this.kdgvRooms.RowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.RowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.kdgvRooms.RowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 248, 250);
            this.kdgvRooms.AlternatingRowsDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            this.kdgvRooms.AlternatingRowsDefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kdgvRooms.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.kdgvRooms.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.kdgvRooms.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.kdgvRooms.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.kdgvRooms.StateCommon.Background.Color1 = System.Drawing.Color.White;
            this.kdgvRooms.StateCommon.Background.Color2 = System.Drawing.Color.White;
            this.kdgvRooms.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kdgvRooms.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kdgvRooms.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White;
            this.kdgvRooms.StateCommon.HeaderColumn.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.kdgvRooms.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kdgvRooms.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(38, 50, 61);
            this.kdgvRooms.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(216, 233, 244);
            this.kdgvRooms.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.FromArgb(216, 233, 244);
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
            this.btnPermanentlyDelete.BackColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.btnPermanentlyDelete.ForeColor = System.Drawing.Color.White;
            this.btnPermanentlyDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPermanentlyDelete.FlatAppearance.BorderSize = 0;
            this.btnPermanentlyDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(143, 49, 57);
            this.btnPermanentlyDelete.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(119, 40, 47);
            this.btnPermanentlyDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPermanentlyDelete.Cursor = System.Windows.Forms.Cursors.Hand;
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
            this.Controls.Add(this._pager);
            this.Controls.Add(this.lblPageDescription);
            this.Controls.Add(this.lblPageTitle);
            this.Controls.Add(this.cbStatusFilter);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.kdgvRooms);
            this.Name = "ucRoom";
            this.Size = new System.Drawing.Size(1047, 618);
            ((System.ComponentModel.ISupportInitialize)(this.kdgvRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatusFilter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbStatus)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

    }
}
