namespace OccupancyMonitor.Controls
{
    partial class PaginationBar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label _range;
        private System.Windows.Forms.FlowLayoutPanel navPanel;
        private System.Windows.Forms.Label lblRows;
        private System.Windows.Forms.ComboBox _size;
        private System.Windows.Forms.Button _previous;
        private System.Windows.Forms.Label _page;
        private System.Windows.Forms.Button _next;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._range = new System.Windows.Forms.Label();
            this.navPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRows = new System.Windows.Forms.Label();
            this._size = new System.Windows.Forms.ComboBox();
            this._previous = new System.Windows.Forms.Button();
            this._page = new System.Windows.Forms.Label();
            this._next = new System.Windows.Forms.Button();
            this.navPanel.SuspendLayout();
            this.SuspendLayout();
            // _range
            this._range.Dock = System.Windows.Forms.DockStyle.Fill;
            this._range.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._range.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this._range.Location = new System.Drawing.Point(0, 0);
            this._range.Name = "_range";
            this._range.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._range.Size = new System.Drawing.Size(78, 36);
            this._range.Text = "No records";
            this._range.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // navPanel
            this.navPanel.BackColor = System.Drawing.Color.White;
            this.navPanel.Controls.Add(this.lblRows);
            this.navPanel.Controls.Add(this._size);
            this.navPanel.Controls.Add(this._previous);
            this.navPanel.Controls.Add(this._page);
            this.navPanel.Controls.Add(this._next);
            this.navPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.navPanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.navPanel.Location = new System.Drawing.Point(78, 0);
            this.navPanel.Name = "navPanel";
            this.navPanel.Padding = new System.Windows.Forms.Padding(0, 3, 0, 0);
            this.navPanel.Size = new System.Drawing.Size(322, 36);
            this.navPanel.WrapContents = false;
            // lblRows
            this.lblRows.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRows.ForeColor = System.Drawing.Color.FromArgb(103, 118, 130);
            this.lblRows.Name = "lblRows";
            this.lblRows.Size = new System.Drawing.Size(34, 28);
            this.lblRows.Text = "Rows";
            this.lblRows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // _size
            this._size.AccessibleName = "Rows per page";
            this._size.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._size.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._size.Items.AddRange(new object[] { 10, 25, 50 });
            this._size.Margin = new System.Windows.Forms.Padding(0, 2, 8, 0);
            this._size.Name = "_size";
            this._size.Size = new System.Drawing.Size(53, 23);
            this._size.SelectedIndex = 0;
            // _previous
            this._previous.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._previous.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this._previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._previous.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._previous.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._previous.Margin = new System.Windows.Forms.Padding(0, 1, 4, 0);
            this._previous.Name = "_previous";
            this._previous.Size = new System.Drawing.Size(72, 27);
            this._previous.Text = "Previous";
            this._previous.UseVisualStyleBackColor = false;
            // _page
            this._page.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._page.ForeColor = System.Drawing.Color.FromArgb(38, 50, 61);
            this._page.Name = "_page";
            this._page.Size = new System.Drawing.Size(77, 28);
            this._page.Text = "Page 1 of 1";
            this._page.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // _next
            this._next.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
            this._next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 202, 212);
            this._next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._next.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._next.ForeColor = System.Drawing.Color.FromArgb(43, 58, 71);
            this._next.Margin = new System.Windows.Forms.Padding(4, 1, 0, 0);
            this._next.Name = "_next";
            this._next.Size = new System.Drawing.Size(58, 27);
            this._next.Text = "Next";
            this._next.UseVisualStyleBackColor = false;
            // PaginationBar
            this.BackColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Controls.Add(this._range);
            this.Controls.Add(this.navPanel);
            this.Name = "PaginationBar";
            this.Size = new System.Drawing.Size(400, 36);
            this.navPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
