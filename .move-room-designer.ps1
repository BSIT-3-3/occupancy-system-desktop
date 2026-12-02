$sourcePath = (Resolve-Path 'Forms\UcRoom.cs').Path
$designerPath = (Resolve-Path 'Forms\UcRoom.Designer.cs').Path
$source = [IO.File]::ReadAllText($sourcePath)
$fieldsPattern = '(?s)        #region -- components\r?\n(.*?)        #endregion\r?\n'
$initPattern = '(?s)        #region -- initialize\r?\n(.*?)        #endregion\r?\n'
$fieldsMatch = [regex]::Match($source,$fieldsPattern)
$initMatch = [regex]::Match($source,$initPattern)
if (-not $fieldsMatch.Success -or -not $initMatch.Success) { throw 'Room control blocks not found' }
$fields = $fieldsMatch.Groups[1].Value
$fields = [regex]::Replace($fields,'(?m)^        private readonly Button _(?:addButton|editButton|deactivateButton|refreshButton);\r?\n','')
$designer = @"
namespace OccupancyMonitor.Forms
{
    partial class ucRoom
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

$fields
$($initMatch.Groups[1].Value)
    }
}
"@
$source = [regex]::Replace($source,$initPattern,'',1)
$source = [regex]::Replace($source,$fieldsPattern,"        private readonly Button _editButton;`r`n        private readonly Button _deactivateButton;`r`n",1)
[IO.File]::WriteAllText($sourcePath,$source,[Text.UTF8Encoding]::new($false))
[IO.File]::WriteAllText($designerPath,$designer,[Text.UTF8Encoding]::new($false))
