namespace OccupancyMonitor.Forms
{
    partial class ucAssistanceRequest
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel visual1;
        private System.Windows.Forms.Panel visual2;
        private System.Windows.Forms.Label visual3;
        private System.Windows.Forms.Label visual4;
        private System.Windows.Forms.Label _loadStatus;
        private System.Windows.Forms.TableLayoutPanel visual6;
        private System.Windows.Forms.Panel visual7;
        private System.Windows.Forms.Label visual8;
        private System.Windows.Forms.Label visual9;
        private System.Windows.Forms.Label _pendingCount;
        private System.Windows.Forms.Label visual11;
        private System.Windows.Forms.Panel visual12;
        private System.Windows.Forms.Label visual13;
        private System.Windows.Forms.Label visual14;
        private System.Windows.Forms.Label _acknowledgedCount;
        private System.Windows.Forms.Label visual16;
        private System.Windows.Forms.Panel visual17;
        private System.Windows.Forms.Label visual18;
        private System.Windows.Forms.Label visual19;
        private System.Windows.Forms.Label _resolvedCount;
        private System.Windows.Forms.Label visual21;
        private System.Windows.Forms.TableLayoutPanel visual22;
        private System.Windows.Forms.TableLayoutPanel visual23;
        private System.Windows.Forms.FlowLayoutPanel visual24;
        private System.Windows.Forms.Button _tabAllRequests;
        private System.Windows.Forms.Button _tabPending;
        private System.Windows.Forms.Button _tabAcknowledged;
        private System.Windows.Forms.Button _tabResolved;
        private System.Windows.Forms.TableLayoutPanel visual29;
        private System.Windows.Forms.TextBox _search;
        private System.Windows.Forms.ComboBox _roomFilter;
        private System.Windows.Forms.DataGridView _grid;
        private OccupancyMonitor.Forms.AssistancePaginationBar _pager;
        private System.Windows.Forms.TableLayoutPanel visual36;
        private System.Windows.Forms.Panel visual37;
        private System.Windows.Forms.Label visual38;
        private System.Windows.Forms.Label _detailId;
        private System.Windows.Forms.Panel visual40;
        private System.Windows.Forms.PictureBox visual41;
        private System.Windows.Forms.Label _detailRoom;
        private System.Windows.Forms.Label _detailStatus;
        private System.Windows.Forms.TableLayoutPanel visual44;
        private System.Windows.Forms.Label visual45;
        private System.Windows.Forms.Label _detailTime;
        private System.Windows.Forms.Label visual47;
        private System.Windows.Forms.Label _detailDevice;
        private System.Windows.Forms.Label visual49;
        private System.Windows.Forms.Label _detailDeviceStatus;
        private System.Windows.Forms.Label visual51;
        private System.Windows.Forms.FlowLayoutPanel _timeline;
        private System.Windows.Forms.Button _acknowledgeButton;
        private System.Windows.Forms.Button _resolveButton;
        private System.Windows.Forms.TableLayoutPanel _adminActions;
        private System.Windows.Forms.Button _editButton;
        private System.Windows.Forms.Button _deleteButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn _gridColumn0;
        private System.Windows.Forms.DataGridViewTextBoxColumn _gridColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn _gridColumn2;
        private System.Windows.Forms.DataGridViewLinkColumn _gridColumn3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.visual1 = new System.Windows.Forms.TableLayoutPanel();
            this.visual2 = new System.Windows.Forms.Panel();
            this.visual3 = new System.Windows.Forms.Label();
            this.visual4 = new System.Windows.Forms.Label();
            this._loadStatus = new System.Windows.Forms.Label();
            this.visual6 = new System.Windows.Forms.TableLayoutPanel();
            this.visual7 = new System.Windows.Forms.Panel();
            this.visual8 = new System.Windows.Forms.Label();
            this.visual9 = new System.Windows.Forms.Label();
            this._pendingCount = new System.Windows.Forms.Label();
            this.visual11 = new System.Windows.Forms.Label();
            this.visual12 = new System.Windows.Forms.Panel();
            this.visual13 = new System.Windows.Forms.Label();
            this.visual14 = new System.Windows.Forms.Label();
            this._acknowledgedCount = new System.Windows.Forms.Label();
            this.visual16 = new System.Windows.Forms.Label();
            this.visual17 = new System.Windows.Forms.Panel();
            this.visual18 = new System.Windows.Forms.Label();
            this.visual19 = new System.Windows.Forms.Label();
            this._resolvedCount = new System.Windows.Forms.Label();
            this.visual21 = new System.Windows.Forms.Label();
            this.visual22 = new System.Windows.Forms.TableLayoutPanel();
            this.visual23 = new System.Windows.Forms.TableLayoutPanel();
            this.visual24 = new System.Windows.Forms.FlowLayoutPanel();
            this._tabAllRequests = new System.Windows.Forms.Button();
            this._tabPending = new System.Windows.Forms.Button();
            this._tabAcknowledged = new System.Windows.Forms.Button();
            this._tabResolved = new System.Windows.Forms.Button();
            this.visual29 = new System.Windows.Forms.TableLayoutPanel();
            this._search = new System.Windows.Forms.TextBox();
            this._roomFilter = new System.Windows.Forms.ComboBox();
            this._grid = new System.Windows.Forms.DataGridView();
            this._gridColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._gridColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._gridColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._gridColumn3 = new System.Windows.Forms.DataGridViewLinkColumn();
            this._pager = new OccupancyMonitor.Forms.AssistancePaginationBar();
            this.visual36 = new System.Windows.Forms.TableLayoutPanel();
            this.visual37 = new System.Windows.Forms.Panel();
            this.visual38 = new System.Windows.Forms.Label();
            this._detailId = new System.Windows.Forms.Label();
            this.visual40 = new System.Windows.Forms.Panel();
            this.visual41 = new System.Windows.Forms.PictureBox();
            this._detailRoom = new System.Windows.Forms.Label();
            this._detailStatus = new System.Windows.Forms.Label();
            this.visual44 = new System.Windows.Forms.TableLayoutPanel();
            this.visual45 = new System.Windows.Forms.Label();
            this._detailTime = new System.Windows.Forms.Label();
            this.visual47 = new System.Windows.Forms.Label();
            this._detailDevice = new System.Windows.Forms.Label();
            this.visual49 = new System.Windows.Forms.Label();
            this._detailDeviceStatus = new System.Windows.Forms.Label();
            this.visual51 = new System.Windows.Forms.Label();
            this._timeline = new System.Windows.Forms.FlowLayoutPanel();
            this._acknowledgeButton = new System.Windows.Forms.Button();
            this._resolveButton = new System.Windows.Forms.Button();
            this._adminActions = new System.Windows.Forms.TableLayoutPanel();
            this._editButton = new System.Windows.Forms.Button();
            this._deleteButton = new System.Windows.Forms.Button();
            this.visual1.SuspendLayout();
            this.visual2.SuspendLayout();
            this.visual6.SuspendLayout();
            this.visual7.SuspendLayout();
            this.visual12.SuspendLayout();
            this.visual17.SuspendLayout();
            this.visual22.SuspendLayout();
            this.visual23.SuspendLayout();
            this.visual24.SuspendLayout();
            this.visual29.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.visual36.SuspendLayout();
            this.visual37.SuspendLayout();
            this.visual40.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.visual41)).BeginInit();
            this.visual44.SuspendLayout();
            this.SuspendLayout();
            // 
            // visual1
            // 
            this.visual1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual1.ColumnCount = 1;
            this.visual1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual1.Controls.Add(this.visual2, 0, 0);
            this.visual1.Controls.Add(this.visual6, 0, 1);
            this.visual1.Controls.Add(this.visual22, 0, 2);
            this.visual1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual1.Location = new System.Drawing.Point(0, 0);
            this.visual1.Name = "visual1";
            this.visual1.Padding = new System.Windows.Forms.Padding(18, 14, 18, 16);
            this.visual1.RowCount = 3;
            this.visual1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.visual1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.visual1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual1.Size = new System.Drawing.Size(969, 559);
            this.visual1.TabIndex = 0;
            // 
            // visual2
            // 
            this.visual2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual2.Controls.Add(this.visual3);
            this.visual2.Controls.Add(this.visual4);
            this.visual2.Controls.Add(this._loadStatus);
            this.visual2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual2.Location = new System.Drawing.Point(21, 17);
            this.visual2.Name = "visual2";
            this.visual2.Size = new System.Drawing.Size(927, 72);
            this.visual2.TabIndex = 0;
            // 
            // visual3
            // 
            this.visual3.AutoSize = true;
            this.visual3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.visual3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual3.Location = new System.Drawing.Point(0, 0);
            this.visual3.Name = "visual3";
            this.visual3.Size = new System.Drawing.Size(243, 32);
            this.visual3.TabIndex = 0;
            this.visual3.Text = "Assistance Requests";
            // 
            // visual4
            // 
            this.visual4.AutoSize = true;
            this.visual4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual4.Location = new System.Drawing.Point(2, 39);
            this.visual4.Name = "visual4";
            this.visual4.Size = new System.Drawing.Size(305, 15);
            this.visual4.TabIndex = 1;
            this.visual4.Text = "Monitor and respond to assistance requests from rooms.";
            // 
            // _loadStatus
            // 
            this._loadStatus.AutoSize = true;
            this._loadStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._loadStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._loadStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._loadStatus.Location = new System.Drawing.Point(2, 58);
            this._loadStatus.Name = "_loadStatus";
            this._loadStatus.Size = new System.Drawing.Size(160, 13);
            this._loadStatus.TabIndex = 2;
            this._loadStatus.Text = "Loading assistance requests…";
            // 
            // visual6
            // 
            this.visual6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual6.ColumnCount = 3;
            this.visual6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.visual6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.visual6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.visual6.Controls.Add(this.visual7, 0, 0);
            this.visual6.Controls.Add(this.visual12, 1, 0);
            this.visual6.Controls.Add(this.visual17, 2, 0);
            this.visual6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual6.Location = new System.Drawing.Point(18, 92);
            this.visual6.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.visual6.Name = "visual6";
            this.visual6.RowCount = 1;
            this.visual6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual6.Size = new System.Drawing.Size(933, 70);
            this.visual6.TabIndex = 1;
            // 
            // visual7
            // 
            this.visual7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual7.Controls.Add(this.visual8);
            this.visual7.Controls.Add(this.visual9);
            this.visual7.Controls.Add(this._pendingCount);
            this.visual7.Controls.Add(this.visual11);
            this.visual7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual7.Location = new System.Drawing.Point(0, 0);
            this.visual7.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.visual7.Name = "visual7";
            this.visual7.Size = new System.Drawing.Size(305, 70);
            this.visual7.TabIndex = 0;
            // 
            // visual8
            // 
            this.visual8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this.visual8.Font = new System.Drawing.Font("Segoe UI Symbol", 17F);
            this.visual8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(103)))), ((int)(((byte)(30)))));
            this.visual8.Location = new System.Drawing.Point(14, 13);
            this.visual8.Name = "visual8";
            this.visual8.Size = new System.Drawing.Size(40, 40);
            this.visual8.TabIndex = 0;
            this.visual8.Text = "◷";
            this.visual8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visual9
            // 
            this.visual9.AutoSize = true;
            this.visual9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual9.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual9.Location = new System.Drawing.Point(64, 9);
            this.visual9.Name = "visual9";
            this.visual9.Size = new System.Drawing.Size(51, 15);
            this.visual9.TabIndex = 1;
            this.visual9.Text = "Pending";
            // 
            // _pendingCount
            // 
            this._pendingCount.AutoSize = true;
            this._pendingCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._pendingCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._pendingCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(103)))), ((int)(((byte)(30)))));
            this._pendingCount.Location = new System.Drawing.Point(63, 22);
            this._pendingCount.Name = "_pendingCount";
            this._pendingCount.Size = new System.Drawing.Size(37, 31);
            this._pendingCount.TabIndex = 2;
            this._pendingCount.Text = "—";
            // 
            // visual11
            // 
            this.visual11.AutoSize = true;
            this.visual11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual11.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual11.Location = new System.Drawing.Point(64, 51);
            this.visual11.Name = "visual11";
            this.visual11.Size = new System.Drawing.Size(145, 13);
            this.visual11.TabIndex = 3;
            this.visual11.Text = "Awaiting acknowledgment";
            // 
            // visual12
            // 
            this.visual12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual12.Controls.Add(this.visual13);
            this.visual12.Controls.Add(this.visual14);
            this.visual12.Controls.Add(this._acknowledgedCount);
            this.visual12.Controls.Add(this.visual16);
            this.visual12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual12.Location = new System.Drawing.Point(315, 0);
            this.visual12.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.visual12.Name = "visual12";
            this.visual12.Size = new System.Drawing.Size(300, 70);
            this.visual12.TabIndex = 1;
            // 
            // visual13
            // 
            this.visual13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(238)))), ((int)(((byte)(245)))));
            this.visual13.Font = new System.Drawing.Font("Segoe UI Symbol", 17F);
            this.visual13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this.visual13.Location = new System.Drawing.Point(14, 13);
            this.visual13.Name = "visual13";
            this.visual13.Size = new System.Drawing.Size(40, 40);
            this.visual13.TabIndex = 0;
            this.visual13.Text = "◷";
            this.visual13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visual14
            // 
            this.visual14.AutoSize = true;
            this.visual14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual14.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual14.Location = new System.Drawing.Point(64, 9);
            this.visual14.Name = "visual14";
            this.visual14.Size = new System.Drawing.Size(86, 15);
            this.visual14.TabIndex = 1;
            this.visual14.Text = "Acknowledged";
            // 
            // _acknowledgedCount
            // 
            this._acknowledgedCount.AutoSize = true;
            this._acknowledgedCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._acknowledgedCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._acknowledgedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._acknowledgedCount.Location = new System.Drawing.Point(63, 22);
            this._acknowledgedCount.Name = "_acknowledgedCount";
            this._acknowledgedCount.Size = new System.Drawing.Size(37, 31);
            this._acknowledgedCount.TabIndex = 2;
            this._acknowledgedCount.Text = "—";
            // 
            // visual16
            // 
            this.visual16.AutoSize = true;
            this.visual16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual16.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual16.Location = new System.Drawing.Point(64, 51);
            this.visual16.Name = "visual16";
            this.visual16.Size = new System.Drawing.Size(108, 13);
            this.visual16.TabIndex = 3;
            this.visual16.Text = "Currently attending";
            // 
            // visual17
            // 
            this.visual17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual17.Controls.Add(this.visual18);
            this.visual17.Controls.Add(this.visual19);
            this.visual17.Controls.Add(this._resolvedCount);
            this.visual17.Controls.Add(this.visual21);
            this.visual17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual17.Location = new System.Drawing.Point(625, 0);
            this.visual17.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.visual17.Name = "visual17";
            this.visual17.Size = new System.Drawing.Size(308, 70);
            this.visual17.TabIndex = 2;
            // 
            // visual18
            // 
            this.visual18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.visual18.Font = new System.Drawing.Font("Segoe UI Symbol", 17F);
            this.visual18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(112)))), ((int)(((byte)(84)))));
            this.visual18.Location = new System.Drawing.Point(14, 13);
            this.visual18.Name = "visual18";
            this.visual18.Size = new System.Drawing.Size(40, 40);
            this.visual18.TabIndex = 0;
            this.visual18.Text = "✓";
            this.visual18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visual19
            // 
            this.visual19.AutoSize = true;
            this.visual19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual19.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual19.Location = new System.Drawing.Point(64, 9);
            this.visual19.Name = "visual19";
            this.visual19.Size = new System.Drawing.Size(89, 15);
            this.visual19.TabIndex = 1;
            this.visual19.Text = "Resolved Today";
            // 
            // _resolvedCount
            // 
            this._resolvedCount.AutoSize = true;
            this._resolvedCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._resolvedCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._resolvedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(112)))), ((int)(((byte)(84)))));
            this._resolvedCount.Location = new System.Drawing.Point(63, 22);
            this._resolvedCount.Name = "_resolvedCount";
            this._resolvedCount.Size = new System.Drawing.Size(37, 31);
            this._resolvedCount.TabIndex = 2;
            this._resolvedCount.Text = "—";
            // 
            // visual21
            // 
            this.visual21.AutoSize = true;
            this.visual21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual21.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual21.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual21.Location = new System.Drawing.Point(64, 51);
            this.visual21.Name = "visual21";
            this.visual21.Size = new System.Drawing.Size(110, 13);
            this.visual21.TabIndex = 3;
            this.visual21.Text = "Completed requests";
            // 
            // visual22
            // 
            this.visual22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual22.ColumnCount = 2;
            this.visual22.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63F));
            this.visual22.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 37F));
            this.visual22.Controls.Add(this.visual23, 0, 0);
            this.visual22.Controls.Add(this.visual36, 1, 0);
            this.visual22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual22.Location = new System.Drawing.Point(18, 174);
            this.visual22.Margin = new System.Windows.Forms.Padding(0);
            this.visual22.Name = "visual22";
            this.visual22.RowCount = 1;
            this.visual22.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual22.Size = new System.Drawing.Size(933, 369);
            this.visual22.TabIndex = 2;
            // 
            // visual23
            // 
            this.visual23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual23.ColumnCount = 1;
            this.visual23.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual23.Controls.Add(this.visual24, 0, 0);
            this.visual23.Controls.Add(this.visual29, 0, 1);
            this.visual23.Controls.Add(this._grid, 0, 2);
            this.visual23.Controls.Add(this._pager, 0, 3);
            this.visual23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual23.Location = new System.Drawing.Point(0, 0);
            this.visual23.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.visual23.Name = "visual23";
            this.visual23.RowCount = 4;
            this.visual23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.visual23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.visual23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.visual23.Size = new System.Drawing.Size(577, 369);
            this.visual23.TabIndex = 0;
            // 
            // visual24
            // 
            this.visual24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual24.Controls.Add(this._tabAllRequests);
            this.visual24.Controls.Add(this._tabPending);
            this.visual24.Controls.Add(this._tabAcknowledged);
            this.visual24.Controls.Add(this._tabResolved);
            this.visual24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual24.Location = new System.Drawing.Point(0, 0);
            this.visual24.Margin = new System.Windows.Forms.Padding(0);
            this.visual24.Name = "visual24";
            this.visual24.Padding = new System.Windows.Forms.Padding(8, 5, 0, 0);
            this.visual24.Size = new System.Drawing.Size(577, 40);
            this.visual24.TabIndex = 0;
            this.visual24.WrapContents = false;
            // 
            // _tabAllRequests
            // 
            this._tabAllRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._tabAllRequests.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAllRequests.FlatAppearance.BorderSize = 0;
            this._tabAllRequests.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAllRequests.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAllRequests.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabAllRequests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._tabAllRequests.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._tabAllRequests.Location = new System.Drawing.Point(8, 5);
            this._tabAllRequests.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._tabAllRequests.Name = "_tabAllRequests";
            this._tabAllRequests.Size = new System.Drawing.Size(112, 32);
            this._tabAllRequests.TabIndex = 0;
            this._tabAllRequests.Tag = "All Requests";
            this._tabAllRequests.Text = "All Requests";
            this._tabAllRequests.UseVisualStyleBackColor = false;
            // 
            // _tabPending
            // 
            this._tabPending.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._tabPending.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabPending.FlatAppearance.BorderSize = 0;
            this._tabPending.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabPending.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabPending.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabPending.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._tabPending.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._tabPending.Location = new System.Drawing.Point(128, 5);
            this._tabPending.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._tabPending.Name = "_tabPending";
            this._tabPending.Size = new System.Drawing.Size(93, 32);
            this._tabPending.TabIndex = 1;
            this._tabPending.Tag = "Pending";
            this._tabPending.Text = "Pending";
            this._tabPending.UseVisualStyleBackColor = false;
            // 
            // _tabAcknowledged
            // 
            this._tabAcknowledged.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._tabAcknowledged.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAcknowledged.FlatAppearance.BorderSize = 0;
            this._tabAcknowledged.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAcknowledged.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabAcknowledged.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabAcknowledged.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._tabAcknowledged.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._tabAcknowledged.Location = new System.Drawing.Point(229, 5);
            this._tabAcknowledged.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._tabAcknowledged.Name = "_tabAcknowledged";
            this._tabAcknowledged.Size = new System.Drawing.Size(120, 32);
            this._tabAcknowledged.TabIndex = 2;
            this._tabAcknowledged.Tag = "Acknowledged";
            this._tabAcknowledged.Text = "Acknowledged";
            this._tabAcknowledged.UseVisualStyleBackColor = false;
            // 
            // _tabResolved
            // 
            this._tabResolved.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._tabResolved.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabResolved.FlatAppearance.BorderSize = 0;
            this._tabResolved.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabResolved.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._tabResolved.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._tabResolved.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._tabResolved.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._tabResolved.Location = new System.Drawing.Point(357, 5);
            this._tabResolved.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._tabResolved.Name = "_tabResolved";
            this._tabResolved.Size = new System.Drawing.Size(93, 32);
            this._tabResolved.TabIndex = 3;
            this._tabResolved.Tag = "Resolved";
            this._tabResolved.Text = "Resolved";
            this._tabResolved.UseVisualStyleBackColor = false;
            // 
            // visual29
            // 
            this.visual29.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual29.ColumnCount = 2;
            this.visual29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72F));
            this.visual29.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28F));
            this.visual29.Controls.Add(this._search, 0, 0);
            this.visual29.Controls.Add(this._roomFilter, 1, 0);
            this.visual29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual29.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual29.Location = new System.Drawing.Point(0, 40);
            this.visual29.Margin = new System.Windows.Forms.Padding(0);
            this.visual29.Name = "visual29";
            this.visual29.Padding = new System.Windows.Forms.Padding(8, 5, 8, 6);
            this.visual29.RowCount = 1;
            this.visual29.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual29.Size = new System.Drawing.Size(577, 48);
            this.visual29.TabIndex = 1;
            // 
            // _search
            // 
            this._search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._search.Dock = System.Windows.Forms.DockStyle.Fill;
            this._search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._search.Location = new System.Drawing.Point(8, 5);
            this._search.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._search.Name = "_search";
            this._search.Size = new System.Drawing.Size(395, 23);
            this._search.TabIndex = 0;
            this._search.Text = "Search room or request ID...";
            // 
            // _roomFilter
            // 
            this._roomFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._roomFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this._roomFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._roomFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._roomFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._roomFilter.Items.AddRange(new object[] {
            "All rooms"});
            this._roomFilter.Location = new System.Drawing.Point(411, 5);
            this._roomFilter.Margin = new System.Windows.Forms.Padding(0);
            this._roomFilter.Name = "_roomFilter";
            this._roomFilter.Size = new System.Drawing.Size(158, 23);
            this._roomFilter.TabIndex = 1;
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(216, 233, 244);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 40;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._gridColumn0,
            this._gridColumn1,
            this._gridColumn2,
            this._gridColumn3});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle4;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(234)))));
            this._grid.Location = new System.Drawing.Point(0, 88);
            this._grid.Margin = new System.Windows.Forms.Padding(0);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._grid.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this._grid.RowTemplate.Height = 48;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(577, 245);
            this._grid.TabIndex = 2;
            // 
            // _gridColumn0
            // 
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._gridColumn0.DefaultCellStyle = dataGridViewCellStyle3;
            this._gridColumn0.FillWeight = 38F;
            this._gridColumn0.HeaderText = "Request / Room";
            this._gridColumn0.Name = "_gridColumn0";
            this._gridColumn0.ReadOnly = true;
            this._gridColumn0.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // _gridColumn1
            // 
            this._gridColumn1.FillWeight = 20F;
            this._gridColumn1.HeaderText = "Time";
            this._gridColumn1.Name = "_gridColumn1";
            this._gridColumn1.ReadOnly = true;
            this._gridColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // _gridColumn2
            // 
            this._gridColumn2.FillWeight = 24F;
            this._gridColumn2.HeaderText = "Status";
            this._gridColumn2.Name = "_gridColumn2";
            this._gridColumn2.ReadOnly = true;
            this._gridColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // _gridColumn3
            // 
            this._gridColumn3.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._gridColumn3.FillWeight = 18F;
            this._gridColumn3.HeaderText = "Action";
            this._gridColumn3.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._gridColumn3.Name = "_gridColumn3";
            this._gridColumn3.ReadOnly = true;
            this._gridColumn3.Text = "View";
            this._gridColumn3.UseColumnTextForLinkValue = true;
            // 
            // _pager
            // 
            this._pager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._pager.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._pager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._pager.Location = new System.Drawing.Point(0, 333);
            this._pager.Margin = new System.Windows.Forms.Padding(0);
            this._pager.Name = "_pager";
            this._pager.Size = new System.Drawing.Size(577, 36);
            this._pager.TabIndex = 3;
            // 
            // visual36
            // 
            this.visual36.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual36.ColumnCount = 1;
            this.visual36.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual36.Controls.Add(this.visual37, 0, 0);
            this.visual36.Controls.Add(this.visual40, 0, 1);
            this.visual36.Controls.Add(this.visual44, 0, 2);
            this.visual36.Controls.Add(this.visual51, 0, 3);
            this.visual36.Controls.Add(this._timeline, 0, 4);
            this.visual36.Controls.Add(this._acknowledgeButton, 0, 5);
            this.visual36.Controls.Add(this._resolveButton, 0, 6);
            this.visual36.Controls.Add(this._adminActions, 0, 7);
            this.visual36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual36.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual36.Location = new System.Drawing.Point(587, 0);
            this.visual36.Margin = new System.Windows.Forms.Padding(0);
            this.visual36.Name = "visual36";
            this.visual36.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this.visual36.RowCount = 8;
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.visual36.Size = new System.Drawing.Size(346, 369);
            this.visual36.TabIndex = 1;
            // 
            // visual37
            // 
            this.visual37.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual37.Controls.Add(this.visual38);
            this.visual37.Controls.Add(this._detailId);
            this.visual37.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual37.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual37.Location = new System.Drawing.Point(15, 13);
            this.visual37.Name = "visual37";
            this.visual37.Size = new System.Drawing.Size(316, 20);
            this.visual37.TabIndex = 0;
            // 
            // visual38
            // 
            this.visual38.AutoSize = true;
            this.visual38.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual38.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.visual38.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual38.Location = new System.Drawing.Point(0, 1);
            this.visual38.Name = "visual38";
            this.visual38.Size = new System.Drawing.Size(108, 15);
            this.visual38.TabIndex = 0;
            this.visual38.Text = "REQUEST DETAILS";
            // 
            // _detailId
            // 
            this._detailId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._detailId.Dock = System.Windows.Forms.DockStyle.Right;
            this._detailId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._detailId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._detailId.Location = new System.Drawing.Point(211, 0);
            this._detailId.Name = "_detailId";
            this._detailId.Size = new System.Drawing.Size(105, 20);
            this._detailId.TabIndex = 1;
            this._detailId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // visual40
            // 
            this.visual40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this.visual40.Controls.Add(this.visual41);
            this.visual40.Controls.Add(this._detailRoom);
            this.visual40.Controls.Add(this._detailStatus);
            this.visual40.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual40.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual40.Location = new System.Drawing.Point(12, 36);
            this.visual40.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.visual40.Name = "visual40";
            this.visual40.Size = new System.Drawing.Size(322, 55);
            this.visual40.TabIndex = 1;
            // 
            // visual41
            // 
            this.visual41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this.visual41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual41.Image = global::OccupancyMonitor.Properties.Resources.icons8_notification_50;
            this.visual41.Location = new System.Drawing.Point(10, 13);
            this.visual41.Name = "visual41";
            this.visual41.Size = new System.Drawing.Size(27, 29);
            this.visual41.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.visual41.TabIndex = 0;
            this.visual41.TabStop = false;
            // 
            // _detailRoom
            // 
            this._detailRoom.AutoSize = true;
            this._detailRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this._detailRoom.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._detailRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._detailRoom.Location = new System.Drawing.Point(47, 8);
            this._detailRoom.Name = "_detailRoom";
            this._detailRoom.Size = new System.Drawing.Size(119, 20);
            this._detailRoom.TabIndex = 1;
            this._detailRoom.Text = "Select a request";
            // 
            // _detailStatus
            // 
            this._detailStatus.AutoSize = true;
            this._detailStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(224)))));
            this._detailStatus.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._detailStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(103)))), ((int)(((byte)(30)))));
            this._detailStatus.Location = new System.Drawing.Point(48, 30);
            this._detailStatus.Name = "_detailStatus";
            this._detailStatus.Size = new System.Drawing.Size(0, 13);
            this._detailStatus.TabIndex = 2;
            // 
            // visual44
            // 
            this.visual44.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual44.ColumnCount = 2;
            this.visual44.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.visual44.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.visual44.Controls.Add(this.visual45, 0, 0);
            this.visual44.Controls.Add(this._detailTime, 1, 0);
            this.visual44.Controls.Add(this.visual47, 0, 1);
            this.visual44.Controls.Add(this._detailDevice, 1, 1);
            this.visual44.Controls.Add(this.visual49, 0, 2);
            this.visual44.Controls.Add(this._detailDeviceStatus, 1, 2);
            this.visual44.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual44.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual44.Location = new System.Drawing.Point(12, 96);
            this.visual44.Margin = new System.Windows.Forms.Padding(0);
            this.visual44.Name = "visual44";
            this.visual44.RowCount = 3;
            this.visual44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.visual44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.visual44.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.visual44.Size = new System.Drawing.Size(322, 68);
            this.visual44.TabIndex = 2;
            // 
            // visual45
            // 
            this.visual45.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual45.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual45.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual45.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual45.Location = new System.Drawing.Point(3, 0);
            this.visual45.Name = "visual45";
            this.visual45.Size = new System.Drawing.Size(155, 22);
            this.visual45.TabIndex = 0;
            this.visual45.Text = "Requested at";
            this.visual45.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _detailTime
            // 
            this._detailTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._detailTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detailTime.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._detailTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._detailTime.Location = new System.Drawing.Point(164, 0);
            this._detailTime.Name = "_detailTime";
            this._detailTime.Size = new System.Drawing.Size(155, 22);
            this._detailTime.TabIndex = 1;
            this._detailTime.Text = "—";
            this._detailTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // visual47
            // 
            this.visual47.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual47.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual47.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual47.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual47.Location = new System.Drawing.Point(3, 22);
            this.visual47.Name = "visual47";
            this.visual47.Size = new System.Drawing.Size(155, 22);
            this.visual47.TabIndex = 2;
            this.visual47.Text = "Device ID";
            this.visual47.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _detailDevice
            // 
            this._detailDevice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._detailDevice.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detailDevice.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._detailDevice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._detailDevice.Location = new System.Drawing.Point(164, 22);
            this._detailDevice.Name = "_detailDevice";
            this._detailDevice.Size = new System.Drawing.Size(155, 22);
            this._detailDevice.TabIndex = 3;
            this._detailDevice.Text = "—";
            this._detailDevice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // visual49
            // 
            this.visual49.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual49.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual49.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual49.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual49.Location = new System.Drawing.Point(3, 44);
            this.visual49.Name = "visual49";
            this.visual49.Size = new System.Drawing.Size(155, 24);
            this.visual49.TabIndex = 4;
            this.visual49.Text = "Device status";
            this.visual49.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _detailDeviceStatus
            // 
            this._detailDeviceStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._detailDeviceStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detailDeviceStatus.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._detailDeviceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._detailDeviceStatus.Location = new System.Drawing.Point(164, 44);
            this._detailDeviceStatus.Name = "_detailDeviceStatus";
            this._detailDeviceStatus.Size = new System.Drawing.Size(155, 24);
            this._detailDeviceStatus.TabIndex = 5;
            this._detailDeviceStatus.Text = "—";
            this._detailDeviceStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // visual51
            // 
            this.visual51.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual51.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual51.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.visual51.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual51.Location = new System.Drawing.Point(15, 164);
            this.visual51.Name = "visual51";
            this.visual51.Size = new System.Drawing.Size(316, 27);
            this.visual51.TabIndex = 3;
            this.visual51.Text = "Activity timeline";
            this.visual51.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // _timeline
            // 
            this._timeline.AutoScroll = true;
            this._timeline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._timeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this._timeline.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._timeline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._timeline.Location = new System.Drawing.Point(12, 195);
            this._timeline.Margin = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this._timeline.Name = "_timeline";
            this._timeline.Size = new System.Drawing.Size(322, 86);
            this._timeline.TabIndex = 4;
            this._timeline.WrapContents = false;
            // 
            // _acknowledgeButton
            // 
            this._acknowledgeButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._acknowledgeButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._acknowledgeButton.Enabled = false;
            this._acknowledgeButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this._acknowledgeButton.FlatAppearance.BorderSize = 0;
            this._acknowledgeButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(63)))), ((int)(((byte)(83)))));
            this._acknowledgeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(79)))), ((int)(((byte)(104)))));
            this._acknowledgeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._acknowledgeButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._acknowledgeButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._acknowledgeButton.Location = new System.Drawing.Point(12, 287);
            this._acknowledgeButton.Margin = new System.Windows.Forms.Padding(0, 0, 0, 4);
            this._acknowledgeButton.Name = "_acknowledgeButton";
            this._acknowledgeButton.Size = new System.Drawing.Size(322, 32);
            this._acknowledgeButton.TabIndex = 5;
            this._acknowledgeButton.Text = "Acknowledge Request";
            this._acknowledgeButton.UseVisualStyleBackColor = false;
            // 
            // _resolveButton
            // 
            this._resolveButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(247)))));
            this._resolveButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._resolveButton.Enabled = false;
            this._resolveButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(202)))), ((int)(((byte)(212)))));
            this._resolveButton.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(222)))), ((int)(((byte)(231)))));
            this._resolveButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(233)))), ((int)(((byte)(239)))));
            this._resolveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._resolveButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._resolveButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(58)))), ((int)(((byte)(71)))));
            this._resolveButton.Location = new System.Drawing.Point(12, 323);
            this._resolveButton.Margin = new System.Windows.Forms.Padding(0);
            this._resolveButton.Name = "_resolveButton";
            this._resolveButton.Size = new System.Drawing.Size(322, 36);
            this._resolveButton.TabIndex = 6;
            this._resolveButton.Text = "Mark as Resolved";
            this._resolveButton.UseVisualStyleBackColor = false;
            // _adminActions
            this._adminActions.ColumnCount = 2;
            this._adminActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._adminActions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._adminActions.Controls.Add(this._editButton, 0, 0);
            this._adminActions.Controls.Add(this._deleteButton, 1, 0);
            this._adminActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this._adminActions.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._adminActions.Name = "_adminActions";
            this._adminActions.RowCount = 1;
            this._adminActions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            // _editButton
            this._editButton.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this._editButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._editButton.Enabled = false;
            this._editButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._editButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._editButton.ForeColor = System.Drawing.Color.White;
            this._editButton.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this._editButton.Name = "_editButton";
            this._editButton.Text = "Edit Request";
            this._editButton.UseVisualStyleBackColor = false;
            // _deleteButton
            this._deleteButton.BackColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this._deleteButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this._deleteButton.Enabled = false;
            this._deleteButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._deleteButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._deleteButton.ForeColor = System.Drawing.Color.White;
            this._deleteButton.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this._deleteButton.Name = "_deleteButton";
            this._deleteButton.Text = "Delete Request";
            this._deleteButton.UseVisualStyleBackColor = false;
            // 
            // ucAssistanceRequest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.visual1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "ucAssistanceRequest";
            this.Size = new System.Drawing.Size(969, 559);
            this.visual1.ResumeLayout(false);
            this.visual2.ResumeLayout(false);
            this.visual2.PerformLayout();
            this.visual6.ResumeLayout(false);
            this.visual7.ResumeLayout(false);
            this.visual7.PerformLayout();
            this.visual12.ResumeLayout(false);
            this.visual12.PerformLayout();
            this.visual17.ResumeLayout(false);
            this.visual17.PerformLayout();
            this.visual22.ResumeLayout(false);
            this.visual23.ResumeLayout(false);
            this.visual24.ResumeLayout(false);
            this.visual29.ResumeLayout(false);
            this.visual29.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.visual36.ResumeLayout(false);
            this.visual37.ResumeLayout(false);
            this.visual37.PerformLayout();
            this.visual40.ResumeLayout(false);
            this.visual40.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.visual41)).EndInit();
            this.visual44.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
