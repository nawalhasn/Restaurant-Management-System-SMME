param(
    [string]$ExePath = "ResturentBillingSystem\bin\Debug\ResturentBillingSystem.exe",
    [int]$RunSeconds = 5
)

$full = Join-Path $PSScriptRoot "..\$ExePath" | Resolve-Path -ErrorAction SilentlyContinue
if (-not $full)
{
    Write-Error "Executable not found: $ExePath"
    exit 1
}

$full = $full.Path
Write-Output "Found executable: $full"

Write-Output "Starting app for $RunSeconds seconds..."
$p = Start-Process -FilePath $full -PassThru
Start-Sleep -Seconds $RunSeconds
if (-not $p.HasExited) { $p.CloseMainWindow() | Out-Null; Start-Sleep -Seconds 1; if (-not $p.HasExited) { $p.Kill() | Out-Null } }
Write-Output "Smoke test done. Process exited: $($p.HasExited)"
