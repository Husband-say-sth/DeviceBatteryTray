param(
    [string]$Csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$src = Join-Path $root 'src'
$dist = Join-Path $root 'dist\DeviceBatteryTray'
$exe = Join-Path $src 'DeviceBatteryTray.exe'

if (-not (Test-Path -LiteralPath $Csc)) {
    throw "未找到 .NET Framework 4.x 编译器：$Csc"
}

$files = Get-ChildItem -LiteralPath $src -Filter '*.cs' -File | ForEach-Object { $_.FullName }
$version = (Get-Content -Raw -LiteralPath (Join-Path $root 'version.txt')).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') { throw "version.txt 格式无效：$version" }
$versionInfoPath = Join-Path $src 'VersionInfo.g.cs'
$versionInfoText = 'namespace PeripheralBattery { internal static class AppVersion { public const string Number = "' + $version + '"; public const string Display = "外设电量 " + Number; } }' + "`r`n"
[IO.File]::WriteAllText($versionInfoPath, $versionInfoText, (New-Object Text.UTF8Encoding($false)))
$objDir = Join-Path $root 'obj'
if (-not (Test-Path -LiteralPath $objDir)) { New-Item -ItemType Directory -Path $objDir -Force | Out-Null }
$manifestPath = Join-Path $objDir 'app.manifest'
$manifestText = Get-Content -Raw -LiteralPath (Join-Path $src 'app.manifest')
$manifestText = $manifestText -replace 'version="[0-9]+\.[0-9]+\.[0-9]+\.[0-9]+" name="DeviceBatteryTray\.app"', ('version="' + $version + '.0" name="DeviceBatteryTray.app"')
[IO.File]::WriteAllText($manifestPath, $manifestText, (New-Object Text.UTF8Encoding($false)))
$files = Get-ChildItem -LiteralPath $src -Filter '*.cs' -File | ForEach-Object { $_.FullName }
$cscArgs = @(
    '/nologo', '/target:winexe', '/optimize+',
    ('/out:' + $exe),
    ('/win32icon:' + (Join-Path $src 'app.ico')),
    ('/win32manifest:' + $manifestPath),
    '/reference:System.dll', '/reference:System.Core.dll',
    '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll',
    '/reference:System.Web.Extensions.dll', '/reference:System.Management.dll'
)
$cscArgs += $files
& $Csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "compile failed: $LASTEXITCODE" }

if (-not (Test-Path -LiteralPath $dist)) {
    New-Item -ItemType Directory -Path $dist -Force | Out-Null
}

Copy-Item -LiteralPath $exe -Destination $dist -Force

$thirdParty = Join-Path $root 'third_party\BatteryTray'
$backend = Join-Path $thirdParty 'BatteryTray.exe'
if (-not (Test-Path -LiteralPath $backend)) {
    throw "缺少第三方后端组件：$backend"
}
Copy-Item -LiteralPath $backend -Destination $dist -Force
Copy-Item -LiteralPath (Join-Path $thirdParty 'LICENSE') -Destination (Join-Path $dist 'LICENSE-BatteryTray.txt') -Force
Copy-Item -LiteralPath (Join-Path $thirdParty 'THIRD_PARTY_NOTICES.md') -Destination (Join-Path $dist 'THIRD_PARTY_NOTICES-BatteryTray.md') -Force
Copy-Item -LiteralPath (Join-Path $thirdParty 'THIRD_PARTY_LICENSES.md') -Destination (Join-Path $dist 'THIRD_PARTY_LICENSES-BatteryTray.md') -Force
Copy-Item -LiteralPath (Join-Path $root 'third_party\Voltide\LICENSE.txt') -Destination (Join-Path $dist 'LICENSE-Voltide.txt') -Force
Copy-Item -LiteralPath (Join-Path $root 'LICENSE') -Destination $dist -Force
Copy-Item -LiteralPath (Join-Path $root 'THIRD_PARTY_NOTICES.md') -Destination $dist -Force
Copy-Item -LiteralPath (Join-Path $root 'README.md') -Destination $dist -Force
Copy-Item -LiteralPath (Join-Path $root 'Install.ps1') -Destination $dist -Force
Copy-Item -LiteralPath (Join-Path $root 'Install.cmd') -Destination $dist -Force

foreach ($name in @('BatteryTray.exe', 'DeviceBatteryTray.exe')) {
    try { Unblock-File -LiteralPath (Join-Path $dist $name) -ErrorAction SilentlyContinue } catch { }
}

Get-ChildItem -LiteralPath $dist -File | Select-Object Name, Length | Format-Table -AutoSize
Write-Output ("Built: " + (Join-Path $dist 'DeviceBatteryTray.exe'))