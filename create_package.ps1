param(
    [string]$ProjectPath = "ResturentBillingSystem",
    [string]$Configuration = "Debug"
)

$bin = Join-Path -Path $PSScriptRoot -ChildPath "$ProjectPath\bin\$Configuration"
$out = Join-Path -Path $PSScriptRoot -ChildPath "release-$(Get-Date -Format yyyyMMddHHmmss).zip"

if (-Not (Test-Path $bin)) { Write-Error "Build output not found: $bin"; exit 1 }

Write-Output "Creating package from $bin -> $out"
Add-Type -AssemblyName System.IO.Compression.FileSystem
[System.IO.Compression.ZipFile]::CreateFromDirectory($bin, $out)
Write-Output "Package created: $out"
