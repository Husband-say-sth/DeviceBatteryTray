param(
    [string]$Csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$src = Join-Path $root 'src'
$tests = Join-Path $root 'tests'
$bin = Join-Path $tests 'bin'
if (-not (Test-Path -LiteralPath $bin)) { New-Item -ItemType Directory -Path $bin -Force | Out-Null }
$out = Join-Path $bin 'TestRunner.exe'

if (-not (Test-Path -LiteralPath $Csc)) { throw "Compiler not found: $Csc" }
$files = @(
    (Join-Path $tests 'TestRunner.cs'),
    (Join-Path $src 'Models.cs'),
    (Join-Path $src 'AlertRules.cs'),
    (Join-Path $src 'AtomicFile.cs'),
    (Join-Path $src 'DataPaths.cs'),
    (Join-Path $src 'History.cs'),
    (Join-Path $src 'StateMigrations.cs'),
    (Join-Path $src 'Backend.cs'),
    (Join-Path $src 'NameResolver.cs'),
    (Join-Path $src 'HidNative.cs')
)
$argsList = @(
    '/nologo', '/target:exe', '/optimize-', ('/out:' + $out),
    '/reference:System.dll', '/reference:System.Core.dll',
    '/reference:System.Drawing.dll',
    '/reference:System.Management.dll', '/reference:System.Web.Extensions.dll',
    '/reference:System.Xml.dll'
) + $files
& $Csc @argsList
if ($LASTEXITCODE -ne 0) { throw "Test compile failed: $LASTEXITCODE" }
& $out
if ($LASTEXITCODE -ne 0) { throw "Tests failed: $LASTEXITCODE" }