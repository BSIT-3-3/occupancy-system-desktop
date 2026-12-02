Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
$assembly=[Reflection.Assembly]::LoadFrom((Resolve-Path 'bin\Debug\OccupancyMonitor.exe'))
$types = @('OccupancyMonitor.Forms.Dashboard','OccupancyMonitor.Forms.ucAssistanceRequest',
    'OccupancyMonitor.Forms.ucEmergencyControl','OccupancyMonitor.Forms.ucRoom',
    'OccupancyMonitor.Forms.uccDeviceManagement','OccupancyMonitor.Forms.ucDeviceMonitoring',
    'OccupancyMonitor.Forms.ucUserProfile','OccupancyMonitor.Controls.NotificationCenter',
    'OccupancyMonitor.Forms.RoomEditorForm','OccupancyMonitor.Forms.EmergencyConfirmationForm') |
    ForEach-Object { $assembly.GetType($_,$true) }
$width=1650; $cellWidth=550; $cellHeight=370
$rows=[Math]::Ceiling($types.Count/3.0)
$sheet=[Drawing.Bitmap]::new($width,[int]($rows*$cellHeight))
$canvas=[Drawing.Graphics]::FromImage($sheet)
$canvas.Clear([Drawing.Color]::FromArgb(230,234,239))
try {
    for($i=0;$i -lt $types.Count;$i++) {
        $control=[Activator]::CreateInstance($types[$i],$true)
        try {
            $control.CreateControl()
            $control.PerformLayout()
            $w=[Math]::Max(1,$control.Width);$h=[Math]::Max(1,$control.Height)
            $image=[Drawing.Bitmap]::new($w,$h)
            try {
                $control.DrawToBitmap($image,[Drawing.Rectangle]::new(0,0,$w,$h))
                $x=($i%3)*$cellWidth;$y=[Math]::Floor($i/3)*$cellHeight
                $canvas.DrawString($types[$i].Name,[Drawing.Font]::new('Segoe UI',11,[Drawing.FontStyle]::Bold),[Drawing.Brushes]::Black,$x+8,$y+5)
                $scale=[Math]::Min(($cellWidth-16)/$w,($cellHeight-37)/$h)
                $canvas.DrawImage($image,[Drawing.Rectangle]::new($x+8,$y+30,[int]($w*$scale),[int]($h*$scale)))
            } finally { $image.Dispose() }
        } finally { $control.Dispose() }
    }
    $sheet.Save((Join-Path (Get-Location) '.ui-contact-sheet.png'),[Drawing.Imaging.ImageFormat]::Png)
} finally { $canvas.Dispose();$sheet.Dispose() }
