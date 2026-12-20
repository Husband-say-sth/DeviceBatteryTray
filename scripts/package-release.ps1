param(
    [string]$Version = '',
    [string]$Iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($Version)) {
    $Version = (Get-Content -Raw -LiteralPath (Join-Path $root 'version.txt')).Trim()
}
if ($Version -notmatch '^\d+\.\d+\.\d+$') { throw "版本号格式无效：$Version" }
$dist = Join-Path $root 'dist'
$appDist = Join-Path $dist 'DeviceBatteryTray'
$setup = Join-Path $dist ("DeviceBatteryTray_Setup_$Version.exe")
$zip = Join-Path $dist ("DeviceBatteryTray-$Version-win-x64.zip")
$sums = Join-Path $dist 'SHA256SUMS.txt'

& (Join-Path $root 'build.ps1')
if (-not (Test-Path -LiteralPath $Iscc)) {
    throw "未找到 Inno Setup 编译器：$Iscc。请安装 Inno Setup 6，或通过 -Iscc 指定 ISCC.exe。"
}
& $Iscc ("/DMyAppVersion=" + $Version) (Join-Path $root 'installer\DeviceBatteryTray.iss')
if (-not (Test-Path -LiteralPath $setup)) {
    throw "未生成安装包：$setup"
}

$stage = Join-Path $dist ("portable\DeviceBatteryTray-$Version-win-x64")
if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Path $stage -Force | Out-Null
Get-ChildItem -LiteralPath $appDist -File | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $stage -Force }
if (Test-Path -LiteralPath $zip) { Remove-Item -LiteralPath $zip -Force }
Compress-Archive -Path (Join-Path $stage '*') -DestinationPath $zip -CompressionLevel Optimal

$lines = foreach ($file in @($setup, $zip)) {
    $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $([IO.Path]::GetFileName($file))"
}
[IO.File]::WriteAllLines($sums, [string[]]$lines, (New-Object Text.UTF8Encoding($false)))

Write-Output 'Release artifacts:'
Get-ChildItem -LiteralPath $dist -File | Where-Object { $_.Name -in @([IO.Path]::GetFileName($setup), [IO.Path]::GetFileName($zip), 'SHA256SUMS.txt') } |
    Select-Object Name, Length | Format-Table -AutoSize
Get-Content -LiteralPath $sums