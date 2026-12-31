$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$launcher = Join-Path $root 'NEXUS-CAST-Launch.bat'
$icon = Join-Path $root 'NEXUS-CAST.ico'

if (-not (Test-Path -LiteralPath $launcher)) {
    throw "Khong tim thay file mo app: $launcher"
}

$desktop = [Environment]::GetFolderPath('Desktop')
$linkPath = Join-Path $desktop 'NEXUS CAST.lnk'
$cmd = Join-Path $env:WINDIR 'System32\cmd.exe'
$shell = New-Object -ComObject WScript.Shell
$shortcut = $shell.CreateShortcut($linkPath)
$shortcut.TargetPath = $cmd
$shortcut.Arguments = '/c ""' + $launcher + '""'
$shortcut.WorkingDirectory = $root
$shortcut.Description = 'Mo NEXUS CAST - AirPlay va USB Discovery'
if (Test-Path -LiteralPath $icon) {
    $shortcut.IconLocation = $icon + ',0'
}
$shortcut.Save()
Write-Host "Da tao shortcut: $linkPath" -ForegroundColor Green
