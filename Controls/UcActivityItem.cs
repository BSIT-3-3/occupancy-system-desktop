using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OccupancyMonitor.Controls
{
    public partial class UcActivityItem : UserControl
    {
        public UcActivityItem()
        {
            InitializeComponent();
        }

        [Category("Dashboard")]
        public string ActivityTitle
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        [Category("Dashboard")]
        public string Description
        {
            get => lblDescription.Text;
            set => lblDescription.Text = value;
        }

        [Category("Dashboard")]
        public string Timestamp
        {
            get => lblTime.Text;
            set => lblTime.Text = value;
        }

        [Category("Dashboard")]
        public Image ActivityIcon
        {
            get => pbIcon.Image;
            set => pbIcon.Image = value;
        }

        [Category("Dashboard")]
        public Color AccentColor
        {
            get => lblTitle.ForeColor;
            set => lblTitle.ForeColor = value;
        }

        public void SetData(string title, string description, DateTime time, Image icon, Color accent)
        {
            ActivityTitle = title;
            Description = description;
            Timestamp = time == DateTime.MinValue ? string.Empty : time.ToString("MMM d, h:mm tt");
            ActivityIcon = icon;
            AccentColor = accent;
        }
    }
}
