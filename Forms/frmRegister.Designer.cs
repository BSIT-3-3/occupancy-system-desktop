namespace OccupancyMonitor.Forms
{
    partial class frmRegister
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
            this.formPanel = new System.Windows.Forms.Panel();
            this.headingLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.firstNameLabel = new System.Windows.Forms.Label();
            this.txtFirstName = new Krypton.Toolkit.KryptonTextBox();
            this.lastNameLabel = new System.Windows.Forms.Label();
            this.txtLastName = new Krypton.Toolkit.KryptonTextBox();
            this.middleNameLabel = new System.Windows.Forms.Label();
            this.txtMiddleName = new Krypton.Toolkit.KryptonTextBox();
            this.contactLabel = new System.Windows.Forms.Label();
            this.txtContact = new Krypton.Toolkit.KryptonTextBox();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.txtUsername = new Krypton.Toolkit.KryptonTextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.txtPassword = new Krypton.Toolkit.KryptonTextBox();
            this.btnShowPassword = new System.Windows.Forms.Button();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new Krypton.Toolkit.KryptonTextBox();
            this.btnShowConfirm = new System.Windows.Forms.Button();
            this.passwordHint = new System.Windows.Forms.Label();
            this.feedbackLabel = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.loginLink = new System.Windows.Forms.LinkLabel();
            this.brandPanel.SuspendLayout();
            this.formPanel.SuspendLayout();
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
            this.brandPanel.Size = new System.Drawing.Size(300, 600);
            this.brandPanel.TabIndex = 0;
            //
            // brandEyebrow
            //
            this.brandEyebrow.AutoSize = true;
            this.brandEyebrow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.brandEyebrow.ForeColor = System.Drawing.Color.FromArgb(199, 220, 232);
            this.brandEyebrow.Location = new System.Drawing.Point(34, 120);
            this.brandEyebrow.Name = "brandEyebrow";
            this.brandEyebrow.Text = "ROOM OCCUPANCY";
            //
            // brandTitle
            //
            this.brandTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.brandTitle.ForeColor = System.Drawing.Color.White;
            this.brandTitle.Location = new System.Drawing.Point(31, 154);
            this.brandTitle.Name = "brandTitle";
            this.brandTitle.Size = new System.Drawing.Size(238, 104);
            this.brandTitle.Text = "Monitoring\r\nSystem";
            //
            // brandSubtitle
            //
            this.brandSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 232, 239);
            this.brandSubtitle.Location = new System.Drawing.Point(34, 278);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(228, 78);
            this.brandSubtitle.Text = "Create your account for a clear view of rooms, devices, and requests.";
            //
            // brandFooter
            //
            this.brandFooter.AutoSize = true;
            this.brandFooter.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.brandFooter.ForeColor = System.Drawing.Color.FromArgb(199, 220, 232);
            this.brandFooter.Location = new System.Drawing.Point(34, 555);
            this.brandFooter.Name = "brandFooter";
            this.brandFooter.Text = "ADMINISTRATOR APPROVAL REQUIRED";
            //
            // formPanel
            //
            this.formPanel.BackColor = System.Drawing.Color.White;
            this.formPanel.Controls.Add(this.headingLabel);
            this.formPanel.Controls.Add(this.subtitleLabel);
            this.formPanel.Controls.Add(this.firstNameLabel);
            this.formPanel.Controls.Add(this.txtFirstName);
            this.formPanel.Controls.Add(this.lastNameLabel);
            this.formPanel.Controls.Add(this.txtLastName);
            this.formPanel.Controls.Add(this.middleNameLabel);
            this.formPanel.Controls.Add(this.txtMiddleName);
            this.formPanel.Controls.Add(this.contactLabel);
            this.formPanel.Controls.Add(this.txtContact);
            this.formPanel.Controls.Add(this.usernameLabel);
            this.formPanel.Controls.Add(this.txtUsername);
            this.formPanel.Controls.Add(this.passwordLabel);
            this.formPanel.Controls.Add(this.txtPassword);
            this.formPanel.Controls.Add(this.btnShowPassword);
            this.formPanel.Controls.Add(this.confirmLabel);
            this.formPanel.Controls.Add(this.txtConfirmPassword);
            this.formPanel.Controls.Add(this.btnShowConfirm);
            this.formPanel.Controls.Add(this.passwordHint);
            this.formPanel.Controls.Add(this.feedbackLabel);
            this.formPanel.Controls.Add(this.btnRegister);
            this.formPanel.Controls.Add(this.loginLink);
            this.formPanel.Location = new System.Drawing.Point(300, 0);
            this.formPanel.Name = "formPanel";
            this.formPanel.Size = new System.Drawing.Size(660, 600);
            this.formPanel.TabIndex = 1;
            //
            // headingLabel
            //
            this.headingLabel.AutoSize = true;
            this.headingLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.headingLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.headingLabel.Location = new System.Drawing.Point(54, 43);
            this.headingLabel.Name = "headingLabel";
            this.headingLabel.Text = "Create your account";
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.subtitleLabel.Location = new System.Drawing.Point(57, 87);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Text = "Submit your details for administrator approval.";
            //
            // firstNameLabel
            //
            this.firstNameLabel.AutoSize = true;
            this.firstNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.firstNameLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.firstNameLabel.Location = new System.Drawing.Point(58, 127);
            this.firstNameLabel.Name = "firstNameLabel";
            this.firstNameLabel.Text = "First name";
            //
            // txtFirstName
            //
            this.txtFirstName.AccessibleName = "First name";
            this.txtFirstName.Location = new System.Drawing.Point(58, 149);
            this.txtFirstName.MaxLength = 50;
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(259, 35);
            this.txtFirstName.StateCommon.Border.Rounding = 3F;
            this.txtFirstName.TabIndex = 0;
            //
            // lastNameLabel
            //
            this.lastNameLabel.AutoSize = true;
            this.lastNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lastNameLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.lastNameLabel.Location = new System.Drawing.Point(337, 127);
            this.lastNameLabel.Name = "lastNameLabel";
            this.lastNameLabel.Text = "Last name";
            //
            // txtLastName
            //
            this.txtLastName.AccessibleName = "Last name";
            this.txtLastName.Location = new System.Drawing.Point(337, 149);
            this.txtLastName.MaxLength = 50;
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(259, 35);
            this.txtLastName.StateCommon.Border.Rounding = 3F;
            this.txtLastName.TabIndex = 1;
            //
            // middleNameLabel
            //
            this.middleNameLabel.AutoSize = true;
            this.middleNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.middleNameLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.middleNameLabel.Location = new System.Drawing.Point(58, 205);
            this.middleNameLabel.Name = "middleNameLabel";
            this.middleNameLabel.Text = "Middle name (optional)";
            //
            // txtMiddleName
            //
            this.txtMiddleName.AccessibleName = "Middle name optional";
            this.txtMiddleName.Location = new System.Drawing.Point(58, 227);
            this.txtMiddleName.MaxLength = 50;
            this.txtMiddleName.Name = "txtMiddleName";
            this.txtMiddleName.Size = new System.Drawing.Size(259, 35);
            this.txtMiddleName.StateCommon.Border.Rounding = 3F;
            this.txtMiddleName.TabIndex = 2;
            //
            // contactLabel
            //
            this.contactLabel.AutoSize = true;
            this.contactLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.contactLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.contactLabel.Location = new System.Drawing.Point(337, 205);
            this.contactLabel.Name = "contactLabel";
            this.contactLabel.Text = "Contact number (optional)";
            //
            // txtContact
            //
            this.txtContact.AccessibleName = "Contact number optional";
            this.txtContact.Location = new System.Drawing.Point(337, 227);
            this.txtContact.MaxLength = 20;
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(259, 35);
            this.txtContact.StateCommon.Border.Rounding = 3F;
            this.txtContact.TabIndex = 3;
            //
            // usernameLabel
            //
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.usernameLabel.Location = new System.Drawing.Point(58, 283);
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Text = "Username";
            //
            // txtUsername
            //
            this.txtUsername.AccessibleName = "Username";
            this.txtUsername.Location = new System.Drawing.Point(58, 305);
            this.txtUsername.MaxLength = 50;
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(538, 35);
            this.txtUsername.StateCommon.Border.Rounding = 3F;
            this.txtUsername.TabIndex = 4;
            //
            // passwordLabel
            //
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.passwordLabel.Location = new System.Drawing.Point(58, 361);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Text = "Password";
            //
            // txtPassword
            //
            this.txtPassword.AccessibleName = "Password";
            this.txtPassword.Location = new System.Drawing.Point(58, 383);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(190, 35);
            this.txtPassword.StateCommon.Border.Rounding = 3F;
            this.txtPassword.TabIndex = 5;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnShowPassword
            //
            this.btnShowPassword.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnShowPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowPassword.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnShowPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowPassword.ForeColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnShowPassword.Location = new System.Drawing.Point(254, 383);
            this.btnShowPassword.Name = "btnShowPassword";
            this.btnShowPassword.Size = new System.Drawing.Size(63, 35);
            this.btnShowPassword.TabIndex = 6;
            this.btnShowPassword.Text = "Show";
            this.btnShowPassword.UseVisualStyleBackColor = false;
            this.btnShowPassword.Click += new System.EventHandler(this.btnShowPassword_Click);
            //
            // confirmLabel
            //
            this.confirmLabel.AutoSize = true;
            this.confirmLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.confirmLabel.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this.confirmLabel.Location = new System.Drawing.Point(337, 361);
            this.confirmLabel.Name = "confirmLabel";
            this.confirmLabel.Text = "Confirm password";
            //
            // txtConfirmPassword
            //
            this.txtConfirmPassword.AccessibleName = "Confirm password";
            this.txtConfirmPassword.Location = new System.Drawing.Point(337, 383);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(190, 35);
            this.txtConfirmPassword.StateCommon.Border.Rounding = 3F;
            this.txtConfirmPassword.TabIndex = 7;
            this.txtConfirmPassword.UseSystemPasswordChar = true;
            //
            // btnShowConfirm
            //
            this.btnShowConfirm.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this.btnShowConfirm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowConfirm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this.btnShowConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowConfirm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowConfirm.ForeColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnShowConfirm.Location = new System.Drawing.Point(533, 383);
            this.btnShowConfirm.Name = "btnShowConfirm";
            this.btnShowConfirm.Size = new System.Drawing.Size(63, 35);
            this.btnShowConfirm.TabIndex = 8;
            this.btnShowConfirm.Text = "Show";
            this.btnShowConfirm.UseVisualStyleBackColor = false;
            this.btnShowConfirm.Click += new System.EventHandler(this.btnShowConfirm_Click);
            //
            // passwordHint
            //
            this.passwordHint.AutoSize = true;
            this.passwordHint.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.passwordHint.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.passwordHint.Location = new System.Drawing.Point(58, 425);
            this.passwordHint.Name = "passwordHint";
            this.passwordHint.Text = "Use at least 8 characters.";
            //
            // feedbackLabel
            //
            this.feedbackLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.feedbackLabel.ForeColor = System.Drawing.Color.FromArgb(164, 63, 70);
            this.feedbackLabel.Location = new System.Drawing.Point(58, 447);
            this.feedbackLabel.Name = "feedbackLabel";
            this.feedbackLabel.Size = new System.Drawing.Size(538, 21);
            this.feedbackLabel.Text = "";
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(37, 79, 104);
            this.btnRegister.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(29, 63, 83);
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(58, 480);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(538, 42);
            this.btnRegister.TabIndex = 9;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // loginLink
            //
            this.loginLink.AutoSize = true;
            this.loginLink.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.loginLink.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.loginLink.LinkArea = new System.Windows.Forms.LinkArea(25, 5);
            this.loginLink.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.loginLink.LinkColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.loginLink.Location = new System.Drawing.Point(214, 548);
            this.loginLink.Name = "loginLink";
            this.loginLink.TabIndex = 10;
            this.loginLink.Text = "Already have an account? Login";
            this.loginLink.UseCompatibleTextRendering = true;
            this.loginLink.VisitedLinkColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.loginLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.loginLink_LinkClicked);
            //
            // frmRegister
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.formPanel);
            this.Controls.Add(this.brandPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmRegister";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Room Occupancy Monitoring | Register";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmRegister_FormClosing);
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.formPanel.ResumeLayout(false);
            this.formPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Label brandEyebrow;
        private System.Windows.Forms.Label brandTitle;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Label brandFooter;
        private System.Windows.Forms.Panel formPanel;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label firstNameLabel;
        private Krypton.Toolkit.KryptonTextBox txtFirstName;
        private System.Windows.Forms.Label lastNameLabel;
        private Krypton.Toolkit.KryptonTextBox txtLastName;
        private System.Windows.Forms.Label middleNameLabel;
        private Krypton.Toolkit.KryptonTextBox txtMiddleName;
        private System.Windows.Forms.Label contactLabel;
        private Krypton.Toolkit.KryptonTextBox txtContact;
        private System.Windows.Forms.Label usernameLabel;
        private Krypton.Toolkit.KryptonTextBox txtUsername;
        private System.Windows.Forms.Label passwordLabel;
        private Krypton.Toolkit.KryptonTextBox txtPassword;
        private System.Windows.Forms.Button btnShowPassword;
        private System.Windows.Forms.Label confirmLabel;
        private Krypton.Toolkit.KryptonTextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnShowConfirm;
        private System.Windows.Forms.Label passwordHint;
        private System.Windows.Forms.Label feedbackLabel;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.LinkLabel loginLink;
    }
}
