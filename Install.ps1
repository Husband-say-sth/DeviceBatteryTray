param(
    [string]$InstallDir = "$env:LOCALAPPDATA\Programs\DeviceBatteryTray"
)
$ErrorActionPreference = 'Stop'
$src = $PSScriptRoot
$appName = ([string][char]0x5916) + ([string][char]0x8BBE) + ([string][char]0x7535) + ([string][char]0x91CF)
$dst = $InstallDir
$exeName = 'DeviceBatteryTray.exe'

Get-Process -Name 'DeviceBatteryTray' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name 'BatteryTray' -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
if (-not (Test-Path -LiteralPath $dst)) { New-Item -ItemType Directory -Path $dst -Force | Out-Null }

$files = @(
    'DeviceBatteryTray.exe', 'BatteryTray.exe', 'LICENSE', 'LICENSE-BatteryTray.txt',
    'LICENSE-Voltide.txt', 'THIRD_PARTY_NOTICES.md', 'THIRD_PARTY_NOTICES-BatteryTray.md',
    'THIRD_PARTY_LICENSES-BatteryTray.md', 'README.md'
)
foreach ($f in $files) {
    $p = Join-Path $src $f
    if (Test-Path -LiteralPath $p) { Copy-Item -LiteralPath $p -Destination $dst -Force }
}
$exe = Join-Path $dst $exeName
if (-not (Test-Path -LiteralPath $exe)) { throw "安装文件不完整，缺少 $exeName 与 BatteryTray.exe" }

$ws = New-Object -ComObject WScript.Shell
foreach ($folder in @([Environment]::GetFolderPath('Desktop'), [Environment]::GetFolderPath('Programs'))) {
    $link = Join-Path $folder ($appName + '.lnk')
    $shortcut = $ws.CreateShortcut($link)
    $shortcut.TargetPath = $exe
    $shortcut.WorkingDirectory = $dst
    $shortcut.IconLocation = $exe + ',0'
    $shortcut.Description = $appName
    $shortcut.Save()
}

$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
if (-not (Test-Path -LiteralPath $runKey)) { New-Item -Path $runKey -Force | Out-Null }
Set-ItemProperty -LiteralPath $runKey -Name 'DeviceBatteryTray' -Value ('"' + $exe + '" --background')

Start-Process -FilePath $exe -WorkingDirectory $dst
Write-Output ('Installed to ' + $dst)
Write-Output ('Started: ' + $exe)