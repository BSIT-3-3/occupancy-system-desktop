namespace OccupancyMonitor
{
    partial class MainForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.kplNavBar = new Krypton.Toolkit.KryptonPanel();
            this.flpNavigation = new System.Windows.Forms.FlowLayoutPanel();
            this.kbtnDashboard = new Krypton.Toolkit.KryptonButton();
            this.btnRoomManagement = new Krypton.Toolkit.KryptonButton();
            this.kbtnAssistance = new Krypton.Toolkit.KryptonButton();
            this.btnDevice = new Krypton.Toolkit.KryptonButton();
            this.pnlThingsSubmenu = new Krypton.Toolkit.KryptonPanel();
            this.btnDeviceManagement = new Krypton.Toolkit.KryptonButton();
            this.btnDeviceMonitoring = new Krypton.Toolkit.KryptonButton();
            this.kbtnEmergency = new Krypton.Toolkit.KryptonButton();
            this.kbtnUserManagement = new Krypton.Toolkit.KryptonButton();
            this.kpl = new Krypton.Toolkit.KryptonPanel();
            this.navLogo = new System.Windows.Forms.PictureBox();
            this.tsTop = new System.Windows.Forms.ToolStrip();
            this._breadcrumb = new System.Windows.Forms.ToolStripLabel();
            this._notificationCountLabel = new System.Windows.Forms.ToolStripLabel();
            this._notificationBell = new System.Windows.Forms.ToolStripButton();
            this._notificationPopup = new System.Windows.Forms.Panel();
            this._notificationCenter = new OccupancyMonitor.Controls.NotificationCenter();
            this.plContent = new System.Windows.Forms.Panel();
            this.dashboard1 = new OccupancyMonitor.Forms.Dashboard();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.lblConnection = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.lblTotal = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.lblActive = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.lbl = new System.Windows.Forms.ToolStripLabel();
            this.lblInactive = new System.Windows.Forms.ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)(this.kplNavBar)).BeginInit();
            this.kplNavBar.SuspendLayout();
            this.flpNavigation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlThingsSubmenu)).BeginInit();
            this.pnlThingsSubmenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.navLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kpl)).BeginInit();
            this.tsTop.SuspendLayout();
            this._notificationPopup.SuspendLayout();
            this.plContent.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // kplNavBar
            // 
            this.kplNavBar.Controls.Add(this.flpNavigation);
            this.kplNavBar.Controls.Add(this.kpl);
            this.kplNavBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.kplNavBar.Location = new System.Drawing.Point(0, 0);
            this.kplNavBar.Name = "kplNavBar";
            this.kplNavBar.StateCommon.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kplNavBar.Size = new System.Drawing.Size(187, 647);
            this.kplNavBar.TabIndex = 4;
            // 
            // flpNavigation
            // 
            this.flpNavigation.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpNavigation.Controls.Add(this.kbtnDashboard);
            this.flpNavigation.Controls.Add(this.btnRoomManagement);
            this.flpNavigation.Controls.Add(this.kbtnAssistance);
            this.flpNavigation.Controls.Add(this.btnDevice);
            this.flpNavigation.Controls.Add(this.pnlThingsSubmenu);
            this.flpNavigation.Controls.Add(this.kbtnEmergency);
            this.flpNavigation.Controls.Add(this.kbtnUserManagement);
            this.flpNavigation.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpNavigation.Location = new System.Drawing.Point(0, 124);
            this.flpNavigation.Margin = new System.Windows.Forms.Padding(0);
            this.flpNavigation.Name = "flpNavigation";
            this.flpNavigation.BackColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.flpNavigation.Size = new System.Drawing.Size(187, 523);
            this.flpNavigation.TabIndex = 1;
            // 
            // kbtnDashboard
            // 
            this.kbtnDashboard.CausesValidation = false;
            this.kbtnDashboard.Location = new System.Drawing.Point(0, 0);
            this.kbtnDashboard.Margin = new System.Windows.Forms.Padding(0);
            this.kbtnDashboard.Name = "kbtnDashboard";
            this.kbtnDashboard.Size = new System.Drawing.Size(187, 45);
            this.kbtnDashboard.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kbtnDashboard.StateCommon.Border.Rounding = 0F;
            this.kbtnDashboard.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnDashboard.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnDashboard.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.kbtnDashboard.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnDashboard.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnDashboard.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.kbtnDashboard.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.kbtnDashboard.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnDashboard.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnDashboard.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnDashboard.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnDashboard.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.kbtnDashboard.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnDashboard.TabIndex = 6;
            this.kbtnDashboard.Values.Text = "Dashboard";
            this.kbtnDashboard.Click += new System.EventHandler(this.kbtnDashboard_Click);
            // 
            // btnRoomManagement
            // 
            this.btnRoomManagement.CausesValidation = false;
            this.btnRoomManagement.Location = new System.Drawing.Point(0, 45);
            this.btnRoomManagement.Margin = new System.Windows.Forms.Padding(0);
            this.btnRoomManagement.Name = "btnRoomManagement";
            this.btnRoomManagement.Size = new System.Drawing.Size(187, 45);
            this.btnRoomManagement.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnRoomManagement.StateCommon.Border.Rounding = 0F;
            this.btnRoomManagement.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnRoomManagement.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnRoomManagement.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnRoomManagement.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnRoomManagement.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnRoomManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.btnRoomManagement.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.btnRoomManagement.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.btnRoomManagement.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.btnRoomManagement.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnRoomManagement.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnRoomManagement.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.btnRoomManagement.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnRoomManagement.TabIndex = 10;
            this.btnRoomManagement.Values.Text = "Rooms";
            this.btnRoomManagement.Click += new System.EventHandler(this.btnRoomManagement_Click);
            // 
            // kbtnAssistance
            // 
            this.kbtnAssistance.CausesValidation = false;
            this.kbtnAssistance.Location = new System.Drawing.Point(0, 90);
            this.kbtnAssistance.Margin = new System.Windows.Forms.Padding(0);
            this.kbtnAssistance.Name = "kbtnAssistance";
            this.kbtnAssistance.Size = new System.Drawing.Size(187, 45);
            this.kbtnAssistance.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kbtnAssistance.StateCommon.Border.Rounding = 0F;
            this.kbtnAssistance.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnAssistance.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnAssistance.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.kbtnAssistance.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnAssistance.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnAssistance.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.kbtnAssistance.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.kbtnAssistance.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnAssistance.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnAssistance.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnAssistance.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnAssistance.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.kbtnAssistance.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnAssistance.TabIndex = 7;
            this.kbtnAssistance.Values.Text = "Assistance";
            // 
            // btnDevice
            // 
            this.btnDevice.CausesValidation = false;
            this.btnDevice.Location = new System.Drawing.Point(0, 135);
            this.btnDevice.Margin = new System.Windows.Forms.Padding(0);
            this.btnDevice.Name = "btnDevice";
            this.btnDevice.Size = new System.Drawing.Size(187, 45);
            this.btnDevice.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnDevice.StateCommon.Border.Rounding = 0F;
            this.btnDevice.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnDevice.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnDevice.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnDevice.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnDevice.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnDevice.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.btnDevice.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.btnDevice.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.btnDevice.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.btnDevice.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.btnDevice.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnDevice.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.btnDevice.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDevice.TabIndex = 7;
            this.btnDevice.Values.Text = "Devices";
            this.btnDevice.Click += new System.EventHandler(this.btnDevice_Click);
            // 
            // pnlThingsSubmenu
            // 
            this.pnlThingsSubmenu.Controls.Add(this.btnDeviceManagement);
            this.pnlThingsSubmenu.Controls.Add(this.btnDeviceMonitoring);
            this.pnlThingsSubmenu.Location = new System.Drawing.Point(0, 180);
            this.pnlThingsSubmenu.Margin = new System.Windows.Forms.Padding(0);
            this.pnlThingsSubmenu.Name = "pnlThingsSubmenu";
            this.pnlThingsSubmenu.Size = new System.Drawing.Size(187, 10);
            this.pnlThingsSubmenu.TabIndex = 1;
            this.pnlThingsSubmenu.Visible = false;
            // 
            // btnDeviceManagement
            // 
            this.btnDeviceManagement.CausesValidation = false;
            this.btnDeviceManagement.Location = new System.Drawing.Point(0, 0);
            this.btnDeviceManagement.Margin = new System.Windows.Forms.Padding(0);
            this.btnDeviceManagement.Name = "btnDeviceManagement";
            this.btnDeviceManagement.Size = new System.Drawing.Size(187, 45);
            this.btnDeviceManagement.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnDeviceManagement.StateCommon.Border.Rounding = 0F;
            this.btnDeviceManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnDeviceManagement.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDeviceManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDeviceManagement.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDeviceManagement.TabIndex = 11;
            this.btnDeviceManagement.Values.Text = "Device Management";
            this.btnDeviceManagement.Click += new System.EventHandler(this.btnDeviceManagement_Click);
            // 
            // btnDeviceMonitoring
            // 
            this.btnDeviceMonitoring.CausesValidation = false;
            this.btnDeviceMonitoring.Location = new System.Drawing.Point(0, 45);
            this.btnDeviceMonitoring.Margin = new System.Windows.Forms.Padding(0);
            this.btnDeviceMonitoring.Name = "btnDeviceMonitoring";
            this.btnDeviceMonitoring.Size = new System.Drawing.Size(187, 45);
            this.btnDeviceMonitoring.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.btnDeviceMonitoring.StateCommon.Border.Rounding = 0F;
            this.btnDeviceMonitoring.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.btnDeviceMonitoring.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDeviceMonitoring.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDeviceMonitoring.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.btnDeviceMonitoring.TabIndex = 12;
            this.btnDeviceMonitoring.Values.Text = "Device Monitoring";
            this.btnDeviceMonitoring.Click += new System.EventHandler(this.btnDeviceMonitoring_Click);
            // 
            // kbtnEmergency
            // 
            this.kbtnEmergency.CausesValidation = false;
            this.kbtnEmergency.Location = new System.Drawing.Point(0, 190);
            this.kbtnEmergency.Margin = new System.Windows.Forms.Padding(0);
            this.kbtnEmergency.Name = "kbtnEmergency";
            this.kbtnEmergency.Size = new System.Drawing.Size(187, 45);
            this.kbtnEmergency.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kbtnEmergency.StateCommon.Border.Rounding = 0F;
            this.kbtnEmergency.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnEmergency.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnEmergency.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.kbtnEmergency.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnEmergency.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnEmergency.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.kbtnEmergency.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.kbtnEmergency.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnEmergency.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnEmergency.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnEmergency.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnEmergency.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.kbtnEmergency.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnEmergency.TabIndex = 8;
            this.kbtnEmergency.Values.Text = "Emergency Control";
            this.kbtnEmergency.Click += new System.EventHandler(this.kbtnEmergency_Click);
            // 
            // kbtnUserManagement
            // 
            this.kbtnUserManagement.CausesValidation = false;
            this.kbtnUserManagement.Location = new System.Drawing.Point(0, 235);
            this.kbtnUserManagement.Margin = new System.Windows.Forms.Padding(0);
            this.kbtnUserManagement.Name = "kbtnUserManagement";
            this.kbtnUserManagement.Size = new System.Drawing.Size(187, 45);
            this.kbtnUserManagement.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.kbtnUserManagement.StateCommon.Border.Rounding = 0F;
            this.kbtnUserManagement.StateCommon.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnUserManagement.StateCommon.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateCommon.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnUserManagement.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.kbtnUserManagement.StateCommon.Content.ShortText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnUserManagement.StateCommon.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnUserManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateCommon.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Back.Color1 = System.Drawing.Color.CornflowerBlue;
            this.kbtnUserManagement.StateTracking.Back.Color2 = System.Drawing.Color.Transparent;
            this.kbtnUserManagement.StateTracking.Back.ColorAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnUserManagement.StateTracking.Content.LongText.ImageAlign = Krypton.Toolkit.PaletteRectangleAlign.Control;
            this.kbtnUserManagement.StateTracking.Content.LongText.MultiLine = Krypton.Toolkit.InheritBool.True;
            this.kbtnUserManagement.StateTracking.Content.LongText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Content.LongText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Content.LongText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Content.Padding = new System.Windows.Forms.Padding(10, 15, 10, 10);
            this.kbtnUserManagement.StateTracking.Content.ShortText.MultiLineH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Content.ShortText.Prefix = Krypton.Toolkit.PaletteTextHotkeyPrefix.None;
            this.kbtnUserManagement.StateTracking.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.StateTracking.Content.ShortText.TextV = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.kbtnUserManagement.TabIndex = 9;
            this.kbtnUserManagement.TabStop = false;
            this.kbtnUserManagement.Values.Text = "Users";
            this.kbtnUserManagement.Click += new System.EventHandler(this.kbtnUserManagement_Click);
            // Shared navigation palette and spacing
            this.kbtnDashboard.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnDashboard.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnDashboard.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.kbtnDashboard.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnDashboard.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.kbtnDashboard.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnRoomManagement.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnRoomManagement.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnRoomManagement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnRoomManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnRoomManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.btnRoomManagement.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.kbtnAssistance.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnAssistance.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnAssistance.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.kbtnAssistance.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnAssistance.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.kbtnAssistance.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnDevice.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDevice.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDevice.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDevice.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnDevice.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.btnDevice.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnDeviceManagement.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDeviceManagement.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDeviceManagement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDeviceManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnDeviceManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(28, 0, 10, 0);
            this.btnDeviceManagement.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnDeviceMonitoring.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDeviceMonitoring.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.btnDeviceMonitoring.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.btnDeviceMonitoring.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.btnDeviceMonitoring.StateCommon.Content.Padding = new System.Windows.Forms.Padding(28, 0, 10, 0);
            this.btnDeviceMonitoring.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.kbtnEmergency.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnEmergency.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnEmergency.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.kbtnEmergency.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnEmergency.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.kbtnEmergency.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            this.kbtnUserManagement.StateCommon.Back.Color1 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnUserManagement.StateCommon.Back.Color2 = System.Drawing.Color.FromArgb(39, 60, 78);
            this.kbtnUserManagement.StateCommon.Content.ShortText.Color1 = System.Drawing.Color.White;
            this.kbtnUserManagement.StateCommon.Content.ShortText.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.kbtnUserManagement.StateCommon.Content.Padding = new System.Windows.Forms.Padding(18, 0, 10, 0);
            this.kbtnUserManagement.StateTracking.Back.Color1 = System.Drawing.Color.FromArgb(45, 96, 126);
            // 
            // kpl
            // 
            this.kpl.Dock = System.Windows.Forms.DockStyle.Top;
            this.kpl.Controls.Add(this.navLogo);
            this.kpl.Location = new System.Drawing.Point(0, 0);
            this.kpl.Name = "kpl";
            this.kpl.StateCommon.Color1 = System.Drawing.Color.White;
            this.kpl.Size = new System.Drawing.Size(187, 124);
            this.kpl.TabIndex = 0;
            // navLogo
            this.navLogo.BackColor = System.Drawing.Color.White;
            this.navLogo.Image = global::OccupancyMonitor.Properties.Resources.OccupancyMonitorLogo;
            this.navLogo.Location = new System.Drawing.Point(8, 18);
            this.navLogo.Name = "navLogo";
            this.navLogo.Size = new System.Drawing.Size(171, 88);
            this.navLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.navLogo.TabStop = false;
            // 
            // tsTop
            // 
            this.tsTop.AutoSize = false;
            this.tsTop.BackColor = System.Drawing.Color.White;
            this.tsTop.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tsTop.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsTop.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._breadcrumb,
            this._notificationCountLabel,
            this._notificationBell});
            this.tsTop.Location = new System.Drawing.Point(187, 0);
            this.tsTop.Name = "tsTop";
            this.tsTop.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.tsTop.Size = new System.Drawing.Size(1138, 48);
            this.tsTop.TabIndex = 5;
            this.tsTop.Text = "Application header";
            // 
            // _breadcrumb
            // 
            this._breadcrumb.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._breadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(118)))), ((int)(((byte)(130)))));
            this._breadcrumb.Name = "_breadcrumb";
            this._breadcrumb.Size = new System.Drawing.Size(135, 45);
            this._breadcrumb.Text = "Monitoring / Dashboard";
            // 
            // _notificationCountLabel
            // 
            this._notificationCountLabel.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this._notificationCountLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._notificationCountLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(164)))), ((int)(((byte)(63)))), ((int)(((byte)(70)))));
            this._notificationCountLabel.Name = "_notificationCountLabel";
            this._notificationCountLabel.Size = new System.Drawing.Size(13, 45);
            this._notificationCountLabel.Text = "0";
            this._notificationCountLabel.Visible = false;
            // 
            // _notificationBell
            // 
            this._notificationBell.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this._notificationBell.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._notificationBell.Image = global::OccupancyMonitor.Properties.Resources.bell_bold_duotone;
            this._notificationBell.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this._notificationBell.Name = "_notificationBell";
            this._notificationBell.Size = new System.Drawing.Size(68, 45);
            this._notificationBell.Text = "Notifications";
            this._notificationBell.Click += new System.EventHandler(this._notificationBell_Click);
            // 
            // _notificationPopup
            // 
            this._notificationPopup.BackColor = System.Drawing.Color.White;
            this._notificationPopup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._notificationPopup.Controls.Add(this._notificationCenter);
            this._notificationPopup.Location = new System.Drawing.Point(961, 52);
            this._notificationPopup.Name = "_notificationPopup";
            this._notificationPopup.Size = new System.Drawing.Size(350, 304);
            this._notificationPopup.TabIndex = 7;
            // 
            // _notificationCenter
            // 
            this._notificationCenter.BackColor = System.Drawing.Color.White;
            this._notificationCenter.Dock = System.Windows.Forms.DockStyle.Fill;
            this._notificationCenter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._notificationCenter.Location = new System.Drawing.Point(0, 0);
            this._notificationCenter.Name = "_notificationCenter";
            this._notificationCenter.Padding = new System.Windows.Forms.Padding(16);
            this._notificationCenter.Size = new System.Drawing.Size(348, 302);
            this._notificationCenter.TabIndex = 0;
            // 
            // plContent
            // 
            this.plContent.Controls.Add(this.dashboard1);
            this.plContent.Controls.Add(this.toolStrip1);
            this.plContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plContent.Location = new System.Drawing.Point(187, 48);
            this.plContent.Name = "plContent";
            this.plContent.Size = new System.Drawing.Size(1138, 599);
            this.plContent.TabIndex = 6;
            // 
            // dashboard1
            // 
            this.dashboard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.dashboard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dashboard1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dashboard1.Location = new System.Drawing.Point(0, 0);
            this.dashboard1.Name = "dashboard1";
            this.dashboard1.Size = new System.Drawing.Size(1138, 574);
            this.dashboard1.TabIndex = 1;
            // 
            // toolStrip1
            // 
            this.toolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.toolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblConnection,
            this.toolStripSeparator1,
            this.toolStripLabel1,
            this.lblTotal,
            this.toolStripSeparator2,
            this.lblActive,
            this.toolStripLabel2,
            this.toolStripSeparator3,
            this.lbl,
            this.lblInactive});
            this.toolStrip1.Location = new System.Drawing.Point(0, 574);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1138, 25);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "Room Node status";
            // 
            // lblConnection
            // 
            this.lblConnection.Name = "lblConnection";
            this.lblConnection.Size = new System.Drawing.Size(119, 22);
            this.lblConnection.Text = "Room Node status: Connecting";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.AccessibleName = "lbl";
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(79, 22);
            this.toolStripLabel1.Text = "Total Devices:";
            // 
            // lblTotal
            // 
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(17, 22);
            this.lblTotal.Text = "--";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // lblActive
            // 
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(43, 22);
            this.lblActive.Text = "Active:";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(17, 22);
            this.toolStripLabel2.Text = "--";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // lbl
            // 
            this.lbl.AccessibleName = "lbl";
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(51, 22);
            this.lbl.Text = "Inactive:";
            // 
            // lblInactive
            // 
            this.lblInactive.Name = "lblInactive";
            this.lblInactive.Size = new System.Drawing.Size(17, 22);
            this.lblInactive.Text = "--";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1325, 647);
            this.Controls.Add(this.plContent);
            this.Controls.Add(this.tsTop);
            this.Controls.Add(this.kplNavBar);
            this.Controls.Add(this._notificationPopup);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.Text = "Room Occupancy Monitoring";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kplNavBar)).EndInit();
            this.kplNavBar.ResumeLayout(false);
            this.flpNavigation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlThingsSubmenu)).EndInit();
            this.pnlThingsSubmenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kpl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.navLogo)).EndInit();
            this.tsTop.ResumeLayout(false);
            this.tsTop.PerformLayout();
            this._notificationPopup.ResumeLayout(false);
            this.plContent.ResumeLayout(false);
            this.plContent.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private Krypton.Toolkit.KryptonPanel kplNavBar;
        private Krypton.Toolkit.KryptonPanel kpl;
        private System.Windows.Forms.PictureBox navLogo;
        private System.Windows.Forms.ToolStrip tsTop;
        private System.Windows.Forms.ToolStripLabel _breadcrumb;
        private System.Windows.Forms.ToolStripButton _notificationBell;
        private System.Windows.Forms.ToolStripLabel _notificationCountLabel;
        private System.Windows.Forms.Panel _notificationPopup;
        private OccupancyMonitor.Controls.NotificationCenter _notificationCenter;
        private Krypton.Toolkit.KryptonButton kbtnDashboard;
        private System.Windows.Forms.Panel plContent;
        private Krypton.Toolkit.KryptonButton kbtnEmergency;
        private Krypton.Toolkit.KryptonButton kbtnAssistance;
        private Krypton.Toolkit.KryptonButton kbtnUserManagement;
        private Krypton.Toolkit.KryptonButton btnRoomManagement;
        private Krypton.Toolkit.KryptonButton btnDeviceManagement;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel lblConnection;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel lblTotal;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel lblActive;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripLabel lbl;
        private System.Windows.Forms.ToolStripLabel lblInactive;
        private Krypton.Toolkit.KryptonButton btnDeviceMonitoring;
        private Krypton.Toolkit.KryptonButton btnDevice;
        private Krypton.Toolkit.KryptonPanel pnlThingsSubmenu;
        private System.Windows.Forms.FlowLayoutPanel flpNavigation;
        private Forms.Dashboard dashboard1;
    }
}

