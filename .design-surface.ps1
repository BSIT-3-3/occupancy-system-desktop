Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Design
$ErrorActionPreference='Stop'
$assembly=[Reflection.Assembly]::LoadFrom((Resolve-Path 'bin\Debug\OccupancyMonitor.exe'))
$names=@('OccupancyMonitor.MainForm','OccupancyMonitor.Forms.Dashboard',
    'OccupancyMonitor.Forms.ucAssistanceRequest','OccupancyMonitor.Forms.ucEmergencyControl',
    'OccupancyMonitor.Forms.ucRoom','OccupancyMonitor.Forms.uccDeviceManagement',
    'OccupancyMonitor.Forms.ucDeviceMonitoring','OccupancyMonitor.Forms.ucUserProfile',
    'OccupancyMonitor.Forms.RoomEditorForm','OccupancyMonitor.Forms.EmergencyConfirmationForm',
    'OccupancyMonitor.Forms.EditAssistanceRequestForm',
    'OccupancyMonitor.Forms.RoomManagement','WindowsFormsApp1.frmLogin',
    'OccupancyMonitor.Controls.NotificationCenter','OccupancyMonitor.Controls.PaginationBar')
foreach($name in $names) {
    $type=$assembly.GetType($name,$true)
    $surface=[System.ComponentModel.Design.DesignSurface]::new($type)
    try {
        $designHost=[System.ComponentModel.Design.IDesignerHost]$surface.GetService([System.ComponentModel.Design.IDesignerHost])
        $root=$designHost.RootComponent
        if ($null -eq $root) { throw "Designer root missing for $name" }
        $controls=$root.Controls.Count
        Write-Output "$name : $controls root controls"
    } finally { $surface.Dispose() }
}
