using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OccupancyMonitor.Controls
{
    public partial class UcActivityItem : UserControl
    {
        public UcActivityItem()
        {
            InitializeComponent();
        }

        private void UcActivityItem_Load(object sender, EventArgs e)
        {

        }

        public void SetData(
            string title,
            string description,
            DateTime time,
            Image icon)
        {
            lblTitle.Text = title;
            lblDescription.Text = description;
            lblTime.Text = time == DateTime.MinValue ? string.Empty : time.ToString("hh:mm tt");
            pbIcon.Image = icon;
            lblDescription.AutoSize = false;
            lblDescription.Size = new Size(205, 28);
            lblDescription.AutoEllipsis = true;
        }
    }
}
