Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Net.Http
[Reflection.Assembly]::LoadFrom((Resolve-Path 'bin\Debug\OccupancyMonitor.exe')) | Out-Null
$http = [System.Net.Http.HttpClient]::new()
$http.BaseAddress = [Uri]::new('http://127.0.0.1:5000/')
$client = [OccupancyMonitor.Services.ApiClient]::new($http)
$main = [OccupancyMonitor.MainForm]::new('designer-smoke',$client)
function Field($object, $name) {
    $member = $object.GetType().GetField($name,[Reflection.BindingFlags]'Instance,NonPublic')
    if ($null -eq $member) { throw "Missing field $name" }
    return $member.GetValue($object)
}
try {
    $room = Field $main '_room'
    $devices = Field $main '_deviceManagement'
    $users = Field $main '_userManagement'
    $monitoring = Field $main '_roomMonitoring'
    $assistance = Field $main '_assistanceRequests'
    $emergency = Field $main '_emergencyControl'
    $notificationCenter = Field $main '_notificationCenter'
    $popup = Field $main '_notificationPopup'
    foreach ($pair in @(@($room,'_pager'),@($devices,'_pager'),@($users,'_pager'),@($monitoring,'_pager'),@($assistance,'_pager'),@($emergency,'_pager'))) {
        if ($null -eq (Field $pair[0] $pair[1])) { throw 'Missing Designer pager' }
    }
    $grid = Field $monitoring 'dgvDeviceMonitoring'
    if ($grid.Columns.Count -ne 6) { throw "Monitoring columns: $($grid.Columns.Count)" }
    if ((Field $emergency '_history').Columns.Count -ne 6) { throw 'Emergency history columns missing' }
    if ((Field $assistance '_grid').Columns.Count -ne 4) { throw 'Assistance columns missing' }
    if ($notificationCenter.Parent -ne $popup) { throw 'Notification panel was not composed in Designer' }
    Write-Output 'Main form and seven modules constructed; Designer pagers, grid columns, and notification panel are present.'
} finally {
    $main.Dispose()
    $http.Dispose()
}
