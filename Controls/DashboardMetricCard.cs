using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace OccupancyMonitor.Controls
{
    public partial class DashboardMetricCard : UserControl
    {
        public DashboardMetricCard()
        {
            InitializeComponent();
        }

        [Category("Dashboard")]
        public string MetricTitle
        {
            get => lblMetric.Text;
            set => lblMetric.Text = value;
        }

        [Category("Dashboard")]
        public string MetricValue
        {
            get => lblValue.Text;
            set => lblValue.Text = value;
        }

        [Category("Dashboard")]
        public Color AccentColor
        {
            get => pnlAccent.BackColor;
            set
            {
                pnlAccent.BackColor = value;
                lblValue.ForeColor = value;
            }
        }

        [Category("Dashboard")]
        public Image MetricIcon
        {
            get => picIcon.Image;
            set => picIcon.Image = value;
        }

        [Category("Dashboard")]
        [DefaultValue(DashboardIconKind.Rooms)]
        public DashboardIconKind MetricSymbol
        {
            get => _metricSymbol;
            set
            {
                _metricSymbol = value;
                picIcon.Image = DashboardIcons.Get(value);
            }
        }

        private DashboardIconKind _metricSymbol;
    }
}
