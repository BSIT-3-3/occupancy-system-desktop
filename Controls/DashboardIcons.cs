using System.Drawing;
using System.Drawing.Drawing2D;
using OccupancyMonitor.Styles;

namespace OccupancyMonitor.Controls
{
    public enum DashboardIconKind
    {
        Rooms,
        Available,
        Occupied,
        Alert,
        Offline
    }

    internal static class DashboardIcons
    {
        private static readonly Image AvailableImage = Draw(DashboardIconKind.Available, AppUiPalette.Green);
        private static readonly Image OccupiedImage = Draw(DashboardIconKind.Occupied, AppUiPalette.Amber);
        private static readonly Image AlertImage = Draw(DashboardIconKind.Alert, AppUiPalette.Red);
        private static readonly Image OfflineImage = Draw(DashboardIconKind.Offline, AppUiPalette.Amber);

        internal static Image Get(DashboardIconKind kind)
        {
            switch (kind)
            {
                case DashboardIconKind.Available: return AvailableImage;
                case DashboardIconKind.Occupied: return OccupiedImage;
                case DashboardIconKind.Alert: return AlertImage;
                case DashboardIconKind.Offline: return OfflineImage;
                default: return Properties.Resources.home_2_bold_duotone;
            }
        }

        private static Image Draw(DashboardIconKind kind, Color color)
        {
            var bitmap = new Bitmap(64, 64);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var pen = new Pen(color, 4F))
            using (var brush = new SolidBrush(color))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                if (kind == DashboardIconKind.Available)
                {
                    graphics.DrawEllipse(pen, 8, 8, 48, 48);
                    graphics.DrawLines(pen, new[] { new Point(20, 32), new Point(28, 40), new Point(44, 24) });
                }
                else if (kind == DashboardIconKind.Occupied)
                {
                    graphics.DrawRectangle(pen, 14, 8, 36, 48);
                    graphics.FillEllipse(brush, 39, 34, 6, 6);
                }
                else if (kind == DashboardIconKind.Offline)
                {
                    graphics.DrawEllipse(pen, 8, 8, 48, 48);
                    graphics.DrawLine(pen, 17, 47, 47, 17);
                }
                else
                {
                    graphics.DrawEllipse(pen, 8, 8, 48, 48);
                    graphics.DrawLine(pen, 32, 20, 32, 37);
                    graphics.FillEllipse(brush, 29, 44, 6, 6);
                }
            }
            return bitmap;
        }
    }
}
