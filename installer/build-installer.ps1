param(
    [string]$Iscc = "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot

& (Join-Path $root 'build.ps1')
if (-not (Test-Path -LiteralPath $Iscc)) {
    throw "未找到 Inno Setup 编译器：$Iscc。请安装 Inno Setup 6，或通过 -Iscc 指定 ISCC.exe。"
}
& $Iscc (Join-Path $PSScriptRoot 'DeviceBatteryTray.iss')