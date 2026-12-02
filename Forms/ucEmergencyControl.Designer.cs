namespace OccupancyMonitor.Forms
{
    partial class ucEmergencyControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel _scrollHost;
        private System.Windows.Forms.TableLayoutPanel _layout;
        private System.Windows.Forms.TableLayoutPanel visual3;
        private System.Windows.Forms.Label visual4;
        private System.Windows.Forms.TableLayoutPanel visual7;
        private System.Windows.Forms.Panel visual8;
        private System.Windows.Forms.TableLayoutPanel visual9;
        private System.Windows.Forms.Label visual10;
        private System.Windows.Forms.Label _activeCount;
        private System.Windows.Forms.Label visual12;
        private System.Windows.Forms.Panel visual13;
        private System.Windows.Forms.TableLayoutPanel visual14;
        private System.Windows.Forms.Label visual15;
        private System.Windows.Forms.Label _onlineCount;
        private System.Windows.Forms.Label visual17;
        private System.Windows.Forms.Panel visual18;
        private System.Windows.Forms.TableLayoutPanel visual19;
        private System.Windows.Forms.Label visual20;
        private System.Windows.Forms.Label _offlineCount;
        private System.Windows.Forms.Label visual22;
        private System.Windows.Forms.TableLayoutPanel visual23;
        private System.Windows.Forms.Panel visual24;
        private System.Windows.Forms.TableLayoutPanel visual25;
        private System.Windows.Forms.Label visual26;
        private System.Windows.Forms.Label visual27;
        private System.Windows.Forms.FlowLayoutPanel visual28;
        private System.Windows.Forms.RadioButton _singleMode;
        private System.Windows.Forms.RadioButton _selectedMode;
        private System.Windows.Forms.RadioButton _allMode;
        private System.Windows.Forms.ComboBox _singleRoom;
        private System.Windows.Forms.FlowLayoutPanel _roomList;
        private System.Windows.Forms.Label visual34;
        private System.Windows.Forms.TextBox _message;
        private System.Windows.Forms.TableLayoutPanel visual36;
        private System.Windows.Forms.Label _selectionNote;
        private System.Windows.Forms.Button _send;
        private System.Windows.Forms.Panel visual39;
        private System.Windows.Forms.TableLayoutPanel visual40;
        private System.Windows.Forms.Label visual41;
        private System.Windows.Forms.Label _monitorHeadline;
        private System.Windows.Forms.TableLayoutPanel visual43;
        private System.Windows.Forms.Label _monitorMeta;
        private System.Windows.Forms.Label _monitorMessage;
        private System.Windows.Forms.Label _monitorProgressText;
        private System.Windows.Forms.ProgressBar _progress;
        private System.Windows.Forms.FlowLayoutPanel _targetList;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this._scrollHost = new System.Windows.Forms.Panel();
            this._layout = new System.Windows.Forms.TableLayoutPanel();
            this.visual3 = new System.Windows.Forms.TableLayoutPanel();
            this.visual5 = new System.Windows.Forms.Label();
            this._status = new System.Windows.Forms.Label();
            this.visual4 = new System.Windows.Forms.Label();
            this.visual7 = new System.Windows.Forms.TableLayoutPanel();
            this.visual8 = new System.Windows.Forms.Panel();
            this.visual9 = new System.Windows.Forms.TableLayoutPanel();
            this.visual10 = new System.Windows.Forms.Label();
            this._activeCount = new System.Windows.Forms.Label();
            this.visual12 = new System.Windows.Forms.Label();
            this.visual13 = new System.Windows.Forms.Panel();
            this.visual14 = new System.Windows.Forms.TableLayoutPanel();
            this.visual15 = new System.Windows.Forms.Label();
            this._onlineCount = new System.Windows.Forms.Label();
            this.visual17 = new System.Windows.Forms.Label();
            this.visual18 = new System.Windows.Forms.Panel();
            this.visual19 = new System.Windows.Forms.TableLayoutPanel();
            this.visual20 = new System.Windows.Forms.Label();
            this._offlineCount = new System.Windows.Forms.Label();
            this.visual22 = new System.Windows.Forms.Label();
            this.visual23 = new System.Windows.Forms.TableLayoutPanel();
            this.visual24 = new System.Windows.Forms.Panel();
            this.visual25 = new System.Windows.Forms.TableLayoutPanel();
            this.visual26 = new System.Windows.Forms.Label();
            this.visual27 = new System.Windows.Forms.Label();
            this.visual28 = new System.Windows.Forms.FlowLayoutPanel();
            this._singleMode = new System.Windows.Forms.RadioButton();
            this._selectedMode = new System.Windows.Forms.RadioButton();
            this._allMode = new System.Windows.Forms.RadioButton();
            this._singleRoom = new System.Windows.Forms.ComboBox();
            this._roomList = new System.Windows.Forms.FlowLayoutPanel();
            this.visual34 = new System.Windows.Forms.Label();
            this._message = new System.Windows.Forms.TextBox();
            this.visual36 = new System.Windows.Forms.TableLayoutPanel();
            this._selectionNote = new System.Windows.Forms.Label();
            this._send = new System.Windows.Forms.Button();
            this.visual39 = new System.Windows.Forms.Panel();
            this.visual40 = new System.Windows.Forms.TableLayoutPanel();
            this.visual41 = new System.Windows.Forms.Label();
            this._monitorHeadline = new System.Windows.Forms.Label();
            this.visual43 = new System.Windows.Forms.TableLayoutPanel();
            this._monitorMeta = new System.Windows.Forms.Label();
            this._monitorMessage = new System.Windows.Forms.Label();
            this._monitorProgressText = new System.Windows.Forms.Label();
            this._progress = new System.Windows.Forms.ProgressBar();
            this._targetList = new System.Windows.Forms.FlowLayoutPanel();
            this.visual49 = new System.Windows.Forms.Panel();
            this.visual50 = new System.Windows.Forms.TableLayoutPanel();
            this.visual51 = new System.Windows.Forms.Label();
            this._history = new Krypton.Toolkit.KryptonDataGridView();
            this._historyColumn0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._historyColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._historyColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._historyColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._historyColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._historyColumn5 = new System.Windows.Forms.DataGridViewButtonColumn();
            this._pager = new OccupancyMonitor.Controls.PaginationBar();
            this._scrollHost.SuspendLayout();
            this._layout.SuspendLayout();
            this.visual3.SuspendLayout();
            this.visual7.SuspendLayout();
            this.visual8.SuspendLayout();
            this.visual9.SuspendLayout();
            this.visual13.SuspendLayout();
            this.visual14.SuspendLayout();
            this.visual18.SuspendLayout();
            this.visual19.SuspendLayout();
            this.visual23.SuspendLayout();
            this.visual24.SuspendLayout();
            this.visual25.SuspendLayout();
            this.visual28.SuspendLayout();
            this.visual36.SuspendLayout();
            this.visual39.SuspendLayout();
            this.visual40.SuspendLayout();
            this.visual43.SuspendLayout();
            this.visual49.SuspendLayout();
            this.visual50.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._history)).BeginInit();
            this.SuspendLayout();
            // 
            // _scrollHost
            // 
            this._scrollHost.AutoScroll = true;
            this._scrollHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._scrollHost.Controls.Add(this._layout);
            this._scrollHost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._scrollHost.Location = new System.Drawing.Point(0, 0);
            this._scrollHost.Name = "_scrollHost";
            this._scrollHost.Size = new System.Drawing.Size(1069, 632);
            this._scrollHost.TabIndex = 0;
            // 
            // _layout
            // 
            this._layout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._layout.ColumnCount = 1;
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._layout.Controls.Add(this.visual3, 0, 0);
            this._layout.Controls.Add(this.visual7, 0, 1);
            this._layout.Controls.Add(this.visual23, 0, 2);
            this._layout.Controls.Add(this.visual49, 0, 4);
            this._layout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._layout.Location = new System.Drawing.Point(3, 3);
            this._layout.Name = "_layout";
            this._layout.Padding = new System.Windows.Forms.Padding(18, 14, 18, 18);
            this._layout.RowCount = 4;
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 66F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 235F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this._layout.Size = new System.Drawing.Size(1046, 840);
            this._layout.TabIndex = 0;
            // 
            // visual3
            // 
            this.visual3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual3.ColumnCount = 1;
            this.visual3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 1027F));
            this.visual3.Controls.Add(this.visual5, 0, 1);
            this.visual3.Controls.Add(this._status, 0, 2);
            this.visual3.Controls.Add(this.visual4, 0, 0);
            this.visual3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual3.Location = new System.Drawing.Point(21, 17);
            this.visual3.Name = "visual3";
            this.visual3.RowCount = 3;
            this.visual3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 31F));
            this.visual3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.visual3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.visual3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.visual3.Size = new System.Drawing.Size(1004, 60);
            this.visual3.TabIndex = 0;
            // 
            // visual5
            // 
            this.visual5.AutoEllipsis = true;
            this.visual5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual5.Location = new System.Drawing.Point(3, 31);
            this.visual5.Name = "visual5";
            this.visual5.Size = new System.Drawing.Size(1021, 19);
            this.visual5.TabIndex = 1;
            this.visual5.Text = "Send and monitor emergency notifications across registered rooms.";
            this.visual5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.visual5.Click += new System.EventHandler(this.visual5_Click);
            // 
            // _status
            // 
            this._status.AutoEllipsis = true;
            this._status.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._status.Dock = System.Windows.Forms.DockStyle.Fill;
            this._status.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._status.Location = new System.Drawing.Point(3, 50);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(1021, 16);
            this._status.TabIndex = 2;
            this._status.Text = "Loading…";
            this._status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual4
            // 
            this.visual4.AutoEllipsis = true;
            this.visual4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual4.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.visual4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual4.Location = new System.Drawing.Point(3, 0);
            this.visual4.Name = "visual4";
            this.visual4.Size = new System.Drawing.Size(1021, 31);
            this.visual4.TabIndex = 0;
            this.visual4.Text = "Emergency Control";
            this.visual4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual7
            // 
            this.visual7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual7.ColumnCount = 3;
            this.visual7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.visual7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.visual7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.333F));
            this.visual7.Controls.Add(this.visual8, 0, 0);
            this.visual7.Controls.Add(this.visual13, 1, 0);
            this.visual7.Controls.Add(this.visual18, 2, 0);
            this.visual7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual7.Location = new System.Drawing.Point(18, 80);
            this.visual7.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.visual7.Name = "visual7";
            this.visual7.RowCount = 1;
            this.visual7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.visual7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.visual7.Size = new System.Drawing.Size(1010, 80);
            this.visual7.TabIndex = 1;
            // 
            // visual8
            // 
            this.visual8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual8.Controls.Add(this.visual9);
            this.visual8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual8.Location = new System.Drawing.Point(0, 0);
            this.visual8.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.visual8.Name = "visual8";
            this.visual8.Size = new System.Drawing.Size(331, 80);
            this.visual8.TabIndex = 0;
            // 
            // visual9
            // 
            this.visual9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual9.ColumnCount = 1;
            this.visual9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 311F));
            this.visual9.Controls.Add(this.visual10, 0, 0);
            this.visual9.Controls.Add(this._activeCount, 0, 1);
            this.visual9.Controls.Add(this.visual12, 0, 2);
            this.visual9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual9.Location = new System.Drawing.Point(0, 0);
            this.visual9.Name = "visual9";
            this.visual9.Padding = new System.Windows.Forms.Padding(14, 7, 12, 6);
            this.visual9.RowCount = 3;
            this.visual9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.visual9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.visual9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual9.Size = new System.Drawing.Size(329, 78);
            this.visual9.TabIndex = 0;
            // 
            // visual10
            // 
            this.visual10.AutoEllipsis = true;
            this.visual10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual10.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual10.Location = new System.Drawing.Point(17, 7);
            this.visual10.Name = "visual10";
            this.visual10.Size = new System.Drawing.Size(305, 20);
            this.visual10.TabIndex = 0;
            this.visual10.Text = "Active emergencies";
            this.visual10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _activeCount
            // 
            this._activeCount.AutoEllipsis = true;
            this._activeCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._activeCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this._activeCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._activeCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._activeCount.Location = new System.Drawing.Point(17, 27);
            this._activeCount.Name = "_activeCount";
            this._activeCount.Size = new System.Drawing.Size(305, 32);
            this._activeCount.TabIndex = 1;
            this._activeCount.Text = "—";
            this._activeCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual12
            // 
            this.visual12.AutoEllipsis = true;
            this.visual12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual12.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual12.Location = new System.Drawing.Point(17, 59);
            this.visual12.Name = "visual12";
            this.visual12.Size = new System.Drawing.Size(305, 13);
            this.visual12.TabIndex = 2;
            this.visual12.Text = "Broadcasts with pending delivery";
            this.visual12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual13
            // 
            this.visual13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual13.Controls.Add(this.visual14);
            this.visual13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual13.Location = new System.Drawing.Point(341, 0);
            this.visual13.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.visual13.Name = "visual13";
            this.visual13.Size = new System.Drawing.Size(326, 80);
            this.visual13.TabIndex = 1;
            // 
            // visual14
            // 
            this.visual14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual14.ColumnCount = 1;
            this.visual14.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 306F));
            this.visual14.Controls.Add(this.visual15, 0, 0);
            this.visual14.Controls.Add(this._onlineCount, 0, 1);
            this.visual14.Controls.Add(this.visual17, 0, 2);
            this.visual14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual14.Location = new System.Drawing.Point(0, 0);
            this.visual14.Name = "visual14";
            this.visual14.Padding = new System.Windows.Forms.Padding(14, 7, 12, 6);
            this.visual14.RowCount = 3;
            this.visual14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.visual14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.visual14.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual14.Size = new System.Drawing.Size(324, 78);
            this.visual14.TabIndex = 0;
            // 
            // visual15
            // 
            this.visual15.AutoEllipsis = true;
            this.visual15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual15.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual15.Location = new System.Drawing.Point(17, 7);
            this.visual15.Name = "visual15";
            this.visual15.Size = new System.Drawing.Size(300, 20);
            this.visual15.TabIndex = 0;
            this.visual15.Text = "Online devices";
            this.visual15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _onlineCount
            // 
            this._onlineCount.AutoEllipsis = true;
            this._onlineCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._onlineCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this._onlineCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._onlineCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._onlineCount.Location = new System.Drawing.Point(17, 27);
            this._onlineCount.Name = "_onlineCount";
            this._onlineCount.Size = new System.Drawing.Size(300, 32);
            this._onlineCount.TabIndex = 1;
            this._onlineCount.Text = "—";
            this._onlineCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual17
            // 
            this.visual17.AutoEllipsis = true;
            this.visual17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual17.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual17.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual17.Location = new System.Drawing.Point(17, 59);
            this.visual17.Name = "visual17";
            this.visual17.Size = new System.Drawing.Size(300, 13);
            this.visual17.TabIndex = 2;
            this.visual17.Text = "Registered in active rooms";
            this.visual17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual18
            // 
            this.visual18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual18.Controls.Add(this.visual19);
            this.visual18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual18.Location = new System.Drawing.Point(677, 0);
            this.visual18.Margin = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.visual18.Name = "visual18";
            this.visual18.Size = new System.Drawing.Size(333, 80);
            this.visual18.TabIndex = 2;
            // 
            // visual19
            // 
            this.visual19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual19.ColumnCount = 1;
            this.visual19.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 312F));
            this.visual19.Controls.Add(this.visual20, 0, 0);
            this.visual19.Controls.Add(this._offlineCount, 0, 1);
            this.visual19.Controls.Add(this.visual22, 0, 2);
            this.visual19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual19.Location = new System.Drawing.Point(0, 0);
            this.visual19.Name = "visual19";
            this.visual19.Padding = new System.Windows.Forms.Padding(14, 7, 12, 6);
            this.visual19.RowCount = 3;
            this.visual19.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.visual19.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.visual19.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual19.Size = new System.Drawing.Size(331, 78);
            this.visual19.TabIndex = 0;
            // 
            // visual20
            // 
            this.visual20.AutoEllipsis = true;
            this.visual20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual20.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.visual20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual20.Location = new System.Drawing.Point(17, 7);
            this.visual20.Name = "visual20";
            this.visual20.Size = new System.Drawing.Size(306, 20);
            this.visual20.TabIndex = 0;
            this.visual20.Text = "Offline devices";
            this.visual20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _offlineCount
            // 
            this._offlineCount.AutoEllipsis = true;
            this._offlineCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._offlineCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this._offlineCount.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._offlineCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._offlineCount.Location = new System.Drawing.Point(17, 27);
            this._offlineCount.Name = "_offlineCount";
            this._offlineCount.Size = new System.Drawing.Size(306, 32);
            this._offlineCount.TabIndex = 1;
            this._offlineCount.Text = "—";
            this._offlineCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual22
            // 
            this.visual22.AutoEllipsis = true;
            this.visual22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual22.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual22.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual22.Location = new System.Drawing.Point(17, 59);
            this.visual22.Name = "visual22";
            this.visual22.Size = new System.Drawing.Size(306, 13);
            this.visual22.TabIndex = 2;
            this.visual22.Text = "Registered in active rooms";
            this.visual22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual23
            // 
            this.visual23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.visual23.ColumnCount = 2;
            this.visual23.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53F));
            this.visual23.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 47F));
            this.visual23.Controls.Add(this.visual24, 0, 0);
            this.visual23.Controls.Add(this.visual39, 1, 0);
            this.visual23.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual23.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual23.Location = new System.Drawing.Point(21, 175);
            this.visual23.Name = "visual23";
            this.visual23.RowCount = 1;
            this.visual23.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 395F));
            this.visual23.Size = new System.Drawing.Size(1004, 395);
            this.visual23.TabIndex = 2;
            // 
            // visual24
            // 
            this.visual24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual24.Controls.Add(this.visual25);
            this.visual24.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual24.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual24.Location = new System.Drawing.Point(0, 0);
            this.visual24.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.visual24.Name = "visual24";
            this.visual24.Size = new System.Drawing.Size(526, 395);
            this.visual24.TabIndex = 0;
            // 
            // visual25
            // 
            this.visual25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual25.ColumnCount = 1;
            this.visual25.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 508F));
            this.visual25.Controls.Add(this.visual26, 0, 0);
            this.visual25.Controls.Add(this.visual27, 0, 1);
            this.visual25.Controls.Add(this.visual28, 0, 2);
            this.visual25.Controls.Add(this._singleRoom, 0, 3);
            this.visual25.Controls.Add(this._roomList, 0, 4);
            this.visual25.Controls.Add(this.visual34, 0, 5);
            this.visual25.Controls.Add(this._message, 0, 6);
            this.visual25.Controls.Add(this.visual36, 0, 7);
            this.visual25.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual25.Location = new System.Drawing.Point(0, 0);
            this.visual25.Name = "visual25";
            this.visual25.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.visual25.RowCount = 8;
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 19F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.visual25.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.visual25.Size = new System.Drawing.Size(524, 393);
            this.visual25.TabIndex = 0;
            // 
            // visual26
            // 
            this.visual26.AutoEllipsis = true;
            this.visual26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual26.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual26.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.visual26.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual26.Location = new System.Drawing.Point(17, 10);
            this.visual26.Name = "visual26";
            this.visual26.Size = new System.Drawing.Size(502, 30);
            this.visual26.TabIndex = 0;
            this.visual26.Text = "New Emergency Broadcast";
            this.visual26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual27
            // 
            this.visual27.AutoEllipsis = true;
            this.visual27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual27.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual27.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual27.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual27.Location = new System.Drawing.Point(17, 40);
            this.visual27.Name = "visual27";
            this.visual27.Size = new System.Drawing.Size(502, 19);
            this.visual27.TabIndex = 1;
            this.visual27.Text = "Select target recipients";
            this.visual27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual28
            // 
            this.visual28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual28.Controls.Add(this._singleMode);
            this.visual28.Controls.Add(this._selectedMode);
            this.visual28.Controls.Add(this._allMode);
            this.visual28.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual28.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual28.Location = new System.Drawing.Point(17, 62);
            this.visual28.Name = "visual28";
            this.visual28.Size = new System.Drawing.Size(502, 28);
            this.visual28.TabIndex = 2;
            this.visual28.WrapContents = false;
            // 
            // _singleMode
            // 
            this._singleMode.AutoSize = true;
            this._singleMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._singleMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._singleMode.Location = new System.Drawing.Point(0, 5);
            this._singleMode.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this._singleMode.Name = "_singleMode";
            this._singleMode.Size = new System.Drawing.Size(85, 17);
            this._singleMode.TabIndex = 0;
            this._singleMode.Text = "Single Room";
            this._singleMode.UseVisualStyleBackColor = false;
            // 
            // _selectedMode
            // 
            this._selectedMode.AutoSize = true;
            this._selectedMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._selectedMode.Checked = true;
            this._selectedMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._selectedMode.Location = new System.Drawing.Point(101, 5);
            this._selectedMode.Margin = new System.Windows.Forms.Padding(0, 5, 16, 0);
            this._selectedMode.Name = "_selectedMode";
            this._selectedMode.Size = new System.Drawing.Size(103, 17);
            this._selectedMode.TabIndex = 1;
            this._selectedMode.TabStop = true;
            this._selectedMode.Text = "Selected Rooms";
            this._selectedMode.UseVisualStyleBackColor = false;
            // 
            // _allMode
            // 
            this._allMode.AutoSize = true;
            this._allMode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._allMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._allMode.Location = new System.Drawing.Point(220, 5);
            this._allMode.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this._allMode.Name = "_allMode";
            this._allMode.Size = new System.Drawing.Size(72, 17);
            this._allMode.TabIndex = 2;
            this._allMode.Text = "All Rooms";
            this._allMode.UseVisualStyleBackColor = false;
            // 
            // _singleRoom
            // 
            this._singleRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._singleRoom.Dock = System.Windows.Forms.DockStyle.Fill;
            this._singleRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._singleRoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._singleRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._singleRoom.Location = new System.Drawing.Point(14, 95);
            this._singleRoom.Margin = new System.Windows.Forms.Padding(0, 2, 0, 6);
            this._singleRoom.Name = "_singleRoom";
            this._singleRoom.Size = new System.Drawing.Size(508, 23);
            this._singleRoom.TabIndex = 3;
            // 
            // _roomList
            // 
            this._roomList.AutoScroll = true;
            this._roomList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this._roomList.Dock = System.Windows.Forms.DockStyle.Fill;
            this._roomList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._roomList.Location = new System.Drawing.Point(17, 134);
            this._roomList.Name = "_roomList";
            this._roomList.Padding = new System.Windows.Forms.Padding(5);
            this._roomList.Size = new System.Drawing.Size(502, 122);
            this._roomList.TabIndex = 4;
            // 
            // visual34
            // 
            this.visual34.AutoEllipsis = true;
            this.visual34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual34.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual34.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.visual34.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.visual34.Location = new System.Drawing.Point(17, 259);
            this.visual34.Name = "visual34";
            this.visual34.Size = new System.Drawing.Size(502, 18);
            this.visual34.TabIndex = 5;
            this.visual34.Text = "Emergency message";
            this.visual34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _message
            // 
            this._message.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._message.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._message.Dock = System.Windows.Forms.DockStyle.Fill;
            this._message.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._message.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._message.Location = new System.Drawing.Point(14, 279);
            this._message.Margin = new System.Windows.Forms.Padding(0, 2, 0, 5);
            this._message.MaxLength = 500;
            this._message.Multiline = true;
            this._message.Name = "_message";
            this._message.Size = new System.Drawing.Size(508, 51);
            this._message.TabIndex = 6;
            this._message.Text = "Please remain calm. Follow administrator instructions.";
            // 
            // visual36
            // 
            this.visual36.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual36.ColumnCount = 2;
            this.visual36.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.visual36.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.visual36.Controls.Add(this._selectionNote, 0, 0);
            this.visual36.Controls.Add(this._send, 1, 0);
            this.visual36.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual36.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual36.Location = new System.Drawing.Point(17, 338);
            this.visual36.Name = "visual36";
            this.visual36.RowCount = 1;
            this.visual36.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.visual36.Size = new System.Drawing.Size(502, 40);
            this.visual36.TabIndex = 7;
            // 
            // _selectionNote
            // 
            this._selectionNote.AutoEllipsis = true;
            this._selectionNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._selectionNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this._selectionNote.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._selectionNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._selectionNote.Location = new System.Drawing.Point(3, 0);
            this._selectionNote.Name = "_selectionNote";
            this._selectionNote.Size = new System.Drawing.Size(234, 40);
            this._selectionNote.TabIndex = 0;
            this._selectionNote.Text = "Select a room to continue.";
            this._selectionNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _send
            // 
            this._send.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(164)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this._send.Dock = System.Windows.Forms.DockStyle.Fill;
            this._send.Enabled = false;
            this._send.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._send.FlatAppearance.BorderSize = 0;
            this._send.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._send.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._send.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._send.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._send.Location = new System.Drawing.Point(243, 3);
            this._send.Name = "_send";
            this._send.Size = new System.Drawing.Size(256, 34);
            this._send.TabIndex = 1;
            this._send.Text = "Send Emergency Broadcast";
            this._send.UseVisualStyleBackColor = false;
            // 
            // visual39
            // 
            this.visual39.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual39.Controls.Add(this.visual40);
            this.visual39.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual39.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual39.Location = new System.Drawing.Point(538, 0);
            this.visual39.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.visual39.Name = "visual39";
            this.visual39.Size = new System.Drawing.Size(466, 395);
            this.visual39.TabIndex = 1;
            // 
            // visual40
            // 
            this.visual40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual40.ColumnCount = 1;
            this.visual40.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 447F));
            this.visual40.Controls.Add(this.visual41, 0, 0);
            this.visual40.Controls.Add(this._monitorHeadline, 0, 1);
            this.visual40.Controls.Add(this.visual43, 0, 2);
            this.visual40.Controls.Add(this._monitorProgressText, 0, 3);
            this.visual40.Controls.Add(this._progress, 0, 4);
            this.visual40.Controls.Add(this._targetList, 0, 5);
            this.visual40.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual40.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual40.Location = new System.Drawing.Point(0, 0);
            this.visual40.Name = "visual40";
            this.visual40.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this.visual40.RowCount = 6;
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.visual40.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual40.Size = new System.Drawing.Size(464, 393);
            this.visual40.TabIndex = 0;
            // 
            // visual41
            // 
            this.visual41.AutoEllipsis = true;
            this.visual41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual41.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual41.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.visual41.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual41.Location = new System.Drawing.Point(17, 10);
            this.visual41.Name = "visual41";
            this.visual41.Size = new System.Drawing.Size(441, 30);
            this.visual41.TabIndex = 0;
            this.visual41.Text = "Broadcast Monitoring";
            this.visual41.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _monitorHeadline
            // 
            this._monitorHeadline.AutoEllipsis = true;
            this._monitorHeadline.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._monitorHeadline.Dock = System.Windows.Forms.DockStyle.Fill;
            this._monitorHeadline.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._monitorHeadline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._monitorHeadline.Location = new System.Drawing.Point(17, 40);
            this._monitorHeadline.Name = "_monitorHeadline";
            this._monitorHeadline.Size = new System.Drawing.Size(441, 33);
            this._monitorHeadline.TabIndex = 1;
            this._monitorHeadline.Text = "No emergency broadcasts";
            this._monitorHeadline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // visual43
            // 
            this.visual43.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual43.ColumnCount = 1;
            this.visual43.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 441F));
            this.visual43.Controls.Add(this._monitorMeta, 0, 0);
            this.visual43.Controls.Add(this._monitorMessage, 0, 1);
            this.visual43.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual43.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual43.Location = new System.Drawing.Point(17, 76);
            this.visual43.Name = "visual43";
            this.visual43.RowCount = 2;
            this.visual43.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.visual43.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.visual43.Size = new System.Drawing.Size(441, 48);
            this.visual43.TabIndex = 2;
            // 
            // _monitorMeta
            // 
            this._monitorMeta.AutoEllipsis = true;
            this._monitorMeta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._monitorMeta.Dock = System.Windows.Forms.DockStyle.Fill;
            this._monitorMeta.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._monitorMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._monitorMeta.Location = new System.Drawing.Point(3, 0);
            this._monitorMeta.Name = "_monitorMeta";
            this._monitorMeta.Size = new System.Drawing.Size(435, 25);
            this._monitorMeta.TabIndex = 0;
            this._monitorMeta.Text = "Create a broadcast to monitor delivery.";
            this._monitorMeta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _monitorMessage
            // 
            this._monitorMessage.AutoEllipsis = true;
            this._monitorMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._monitorMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this._monitorMessage.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._monitorMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._monitorMessage.Location = new System.Drawing.Point(3, 25);
            this._monitorMessage.Name = "_monitorMessage";
            this._monitorMessage.Size = new System.Drawing.Size(435, 27);
            this._monitorMessage.TabIndex = 1;
            this._monitorMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _monitorProgressText
            // 
            this._monitorProgressText.AutoEllipsis = true;
            this._monitorProgressText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._monitorProgressText.Dock = System.Windows.Forms.DockStyle.Fill;
            this._monitorProgressText.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._monitorProgressText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._monitorProgressText.Location = new System.Drawing.Point(17, 127);
            this._monitorProgressText.Name = "_monitorProgressText";
            this._monitorProgressText.Size = new System.Drawing.Size(441, 32);
            this._monitorProgressText.TabIndex = 3;
            this._monitorProgressText.Text = "Confirmed receipt: 0 / 0";
            this._monitorProgressText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _progress
            // 
            this._progress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._progress.Dock = System.Windows.Forms.DockStyle.Fill;
            this._progress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this._progress.Location = new System.Drawing.Point(14, 159);
            this._progress.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this._progress.Name = "_progress";
            this._progress.Size = new System.Drawing.Size(447, 11);
            this._progress.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this._progress.TabIndex = 4;
            // 
            // _targetList
            // 
            this._targetList.AutoScroll = true;
            this._targetList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._targetList.Dock = System.Windows.Forms.DockStyle.Fill;
            this._targetList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._targetList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._targetList.Location = new System.Drawing.Point(17, 178);
            this._targetList.Name = "_targetList";
            this._targetList.Size = new System.Drawing.Size(441, 200);
            this._targetList.TabIndex = 5;
            this._targetList.WrapContents = false;
            // 
            // visual49
            // 
            this.visual49.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual49.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.visual49.Controls.Add(this.visual50);
            this.visual49.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual49.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual49.Location = new System.Drawing.Point(18, 587);
            this.visual49.Margin = new System.Windows.Forms.Padding(0);
            this.visual49.Name = "visual49";
            this.visual49.Size = new System.Drawing.Size(1010, 235);
            this.visual49.TabIndex = 3;
            // 
            // visual50
            // 
            this.visual50.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual50.ColumnCount = 1;
            this.visual50.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.visual50.Controls.Add(this.visual51, 0, 0);
            this.visual50.Controls.Add(this._history, 0, 1);
            this.visual50.Controls.Add(this._pager, 0, 2);
            this.visual50.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual50.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.visual50.Location = new System.Drawing.Point(0, 0);
            this.visual50.Name = "visual50";
            this.visual50.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.visual50.RowCount = 3;
            this.visual50.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.visual50.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.visual50.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.visual50.Size = new System.Drawing.Size(1008, 233);
            this.visual50.TabIndex = 0;
            // 
            // visual51
            // 
            this.visual51.AutoEllipsis = true;
            this.visual51.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.visual51.Dock = System.Windows.Forms.DockStyle.Fill;
            this.visual51.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.visual51.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.visual51.Location = new System.Drawing.Point(15, 8);
            this.visual51.Name = "visual51";
            this.visual51.Size = new System.Drawing.Size(978, 28);
            this.visual51.TabIndex = 0;
            this.visual51.Text = "Recent Emergency Broadcast History";
            this.visual51.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _history
            // 
            this._history.AllowUserToAddRows = false;
            this._history.AllowUserToDeleteRows = false;
            this._history.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._history.AutoGenerateColumns = false;
            this._history.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._history.ColumnHeadersHeight = 40;
            this._history.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._history.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this._historyColumn0,
            this._historyColumn1,
            this._historyColumn2,
            this._historyColumn3,
            this._historyColumn4,
            this._historyColumn5});
            this._history.Dock = System.Windows.Forms.DockStyle.Fill;
            this._history.Location = new System.Drawing.Point(15, 39);
            this._history.MultiSelect = false;
            this._history.Name = "_history";
            this._history.ReadOnly = true;
            this._history.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this._history.RowTemplate.Height = 38;
            this._history.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._history.Size = new System.Drawing.Size(978, 147);
            this._history.StateCommon.Background.Color1 = System.Drawing.Color.White;
            this._history.StateCommon.Background.Color2 = System.Drawing.Color.White;
            this._history.StateCommon.Background.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this._history.StateCommon.BackStyle = Krypton.Toolkit.PaletteBackStyle.GridBackgroundList;
            this._history.StateCommon.DataCell.Border.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(228)))), ((int)(((byte)(234)))));
            this._history.StateCommon.DataCell.Border.Draw = Krypton.Toolkit.InheritBool.True;
            this._history.StateCommon.DataCell.Border.DrawBorders = Krypton.Toolkit.PaletteDrawBorders.Bottom;
            this._history.StateCommon.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.StateCommon.DataCell.Content.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._history.StateCommon.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this._history.StateCommon.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this._history.StateCommon.HeaderColumn.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this._history.StateCommon.HeaderColumn.Content.Color1 = System.Drawing.Color.White;
            this._history.StateCommon.HeaderColumn.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._history.StateCommon.HeaderColumn.Content.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this._history.StateCommon.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this._history.StateCommon.HeaderRow.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(60)))), ((int)(((byte)(78)))));
            this._history.StateCommon.HeaderRow.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this._history.StateCommon.HeaderRow.Content.Color1 = System.Drawing.Color.White;
            this._history.StateCommon.HeaderRow.Content.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._history.StateNormal.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.StateSelected.DataCell.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            this._history.StateSelected.DataCell.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(233)))), ((int)(((byte)(244)))));
            this._history.StateSelected.DataCell.Back.ColorStyle = Krypton.Toolkit.PaletteColorStyle.Solid;
            this._history.StateSelected.DataCell.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.StateTracking.HeaderColumn.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this._history.StateTracking.HeaderColumn.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this._history.StateTracking.HeaderColumn.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.StateTracking.HeaderRow.Back.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this._history.StateTracking.HeaderRow.Back.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this._history.StateTracking.HeaderRow.Content.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this._history.TabIndex = 1;
            // 
            // _historyColumn0
            // 
            this._historyColumn0.FillWeight = 16F;
            this._historyColumn0.HeaderText = "Broadcast ID";
            this._historyColumn0.Name = "_historyColumn0";
            this._historyColumn0.ReadOnly = true;
            // 
            // _historyColumn1
            // 
            this._historyColumn1.FillWeight = 23F;
            this._historyColumn1.HeaderText = "Target rooms";
            this._historyColumn1.Name = "_historyColumn1";
            this._historyColumn1.ReadOnly = true;
            // 
            // _historyColumn2
            // 
            this._historyColumn2.FillWeight = 19F;
            this._historyColumn2.HeaderText = "Date and time";
            this._historyColumn2.Name = "_historyColumn2";
            this._historyColumn2.ReadOnly = true;
            // 
            // _historyColumn3
            // 
            this._historyColumn3.FillWeight = 13F;
            this._historyColumn3.HeaderText = "Confirmed";
            this._historyColumn3.Name = "_historyColumn3";
            this._historyColumn3.ReadOnly = true;
            // 
            // _historyColumn4
            // 
            this._historyColumn4.FillWeight = 19F;
            this._historyColumn4.HeaderText = "Delivery status";
            this._historyColumn4.Name = "_historyColumn4";
            this._historyColumn4.ReadOnly = true;
            // 
            // _historyColumn5
            // 
            this._historyColumn5.FillWeight = 13F;
            this._historyColumn5.HeaderText = "";
            this._historyColumn5.Name = "_historyColumn5";
            this._historyColumn5.ReadOnly = true;
            this._historyColumn5.Text = "View details";
            this._historyColumn5.UseColumnTextForButtonValue = true;
            // 
            // _pager
            // 
            this._pager.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this._pager.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._pager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this._pager.Location = new System.Drawing.Point(15, 192);
            this._pager.Name = "_pager";
            this._pager.Size = new System.Drawing.Size(978, 30);
            this._pager.TabIndex = 2;
            // 
            // ucEmergencyControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Controls.Add(this._scrollHost);
            this.Name = "ucEmergencyControl";
            this.Size = new System.Drawing.Size(1069, 632);
            this._scrollHost.ResumeLayout(false);
            this._layout.ResumeLayout(false);
            this.visual3.ResumeLayout(false);
            this.visual7.ResumeLayout(false);
            this.visual8.ResumeLayout(false);
            this.visual9.ResumeLayout(false);
            this.visual13.ResumeLayout(false);
            this.visual14.ResumeLayout(false);
            this.visual18.ResumeLayout(false);
            this.visual19.ResumeLayout(false);
            this.visual23.ResumeLayout(false);
            this.visual24.ResumeLayout(false);
            this.visual25.ResumeLayout(false);
            this.visual25.PerformLayout();
            this.visual28.ResumeLayout(false);
            this.visual28.PerformLayout();
            this.visual36.ResumeLayout(false);
            this.visual39.ResumeLayout(false);
            this.visual40.ResumeLayout(false);
            this.visual43.ResumeLayout(false);
            this.visual49.ResumeLayout(false);
            this.visual50.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._history)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label visual5;
        private System.Windows.Forms.Label _status;
        private System.Windows.Forms.Panel visual49;
        private System.Windows.Forms.TableLayoutPanel visual50;
        private System.Windows.Forms.Label visual51;
        private Krypton.Toolkit.KryptonDataGridView _history;
        private System.Windows.Forms.DataGridViewTextBoxColumn _historyColumn0;
        private System.Windows.Forms.DataGridViewTextBoxColumn _historyColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn _historyColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn _historyColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn _historyColumn4;
        private System.Windows.Forms.DataGridViewButtonColumn _historyColumn5;
        private Controls.PaginationBar _pager;
    }
}
