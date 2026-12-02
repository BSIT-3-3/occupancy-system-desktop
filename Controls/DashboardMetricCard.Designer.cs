namespace OccupancyMonitor.Controls
{
    partial class DashboardMetricCard
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlAccent;
        private System.Windows.Forms.Label lblMetric;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.PictureBox picIcon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlAccent = new System.Windows.Forms.Panel();
            this.lblMetric = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.picIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).BeginInit();
            this.SuspendLayout();
            // pnlAccent
            this.pnlAccent.BackColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.pnlAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlAccent.Location = new System.Drawing.Point(0, 0);
            this.pnlAccent.Name = "pnlAccent";
            this.pnlAccent.Size = new System.Drawing.Size(3, 118);
            // lblMetric
            this.lblMetric.AutoEllipsis = true;
            this.lblMetric.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMetric.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblMetric.Location = new System.Drawing.Point(16, 15);
            this.lblMetric.Name = "lblMetric";
            this.lblMetric.Size = new System.Drawing.Size(135, 22);
            this.lblMetric.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblMetric.Text = "Metric";
            // lblValue
            this.lblValue.AutoEllipsis = true;
            this.lblValue.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold);
            this.lblValue.ForeColor = System.Drawing.Color.FromArgb(45, 96, 126);
            this.lblValue.Location = new System.Drawing.Point(16, 42);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(174, 49);
            this.lblValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lblValue.Text = "—";
            // picIcon
            this.picIcon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.picIcon.BackColor = System.Drawing.Color.White;
            this.picIcon.Location = new System.Drawing.Point(174, 17);
            this.picIcon.Name = "picIcon";
            this.picIcon.Size = new System.Drawing.Size(28, 28);
            this.picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picIcon.TabStop = false;
            // DashboardMetricCard
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.picIcon);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.lblMetric);
            this.Controls.Add(this.pnlAccent);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "DashboardMetricCard";
            this.Size = new System.Drawing.Size(218, 118);
            ((System.ComponentModel.ISupportInitialize)(this.picIcon)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
