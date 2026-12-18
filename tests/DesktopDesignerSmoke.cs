using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class DesktopDesignerSmoke
{
    [STAThread]
    private static void Main()
    {
        Assembly assembly = Assembly.LoadFrom(Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "OccupancyMonitor.exe"));
        string[] names = {
            "OccupancyMonitor.MainForm",
            "WindowsFormsApp1.frmLogin",
            "OccupancyMonitor.Forms.frmRegister",
            "OccupancyMonitor.Forms.Dashboard",
            "OccupancyMonitor.Forms.ucRoom",
            "OccupancyMonitor.Forms.uccDeviceManagement",
            "OccupancyMonitor.Forms.ucDeviceMonitoring",
            "OccupancyMonitor.Forms.ucAssistanceRequest",
            "OccupancyMonitor.Forms.ucEmergencyControl",
            "OccupancyMonitor.Forms.ucUserProfile",
            "OccupancyMonitor.Forms.DeviceDetailsForm",
            "OccupancyMonitor.Forms.DeviceHistoryForm",
            "OccupancyMonitor.Forms.DeviceProvisioningForm",
            "OccupancyMonitor.Forms.RoomManagement",
            "OccupancyMonitor.Forms.RoomEditorForm",
            "OccupancyMonitor.Forms.EmergencyConfirmationForm",
            "OccupancyMonitor.Forms.ActionReasonForm"
        };
        foreach (string name in names)
        {
            Type type = assembly.GetType(name, true);
            using (Control control = (Control)Activator.CreateInstance(type, true))
            {
                if (control.Width <= 0 || control.Height <= 0)
                    throw new InvalidOperationException(name + " has an invalid Designer size.");
            }
        }
        Console.WriteLine("Designer constructors initialized without backend services: " + names.Length);
    }
}
