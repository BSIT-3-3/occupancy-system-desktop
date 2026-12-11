namespace OccupancyMonitor.Forms
{
    partial class Dashboard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tablePage;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.TableLayoutPanel tableSummary;
        private OccupancyMonitor.Controls.DashboardMetricCard cardTotal;
        private OccupancyMonitor.Controls.DashboardMetricCard cardAvailable;
        private OccupancyMonitor.Controls.DashboardMetricCard cardOccupied;
        private OccupancyMonitor.Controls.DashboardMetricCard cardAssistance;
        private System.Windows.Forms.TableLayoutPanel tableSections;
        private System.Windows.Forms.TableLayoutPanel tableRoomsSection;
        private System.Windows.Forms.Label lblRoomsHeader;
        private System.Windows.Forms.FlowLayoutPanel flpRooms;
        private OccupancyMonitor.Controls.DashboardRoomCard roomCard1;
        private OccupancyMonitor.Controls.DashboardRoomCard roomCard2;
        private OccupancyMonitor.Controls.DashboardRoomCard roomCard3;
        private OccupancyMonitor.Controls.DashboardRoomCard roomCard4;
        private OccupancyMonitor.Controls.DashboardRoomCard roomCard5;
        private System.Windows.Forms.TableLayoutPanel tableActivitySection;
        private System.Windows.Forms.Label lblActivityHeader;
        private System.Windows.Forms.FlowLayoutPanel flpRecentActivity;
        private OccupancyMonitor.Controls.UcActivityItem activityPreview;
        private System.Windows.Forms.Label lblActivityMessage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.tablePage = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.tableSummary = new System.Windows.Forms.TableLayoutPanel();
            this.cardTotal = new OccupancyMonitor.Controls.DashboardMetricCard();
            this.cardAvailable = new OccupancyMonitor.Controls.DashboardMetricCard();
            this.cardOccupied = new OccupancyMonitor.Controls.DashboardMetricCard();
            this.cardAssistance = new OccupancyMonitor.Controls.DashboardMetricCard();
            this.tableSections = new System.Windows.Forms.TableLayoutPanel();
            this.tableRoomsSection = new System.Windows.Forms.TableLayoutPanel();
            this.lblRoomsHeader = new System.Windows.Forms.Label();
            this.flpRooms = new System.Windows.Forms.FlowLayoutPanel();
            this.roomCard2 = new OccupancyMonitor.Controls.DashboardRoomCard();
            this.roomCard3 = new OccupancyMonitor.Controls.DashboardRoomCard();
            this.roomCard4 = new OccupancyMonitor.Controls.DashboardRoomCard();
            this.roomCard5 = new OccupancyMonitor.Controls.DashboardRoomCard();
            this.roomCard1 = new OccupancyMonitor.Controls.DashboardRoomCard();
            this.tableActivitySection = new System.Windows.Forms.TableLayoutPanel();
            this.lblActivityHeader = new System.Windows.Forms.Label();
            this.flpRecentActivity = new System.Windows.Forms.FlowLayoutPanel();
            this.activityPreview = new OccupancyMonitor.Controls.UcActivityItem();
            this.lblActivityMessage = new System.Windows.Forms.Label();
            this.tablePage.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.tableSummary.SuspendLayout();
            this.tableSections.SuspendLayout();
            this.tableRoomsSection.SuspendLayout();
            this.flpRooms.SuspendLayout();
            this.tableActivitySection.SuspendLayout();
            this.flpRecentActivity.SuspendLayout();
            this.SuspendLayout();
            // 
            // tablePage
            // 
            this.tablePage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.tablePage.ColumnCount = 1;
            this.tablePage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePage.Controls.Add(this.pnlHeader, 0, 0);
            this.tablePage.Controls.Add(this.tableSummary, 0, 1);
            this.tablePage.Controls.Add(this.tableSections, 0, 2);
            this.tablePage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablePage.Location = new System.Drawing.Point(0, 0);
            this.tablePage.Margin = new System.Windows.Forms.Padding(0);
            this.tablePage.Name = "tablePage";
            this.tablePage.Padding = new System.Windows.Forms.Padding(20, 16, 20, 18);
            this.tablePage.RowCount = 3;
            this.tablePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.tablePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tablePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tablePage.Size = new System.Drawing.Size(1001, 642);
            this.tablePage.TabIndex = 0;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.lblPageDescription);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHeader.Location = new System.Drawing.Point(20, 16);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(961, 68);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(260, 32);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Monitoring Overview";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPageDescription.AutoEllipsis = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblPageDescription.Location = new System.Drawing.Point(2, 39);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(1661, 22);
            this.lblPageDescription.TabIndex = 1;
            this.lblPageDescription.Text = "Current room occupancy and system activity";
            // 
            // tableSummary
            // 
            this.tableSummary.ColumnCount = 4;
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableSummary.Controls.Add(this.cardTotal, 0, 0);
            this.tableSummary.Controls.Add(this.cardAvailable, 1, 0);
            this.tableSummary.Controls.Add(this.cardOccupied, 2, 0);
            this.tableSummary.Controls.Add(this.cardAssistance, 3, 0);
            this.tableSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSummary.Location = new System.Drawing.Point(20, 84);
            this.tableSummary.Margin = new System.Windows.Forms.Padding(0);
            this.tableSummary.Name = "tableSummary";
            this.tableSummary.RowCount = 1;
            this.tableSummary.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSummary.Size = new System.Drawing.Size(961, 120);
            this.tableSummary.TabIndex = 1;
            // 
            // cardTotal
            // 
            this.cardTotal.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this.cardTotal.BackColor = System.Drawing.Color.White;
            this.cardTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardTotal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardTotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cardTotal.Location = new System.Drawing.Point(0, 0);
            this.cardTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardTotal.MetricIcon = global::OccupancyMonitor.Properties.Resources.home_2_bold_duotone;
            this.cardTotal.MetricTitle = "Total Rooms";
            this.cardTotal.MetricValue = "—";
            this.cardTotal.Name = "cardTotal";
            this.cardTotal.Size = new System.Drawing.Size(228, 120);
            this.cardTotal.TabIndex = 0;
            // 
            // cardAvailable
            // 
            this.cardAvailable.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(112)))), ((int)(((byte)(84)))));
            this.cardAvailable.BackColor = System.Drawing.Color.White;
            this.cardAvailable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAvailable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAvailable.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cardAvailable.Location = new System.Drawing.Point(240, 0);
            this.cardAvailable.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardAvailable.MetricIcon = ((System.Drawing.Image)(resources.GetObject("cardAvailable.MetricIcon")));
            this.cardAvailable.MetricSymbol = OccupancyMonitor.Controls.DashboardIconKind.Available;
            this.cardAvailable.MetricTitle = "Available";
            this.cardAvailable.MetricValue = "—";
            this.cardAvailable.Name = "cardAvailable";
            this.cardAvailable.Size = new System.Drawing.Size(228, 120);
            this.cardAvailable.TabIndex = 1;
            // 
            // cardOccupied
            // 
            this.cardOccupied.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(103)))), ((int)(((byte)(30)))));
            this.cardOccupied.BackColor = System.Drawing.Color.White;
            this.cardOccupied.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardOccupied.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardOccupied.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cardOccupied.Location = new System.Drawing.Point(480, 0);
            this.cardOccupied.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardOccupied.MetricIcon = ((System.Drawing.Image)(resources.GetObject("cardOccupied.MetricIcon")));
            this.cardOccupied.MetricSymbol = OccupancyMonitor.Controls.DashboardIconKind.Occupied;
            this.cardOccupied.MetricTitle = "Occupied";
            this.cardOccupied.MetricValue = "—";
            this.cardOccupied.Name = "cardOccupied";
            this.cardOccupied.Size = new System.Drawing.Size(228, 120);
            this.cardOccupied.TabIndex = 2;
            // 
            // cardAssistance
            // 
            this.cardAssistance.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(164)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this.cardAssistance.BackColor = System.Drawing.Color.White;
            this.cardAssistance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cardAssistance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardAssistance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cardAssistance.Location = new System.Drawing.Point(720, 0);
            this.cardAssistance.Margin = new System.Windows.Forms.Padding(0);
            this.cardAssistance.MetricIcon = ((System.Drawing.Image)(resources.GetObject("cardAssistance.MetricIcon")));
            this.cardAssistance.MetricSymbol = OccupancyMonitor.Controls.DashboardIconKind.Alert;
            this.cardAssistance.MetricTitle = "Assistance";
            this.cardAssistance.MetricValue = "—";
            this.cardAssistance.Name = "cardAssistance";
            this.cardAssistance.Size = new System.Drawing.Size(241, 120);
            this.cardAssistance.TabIndex = 3;
            // 
            // tableSections
            // 
            this.tableSections.ColumnCount = 2;
            this.tableSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableSections.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableSections.Controls.Add(this.tableRoomsSection, 0, 0);
            this.tableSections.Controls.Add(this.tableActivitySection, 1, 0);
            this.tableSections.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableSections.Location = new System.Drawing.Point(20, 218);
            this.tableSections.Margin = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.tableSections.Name = "tableSections";
            this.tableSections.RowCount = 1;
            this.tableSections.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableSections.Size = new System.Drawing.Size(961, 406);
            this.tableSections.TabIndex = 2;
            // 
            // tableRoomsSection
            // 
            this.tableRoomsSection.BackColor = System.Drawing.Color.White;
            this.tableRoomsSection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableRoomsSection.ColumnCount = 1;
            this.tableRoomsSection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRoomsSection.Controls.Add(this.lblRoomsHeader, 0, 0);
            this.tableRoomsSection.Controls.Add(this.flpRooms, 0, 1);
            this.tableRoomsSection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableRoomsSection.Location = new System.Drawing.Point(0, 0);
            this.tableRoomsSection.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.tableRoomsSection.Name = "tableRoomsSection";
            this.tableRoomsSection.RowCount = 2;
            this.tableRoomsSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableRoomsSection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableRoomsSection.Size = new System.Drawing.Size(564, 406);
            this.tableRoomsSection.TabIndex = 0;
            // 
            // lblRoomsHeader
            // 
            this.lblRoomsHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoomsHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRoomsHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.lblRoomsHeader.Location = new System.Drawing.Point(3, 0);
            this.lblRoomsHeader.Name = "lblRoomsHeader";
            this.lblRoomsHeader.Padding = new System.Windows.Forms.Padding(14, 9, 0, 0);
            this.lblRoomsHeader.Size = new System.Drawing.Size(556, 42);
            this.lblRoomsHeader.TabIndex = 0;
            this.lblRoomsHeader.Text = "Room Overview";
            // 
            // flpRooms
            // 
            this.flpRooms.AutoScroll = true;
            this.flpRooms.BackColor = System.Drawing.Color.White;
            this.flpRooms.Controls.Add(this.roomCard2);
            this.flpRooms.Controls.Add(this.roomCard3);
            this.flpRooms.Controls.Add(this.roomCard4);
            this.flpRooms.Controls.Add(this.roomCard5);
            this.flpRooms.Controls.Add(this.roomCard1);
            this.flpRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpRooms.Location = new System.Drawing.Point(0, 42);
            this.flpRooms.Margin = new System.Windows.Forms.Padding(0);
            this.flpRooms.Name = "flpRooms";
            this.flpRooms.Padding = new System.Windows.Forms.Padding(14, 4, 4, 8);
            this.flpRooms.Size = new System.Drawing.Size(562, 362);
            this.flpRooms.TabIndex = 1;
            // 
            // roomCard2
            // 
            this.roomCard2.BackColor = System.Drawing.Color.White;
            this.roomCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roomCard2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roomCard2.Location = new System.Drawing.Point(14, 4);
            this.roomCard2.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.roomCard2.Name = "roomCard2";
            this.roomCard2.RoomTitle = "Room";
            this.roomCard2.Size = new System.Drawing.Size(190, 88);
            this.roomCard2.StatusBackground = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.roomCard2.StatusColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.roomCard2.StatusText = "Status";
            this.roomCard2.TabIndex = 1;
            // 
            // roomCard3
            // 
            this.roomCard3.BackColor = System.Drawing.Color.White;
            this.roomCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roomCard3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roomCard3.Location = new System.Drawing.Point(214, 4);
            this.roomCard3.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.roomCard3.Name = "roomCard3";
            this.roomCard3.RoomTitle = "Room";
            this.roomCard3.Size = new System.Drawing.Size(190, 88);
            this.roomCard3.StatusBackground = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.roomCard3.StatusColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.roomCard3.StatusText = "Status";
            this.roomCard3.TabIndex = 2;
            // 
            // roomCard4
            // 
            this.roomCard4.BackColor = System.Drawing.Color.White;
            this.roomCard4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roomCard4.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roomCard4.Location = new System.Drawing.Point(14, 102);
            this.roomCard4.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.roomCard4.Name = "roomCard4";
            this.roomCard4.RoomTitle = "Room";
            this.roomCard4.Size = new System.Drawing.Size(190, 88);
            this.roomCard4.StatusBackground = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.roomCard4.StatusColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.roomCard4.StatusText = "Status";
            this.roomCard4.TabIndex = 3;
            // 
            // roomCard5
            // 
            this.roomCard5.BackColor = System.Drawing.Color.White;
            this.roomCard5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roomCard5.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roomCard5.Location = new System.Drawing.Point(214, 102);
            this.roomCard5.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.roomCard5.Name = "roomCard5";
            this.roomCard5.RoomTitle = "Room";
            this.roomCard5.Size = new System.Drawing.Size(190, 88);
            this.roomCard5.StatusBackground = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.roomCard5.StatusColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.roomCard5.StatusText = "Status";
            this.roomCard5.TabIndex = 4;
            // 
            // roomCard1
            // 
            this.roomCard1.BackColor = System.Drawing.Color.White;
            this.roomCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.roomCard1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.roomCard1.Location = new System.Drawing.Point(14, 200);
            this.roomCard1.Margin = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.roomCard1.Name = "roomCard1";
            this.roomCard1.RoomTitle = "Room";
            this.roomCard1.Size = new System.Drawing.Size(190, 88);
            this.roomCard1.StatusBackground = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.roomCard1.StatusColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.roomCard1.StatusText = "Status";
            this.roomCard1.TabIndex = 0;
            this.roomCard1.Load += new System.EventHandler(this.roomCard1_Load);
            // 
            // tableActivitySection
            // 
            this.tableActivitySection.BackColor = System.Drawing.Color.White;
            this.tableActivitySection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tableActivitySection.ColumnCount = 1;
            this.tableActivitySection.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActivitySection.Controls.Add(this.lblActivityHeader, 0, 0);
            this.tableActivitySection.Controls.Add(this.flpRecentActivity, 0, 1);
            this.tableActivitySection.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableActivitySection.Location = new System.Drawing.Point(576, 0);
            this.tableActivitySection.Margin = new System.Windows.Forms.Padding(0);
            this.tableActivitySection.Name = "tableActivitySection";
            this.tableActivitySection.RowCount = 2;
            this.tableActivitySection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tableActivitySection.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableActivitySection.Size = new System.Drawing.Size(385, 406);
            this.tableActivitySection.TabIndex = 1;
            // 
            // lblActivityHeader
            // 
            this.lblActivityHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblActivityHeader.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblActivityHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(50)))), ((int)(((byte)(61)))));
            this.lblActivityHeader.Location = new System.Drawing.Point(3, 0);
            this.lblActivityHeader.Name = "lblActivityHeader";
            this.lblActivityHeader.Padding = new System.Windows.Forms.Padding(14, 9, 0, 0);
            this.lblActivityHeader.Size = new System.Drawing.Size(377, 42);
            this.lblActivityHeader.TabIndex = 0;
            this.lblActivityHeader.Text = "Recent Activity";
            // 
            // flpRecentActivity
            // 
            this.flpRecentActivity.AutoScroll = true;
            this.flpRecentActivity.BackColor = System.Drawing.Color.White;
            this.flpRecentActivity.Controls.Add(this.activityPreview);
            this.flpRecentActivity.Controls.Add(this.lblActivityMessage);
            this.flpRecentActivity.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpRecentActivity.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpRecentActivity.Location = new System.Drawing.Point(0, 42);
            this.flpRecentActivity.Margin = new System.Windows.Forms.Padding(0);
            this.flpRecentActivity.Name = "flpRecentActivity";
            this.flpRecentActivity.Padding = new System.Windows.Forms.Padding(8, 4, 8, 8);
            this.flpRecentActivity.Size = new System.Drawing.Size(383, 362);
            this.flpRecentActivity.TabIndex = 1;
            this.flpRecentActivity.WrapContents = false;
            this.flpRecentActivity.SizeChanged += new System.EventHandler(this.flpRecentActivity_SizeChanged);
            // 
            // activityPreview
            // 
            this.activityPreview.AccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(126)))));
            this.activityPreview.ActivityIcon = ((System.Drawing.Image)(resources.GetObject("activityPreview.ActivityIcon")));
            this.activityPreview.ActivityTitle = "Activity title";
            this.activityPreview.BackColor = System.Drawing.Color.White;
            this.activityPreview.Description = "Short description";
            this.activityPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.activityPreview.Location = new System.Drawing.Point(8, 4);
            this.activityPreview.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.activityPreview.Name = "activityPreview";
            this.activityPreview.Size = new System.Drawing.Size(308, 66);
            this.activityPreview.TabIndex = 0;
            this.activityPreview.Timestamp = "Time";
            this.activityPreview.Load += new System.EventHandler(this.activityPreview_Load);
            // 
            // lblActivityMessage
            // 
            this.lblActivityMessage.AutoSize = true;
            this.lblActivityMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this.lblActivityMessage.Location = new System.Drawing.Point(16, 85);
            this.lblActivityMessage.Margin = new System.Windows.Forms.Padding(8, 10, 8, 0);
            this.lblActivityMessage.Name = "lblActivityMessage";
            this.lblActivityMessage.Size = new System.Drawing.Size(100, 15);
            this.lblActivityMessage.TabIndex = 1;
            this.lblActivityMessage.Text = "No recent activity";
            this.lblActivityMessage.Visible = false;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.Controls.Add(this.tablePage);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Dashboard";
            this.Size = new System.Drawing.Size(1001, 642);
            this.Load += new System.EventHandler(this.Dashboard_Load);
            this.tablePage.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tableSummary.ResumeLayout(false);
            this.tableSections.ResumeLayout(false);
            this.tableRoomsSection.ResumeLayout(false);
            this.flpRooms.ResumeLayout(false);
            this.tableActivitySection.ResumeLayout(false);
            this.flpRecentActivity.ResumeLayout(false);
            this.flpRecentActivity.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}
