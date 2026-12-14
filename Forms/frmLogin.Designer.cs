namespace WindowsFormsApp1
{
    partial class frmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.brandPanel = new System.Windows.Forms.Panel();
            this.brandEyebrow = new System.Windows.Forms.Label();
            this.brandTitle = new System.Windows.Forms.Label();
            this.brandSubtitle = new System.Windows.Forms.Label();
            this.brandFooter = new System.Windows.Forms.Label();
            this.signInPanel = new System.Windows.Forms.Panel();
            this.welcomeTitle = new System.Windows.Forms.Label();
            this.welcomeSubtitle = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.txtUser = new Krypton.Toolkit.KryptonTextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.txtPass = new Krypton.Toolkit.KryptonTextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.btnLogin = new System.Windows.Forms.Button();
            this.registerLink = new System.Windows.Forms.LinkLabel();
            this.brandPanel.SuspendLayout();
            this.signInPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // brandPanel
            //
            this.brandPanel.BackColor = System.Drawing.Color.FromArgb(39, 60, 78);
            this.brandPanel.Controls.Add(this.brandEyebrow);
            this.brandPanel.Controls.Add(this.brandTitle);
            this.brandPanel.Controls.Add(this.brandSubtitle);
            this.brandPanel.Controls.Add(this.brandFooter);
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(290, 470);
            this.brandPanel.TabIndex = 0;
            //
            // brandEyebrow
            //
            this.brandEyebrow.AutoSize = true;
            this.brandEyebrow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.brandEyebrow.ForeColor = System.Drawing.Color.FromArgb(199, 220, 232);
            this.brandEyebrow.Location = new System.Drawing.Point(33, 85);
            this.brandEyebrow.Name = "brandEyebrow";
            this.brandEyebrow.Text = "ROOM OCCUPANCY";
            //
            // brandTitle
            //
            this.brandTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.brandTitle.ForeColor = System.Drawing.Color.White;
            this.brandTitle.Location = new System.Drawing.Point(30, 119);
            this.brandTitle.Name = "brandTitle";
            this.brandTitle.Size = new System.Drawing.Size(234, 104);
            this.brandTitle.Text = "Monitoring\r\nSystem";
            //
            // brandSubtitle
            //
            this.brandSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 232, 239);
            this.brandSubtitle.Location = new System.Drawing.Point(33, 241);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(218, 69);
            this.brandSubtitle.Text = "Room status, assistance, and emergency control in one place.";
            //
            // brandFooter
            //
            this.brandFooter.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.brandFooter.AutoSize = true;
            this.brandFooter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.brandFooter.ForeColor = System.Drawing.Color.FromArgb(199, 220, 232);
            this.brandFooter.Location = new System.Drawing.Point(33, 425);
            this.brandFooter.Name = "brandFooter";
            this.brandFooter.Text = "AUTHORIZED ACCESS";
            //
            // signInPanel
            //
            this.signInPanel.BackColor = System.Drawing.Color.White;
            this.signInPanel.Controls.Add(this.welcomeTitle);
            this.signInPanel.Controls.Add(this.welcomeSubtitle);
            this.signInPanel.Controls.Add(this.usernameLabel);
            this.signInPanel.Controls.Add(this.txtUser);
            this.signInPanel.Controls.Add(this.passwordLabel);
            this.signInPanel.Controls.Add(this.txtPass);
            this.signInPanel.Controls.Add(this.btnShow);
            this.signInPanel.Controls.Add(this.btnLogin);
            this.signInPanel.Controls.Add(this.registerLink);
            this.signInPanel.Location = new System.Drawing.Point(290, 0);
            this.signInPanel.Name = "signInPanel";
            this.signInPanel.Size = new System.Drawing.Size(490, 470);
            this.signInPanel.TabIndex = 1;
            //
            // welcomeTitle
            //
            this.welcomeTitle.AutoSize = true;
            this.welcomeTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.welcomeTitle.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.welcomeTitle.Location = new System.Drawing.Point(68, 74);
            this.welcomeTitle.Name = "welcomeTitle";
            this.welcomeTitle.Text = "Welcome back";
            //
            // welcomeSubtitle
            //
            this.welcomeSubtitle.AutoSize = true;
            this.welcomeSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.welcomeSubtitle.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.welcomeSubtitle.Location = new System.Drawing.Point(71, 118);
            this.welcomeSubtitle.Name = "welcomeSubtitle";
            this.welcomeSubtitle.Text = "Sign in to continue to your workspace.";
            //
            // usernameLabel
            //
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.usernameLabel.Location = new System.Drawing.Point(72, 169);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Text = "Username";
            //
            // txtUser
            //
            this.txtUser.AccessibleName = "Username";
            this.txtUser.Location = new System.Drawing.Point(72, 191);
            this.txtUser.Name = "txtUser";
            this.txtUser.Size = new System.Drawing.Size(340, 35);
            this.txtUser.StateCommon.Border.Rounding = 3F;
            this.txtUser.TabIndex = 0;
            //
            // passwordLabel
            //
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.passwordLabel.Location = new System.Drawing.Point(72, 247);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Text = "Password";
            //
            // txtPass
            //
            this.txtPass.AccessibleName = "Password";
            this.txtPass.Location = new System.Drawing.Point(72, 269);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(267, 35);
            this.txtPass.StateCommon.Border.Rounding = 3F;
            this.txtPass.TabIndex = 1;
            this.txtPass.UseSystemPasswordChar = true;
            //
            // btnShow
            //
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnShow.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnShow.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(225, 233, 239);
            this.btnShow.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(210, 222, 231);
            this.btnShow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShow.ForeColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnShow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShow.Location = new System.Drawing.Point(347, 269);
            this.btnShow.Name = "btnShow";
            this.btnShow.Size = new System.Drawing.Size(65, 35);
            this.btnShow.TabIndex = 2;
            this.btnShow.Text = "Show";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            //
            // btnLogin
            //
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Location = new System.Drawing.Point(72, 326);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(340, 42);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Sign in";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            //
            // registerLink
            //
            this.registerLink.AutoSize = true;
            this.registerLink.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.registerLink.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.registerLink.LinkArea = new System.Windows.Forms.LinkArea(23, 8);
            this.registerLink.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.registerLink.LinkColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.registerLink.Location = new System.Drawing.Point(138, 398);
            this.registerLink.Name = "registerLink";
            this.registerLink.TabIndex = 4;
            this.registerLink.Text = "Don't have an account? Register";
            this.registerLink.UseCompatibleTextRendering = true;
            this.registerLink.VisitedLinkColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.registerLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.registerLink_LinkClicked);
            //
            // frmLogin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(780, 470);
            this.Controls.Add(this.signInPanel);
            this.Controls.Add(this.brandPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmLogin";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Room Occupancy Monitoring | Sign in";
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.signInPanel.ResumeLayout(false);
            this.signInPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Label brandEyebrow;
        private System.Windows.Forms.Label brandTitle;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Label brandFooter;
        private System.Windows.Forms.Panel signInPanel;
        private System.Windows.Forms.Label welcomeTitle;
        private System.Windows.Forms.Label welcomeSubtitle;
        private System.Windows.Forms.Label usernameLabel;
        private Krypton.Toolkit.KryptonTextBox txtUser;
        private System.Windows.Forms.Label passwordLabel;
        private Krypton.Toolkit.KryptonTextBox txtPass;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.LinkLabel registerLink;
    }
}
