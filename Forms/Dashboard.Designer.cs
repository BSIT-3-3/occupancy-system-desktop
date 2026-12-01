namespace OccupancyMonitor.Forms
{
    partial class Dashboard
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
            this.label4 = new System.Windows.Forms.Label();
            this.pnlAvailableRooms = new Krypton.Toolkit.KryptonPanel();
            this.pnlOccupiedRooms = new Krypton.Toolkit.KryptonPanel();
            this.pnlActiveAssistance = new Krypton.Toolkit.KryptonPanel();
            this.pnlActiveEmergency = new Krypton.Toolkit.KryptonPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlRoom1 = new Krypton.Toolkit.KryptonPanel();
            this.pnlRoom2 = new Krypton.Toolkit.KryptonPanel();
            this.pnlRoom3 = new Krypton.Toolkit.KryptonPanel();
            this.pnlRoom4 = new Krypton.Toolkit.KryptonPanel();
            this.pnlRoom5 = new Krypton.Toolkit.KryptonPanel();
            this.flpRecentActivity = new System.Windows.Forms.FlowLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblRoom1 = new System.Windows.Forms.Label();
            this.lblRoom2 = new System.Windows.Forms.Label();
            this.lblRoom3 = new System.Windows.Forms.Label();
            this.lblRoom4 = new System.Windows.Forms.Label();
            this.lblRoom5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblTotalRooms = new System.Windows.Forms.Label();
            this.lblAvailableRooms = new System.Windows.Forms.Label();
            this.lblOccupiedRooms = new System.Windows.Forms.Label();
            this.lblAssistanceRooms = new System.Windows.Forms.Label();
            this.lblRoom1Status = new System.Windows.Forms.Label();
            this.lblRoom2Status = new System.Windows.Forms.Label();
            this.lblRoom3Status = new System.Windows.Forms.Label();
            this.lblRoom4Status = new System.Windows.Forms.Label();
            this.lblRoom5Status = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAvailableRooms)).BeginInit();
            this.pnlAvailableRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOccupiedRooms)).BeginInit();
            this.pnlOccupiedRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlActiveAssistance)).BeginInit();
            this.pnlActiveAssistance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlActiveEmergency)).BeginInit();
            this.pnlActiveEmergency.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom1)).BeginInit();
            this.pnlRoom1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom2)).BeginInit();
            this.pnlRoom2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom3)).BeginInit();
            this.pnlRoom3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom4)).BeginInit();
            this.pnlRoom4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom5)).BeginInit();
            this.pnlRoom5.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(22, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(307, 36);
            this.label4.TabIndex = 0;
            this.label4.Text = "Monitoring Overview";
            // 
            // pnlAvailableRooms
            // 
            this.pnlAvailableRooms.Controls.Add(this.lblTotalRooms);
            this.pnlAvailableRooms.Controls.Add(this.label3);
            this.pnlAvailableRooms.Location = new System.Drawing.Point(38, 106);
            this.pnlAvailableRooms.Name = "pnlAvailableRooms";
            this.pnlAvailableRooms.Size = new System.Drawing.Size(181, 100);
            this.pnlAvailableRooms.TabIndex = 2;
            // 
            // pnlOccupiedRooms
            // 
            this.pnlOccupiedRooms.Controls.Add(this.lblAvailableRooms);
            this.pnlOccupiedRooms.Controls.Add(this.label6);
            this.pnlOccupiedRooms.Location = new System.Drawing.Point(252, 106);
            this.pnlOccupiedRooms.Name = "pnlOccupiedRooms";
            this.pnlOccupiedRooms.Size = new System.Drawing.Size(181, 100);
            this.pnlOccupiedRooms.TabIndex = 3;
            // 
            // pnlActiveAssistance
            // 
            this.pnlActiveAssistance.Controls.Add(this.lblOccupiedRooms);
            this.pnlActiveAssistance.Controls.Add(this.label7);
            this.pnlActiveAssistance.Location = new System.Drawing.Point(469, 106);
            this.pnlActiveAssistance.Name = "pnlActiveAssistance";
            this.pnlActiveAssistance.Size = new System.Drawing.Size(181, 100);
            this.pnlActiveAssistance.TabIndex = 3;
            // 
            // pnlActiveEmergency
            // 
            this.pnlActiveEmergency.Controls.Add(this.lblAssistanceRooms);
            this.pnlActiveEmergency.Controls.Add(this.label8);
            this.pnlActiveEmergency.Location = new System.Drawing.Point(684, 106);
            this.pnlActiveEmergency.Name = "pnlActiveEmergency";
            this.pnlActiveEmergency.Size = new System.Drawing.Size(181, 100);
            this.pnlActiveEmergency.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(23, 244);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 26);
            this.label1.TabIndex = 5;
            this.label1.Text = "Room Overview";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(679, 244);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 26);
            this.label2.TabIndex = 6;
            this.label2.Text = "Recent Activity";
            // 
            // pnlRoom1
            // 
            this.pnlRoom1.Controls.Add(this.lblRoom1Status);
            this.pnlRoom1.Controls.Add(this.lblRoom1);
            this.pnlRoom1.Location = new System.Drawing.Point(38, 287);
            this.pnlRoom1.Name = "pnlRoom1";
            this.pnlRoom1.Size = new System.Drawing.Size(181, 100);
            this.pnlRoom1.TabIndex = 3;
            // 
            // pnlRoom2
            // 
            this.pnlRoom2.Controls.Add(this.lblRoom2Status);
            this.pnlRoom2.Controls.Add(this.lblRoom2);
            this.pnlRoom2.Location = new System.Drawing.Point(252, 287);
            this.pnlRoom2.Name = "pnlRoom2";
            this.pnlRoom2.Size = new System.Drawing.Size(181, 100);
            this.pnlRoom2.TabIndex = 7;
            // 
            // pnlRoom3
            // 
            this.pnlRoom3.Controls.Add(this.lblRoom3Status);
            this.pnlRoom3.Controls.Add(this.lblRoom3);
            this.pnlRoom3.Location = new System.Drawing.Point(469, 287);
            this.pnlRoom3.Name = "pnlRoom3";
            this.pnlRoom3.Size = new System.Drawing.Size(181, 100);
            this.pnlRoom3.TabIndex = 3;
            // 
            // pnlRoom4
            // 
            this.pnlRoom4.Controls.Add(this.lblRoom4Status);
            this.pnlRoom4.Controls.Add(this.lblRoom4);
            this.pnlRoom4.Location = new System.Drawing.Point(38, 409);
            this.pnlRoom4.Name = "pnlRoom4";
            this.pnlRoom4.Size = new System.Drawing.Size(181, 100);
            this.pnlRoom4.TabIndex = 8;
            // 
            // pnlRoom5
            // 
            this.pnlRoom5.Controls.Add(this.lblRoom5Status);
            this.pnlRoom5.Controls.Add(this.lblRoom5);
            this.pnlRoom5.Location = new System.Drawing.Point(252, 409);
            this.pnlRoom5.Name = "pnlRoom5";
            this.pnlRoom5.Size = new System.Drawing.Size(181, 100);
            this.pnlRoom5.TabIndex = 9;
            // 
            // flpRecentActivity
            // 
            this.flpRecentActivity.AutoScroll = true;
            this.flpRecentActivity.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpRecentActivity.Location = new System.Drawing.Point(684, 287);
            this.flpRecentActivity.Name = "flpRecentActivity";
            this.flpRecentActivity.Size = new System.Drawing.Size(280, 338);
            this.flpRecentActivity.TabIndex = 0;
            this.flpRecentActivity.WrapContents = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(24, 51);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(566, 21);
            this.label5.TabIndex = 1;
            this.label5.Text = "Here is the current overview to all monitored rooms and system activities";
            // 
            // lblRoom1
            // 
            this.lblRoom1.AutoSize = true;
            this.lblRoom1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom1.Location = new System.Drawing.Point(5, 3);
            this.lblRoom1.Name = "lblRoom1";
            this.lblRoom1.Size = new System.Drawing.Size(65, 20);
            this.lblRoom1.TabIndex = 0;
            this.lblRoom1.Text = "Room 1";
            // 
            // lblRoom2
            // 
            this.lblRoom2.AutoSize = true;
            this.lblRoom2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom2.Location = new System.Drawing.Point(3, 3);
            this.lblRoom2.Name = "lblRoom2";
            this.lblRoom2.Size = new System.Drawing.Size(65, 20);
            this.lblRoom2.TabIndex = 1;
            this.lblRoom2.Text = "Room 2";
            // 
            // lblRoom3
            // 
            this.lblRoom3.AutoSize = true;
            this.lblRoom3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom3.Location = new System.Drawing.Point(3, 3);
            this.lblRoom3.Name = "lblRoom3";
            this.lblRoom3.Size = new System.Drawing.Size(65, 20);
            this.lblRoom3.TabIndex = 2;
            this.lblRoom3.Text = "Room 3";
            // 
            // lblRoom4
            // 
            this.lblRoom4.AutoSize = true;
            this.lblRoom4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom4.Location = new System.Drawing.Point(3, 9);
            this.lblRoom4.Name = "lblRoom4";
            this.lblRoom4.Size = new System.Drawing.Size(65, 20);
            this.lblRoom4.TabIndex = 3;
            this.lblRoom4.Text = "Room 4";
            // 
            // lblRoom5
            // 
            this.lblRoom5.AutoSize = true;
            this.lblRoom5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom5.Location = new System.Drawing.Point(3, 5);
            this.lblRoom5.Name = "lblRoom5";
            this.lblRoom5.Size = new System.Drawing.Size(65, 20);
            this.lblRoom5.TabIndex = 3;
            this.lblRoom5.Text = "Room 5";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 18);
            this.label3.TabIndex = 1;
            this.label3.Text = "Total Rooms";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(4, 2);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 18);
            this.label6.TabIndex = 2;
            this.label6.Text = "Available";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(4, 2);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 18);
            this.label7.TabIndex = 3;
            this.label7.Text = "Occupied";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 2);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(80, 18);
            this.label8.TabIndex = 4;
            this.label8.Text = "Assistance";
            // 
            // lblTotalRooms
            // 
            this.lblTotalRooms.AutoSize = true;
            this.lblTotalRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRooms.Location = new System.Drawing.Point(62, 41);
            this.lblTotalRooms.Name = "lblTotalRooms";
            this.lblTotalRooms.Size = new System.Drawing.Size(36, 39);
            this.lblTotalRooms.TabIndex = 2;
            this.lblTotalRooms.Text = "2";
            // 
            // lblAvailableRooms
            // 
            this.lblAvailableRooms.AutoSize = true;
            this.lblAvailableRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAvailableRooms.Location = new System.Drawing.Point(60, 41);
            this.lblAvailableRooms.Name = "lblAvailableRooms";
            this.lblAvailableRooms.Size = new System.Drawing.Size(36, 39);
            this.lblAvailableRooms.TabIndex = 3;
            this.lblAvailableRooms.Text = "2";
            // 
            // lblOccupiedRooms
            // 
            this.lblOccupiedRooms.AutoSize = true;
            this.lblOccupiedRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOccupiedRooms.Location = new System.Drawing.Point(66, 41);
            this.lblOccupiedRooms.Name = "lblOccupiedRooms";
            this.lblOccupiedRooms.Size = new System.Drawing.Size(36, 39);
            this.lblOccupiedRooms.TabIndex = 4;
            this.lblOccupiedRooms.Text = "2";
            // 
            // lblAssistanceRooms
            // 
            this.lblAssistanceRooms.AutoSize = true;
            this.lblAssistanceRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAssistanceRooms.Location = new System.Drawing.Point(72, 41);
            this.lblAssistanceRooms.Name = "lblAssistanceRooms";
            this.lblAssistanceRooms.Size = new System.Drawing.Size(36, 39);
            this.lblAssistanceRooms.TabIndex = 5;
            this.lblAssistanceRooms.Text = "2";
            // 
            // lblRoom1Status
            // 
            this.lblRoom1Status.AutoSize = true;
            this.lblRoom1Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom1Status.Location = new System.Drawing.Point(42, 42);
            this.lblRoom1Status.Name = "lblRoom1Status";
            this.lblRoom1Status.Size = new System.Drawing.Size(56, 20);
            this.lblRoom1Status.TabIndex = 1;
            this.lblRoom1Status.Text = "Status";
            // 
            // lblRoom2Status
            // 
            this.lblRoom2Status.AutoSize = true;
            this.lblRoom2Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom2Status.Location = new System.Drawing.Point(53, 42);
            this.lblRoom2Status.Name = "lblRoom2Status";
            this.lblRoom2Status.Size = new System.Drawing.Size(56, 20);
            this.lblRoom2Status.TabIndex = 2;
            this.lblRoom2Status.Text = "Status";
            // 
            // lblRoom3Status
            // 
            this.lblRoom3Status.AutoSize = true;
            this.lblRoom3Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom3Status.Location = new System.Drawing.Point(65, 42);
            this.lblRoom3Status.Name = "lblRoom3Status";
            this.lblRoom3Status.Size = new System.Drawing.Size(56, 20);
            this.lblRoom3Status.TabIndex = 3;
            this.lblRoom3Status.Text = "Status";
            // 
            // lblRoom4Status
            // 
            this.lblRoom4Status.AutoSize = true;
            this.lblRoom4Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom4Status.Location = new System.Drawing.Point(42, 50);
            this.lblRoom4Status.Name = "lblRoom4Status";
            this.lblRoom4Status.Size = new System.Drawing.Size(56, 20);
            this.lblRoom4Status.TabIndex = 4;
            this.lblRoom4Status.Text = "Status";
            // 
            // lblRoom5Status
            // 
            this.lblRoom5Status.AutoSize = true;
            this.lblRoom5Status.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoom5Status.Location = new System.Drawing.Point(53, 50);
            this.lblRoom5Status.Name = "lblRoom5Status";
            this.lblRoom5Status.Size = new System.Drawing.Size(56, 20);
            this.lblRoom5Status.TabIndex = 5;
            this.lblRoom5Status.Text = "Status";
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.flpRecentActivity);
            this.Controls.Add(this.pnlRoom5);
            this.Controls.Add(this.pnlRoom4);
            this.Controls.Add(this.pnlRoom3);
            this.Controls.Add(this.pnlRoom2);
            this.Controls.Add(this.pnlRoom1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnlActiveEmergency);
            this.Controls.Add(this.pnlActiveAssistance);
            this.Controls.Add(this.pnlOccupiedRooms);
            this.Controls.Add(this.pnlAvailableRooms);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Name = "Dashboard";
            this.Size = new System.Drawing.Size(1001, 642);
            this.Load += new System.EventHandler(this.Dashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlAvailableRooms)).EndInit();
            this.pnlAvailableRooms.ResumeLayout(false);
            this.pnlAvailableRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOccupiedRooms)).EndInit();
            this.pnlOccupiedRooms.ResumeLayout(false);
            this.pnlOccupiedRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlActiveAssistance)).EndInit();
            this.pnlActiveAssistance.ResumeLayout(false);
            this.pnlActiveAssistance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlActiveEmergency)).EndInit();
            this.pnlActiveEmergency.ResumeLayout(false);
            this.pnlActiveEmergency.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom1)).EndInit();
            this.pnlRoom1.ResumeLayout(false);
            this.pnlRoom1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom2)).EndInit();
            this.pnlRoom2.ResumeLayout(false);
            this.pnlRoom2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom3)).EndInit();
            this.pnlRoom3.ResumeLayout(false);
            this.pnlRoom3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom4)).EndInit();
            this.pnlRoom4.ResumeLayout(false);
            this.pnlRoom4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlRoom5)).EndInit();
            this.pnlRoom5.ResumeLayout(false);
            this.pnlRoom5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private Krypton.Toolkit.KryptonPanel pnlAvailableRooms;
        private Krypton.Toolkit.KryptonPanel pnlOccupiedRooms;
        private Krypton.Toolkit.KryptonPanel pnlActiveAssistance;
        private Krypton.Toolkit.KryptonPanel pnlActiveEmergency;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Krypton.Toolkit.KryptonPanel pnlRoom1;
        private Krypton.Toolkit.KryptonPanel pnlRoom2;
        private Krypton.Toolkit.KryptonPanel pnlRoom3;
        private Krypton.Toolkit.KryptonPanel pnlRoom4;
        private Krypton.Toolkit.KryptonPanel pnlRoom5;
        private System.Windows.Forms.FlowLayoutPanel flpRecentActivity;
        private System.Windows.Forms.Label lblTotalRooms;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblAvailableRooms;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblOccupiedRooms;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblAssistanceRooms;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblRoom1Status;
        private System.Windows.Forms.Label lblRoom1;
        private System.Windows.Forms.Label lblRoom2Status;
        private System.Windows.Forms.Label lblRoom2;
        private System.Windows.Forms.Label lblRoom3Status;
        private System.Windows.Forms.Label lblRoom3;
        private System.Windows.Forms.Label lblRoom4Status;
        private System.Windows.Forms.Label lblRoom4;
        private System.Windows.Forms.Label lblRoom5Status;
        private System.Windows.Forms.Label lblRoom5;
        private System.Windows.Forms.Label label5;
    }
}
