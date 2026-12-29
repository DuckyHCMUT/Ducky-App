# Starts the API and the UI in one console. Use start.cmd in the repository root to run it.
$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$apiProject = Join-Path $root 'src\DuckyApp.RestServices\DuckyApp.RestServices.csproj'
$webFolder = Join-Path $root 'src\DuckyApp.Web'
$apiPort = 5199
$webPort = 5173

function Test-PortInUse([int]$Port) {
    $listeners = [Net.NetworkInformation.IPGlobalProperties]::GetIPGlobalProperties().GetActiveTcpListeners()
    return [bool]($listeners | Where-Object { $_.Port -eq $Port })
}

foreach ($port in $apiPort, $webPort) {
    if (Test-PortInUse $port) {
        Write-Host "Port $port is already in use. Stop the running app first." -ForegroundColor Red
        exit 1
    }
}

$api = $null
Push-Location $webFolder
try {
    if (-not (Test-Path 'node_modules')) {
        Write-Host 'Installing UI packages...' -ForegroundColor Cyan
        npm.cmd ci
        if ($LASTEXITCODE -ne 0) {
            throw 'npm ci failed.'
        }
    }

    Write-Host 'Starting the API...' -ForegroundColor Cyan
    $api = Start-Process dotnet -ArgumentList "run --project `"$apiProject`"" -NoNewWindow -PassThru

    $deadline = (Get-Date).AddSeconds(90)
    while (-not (Test-PortInUse $apiPort)) {
        if ($api.HasExited) {
            throw 'The API stopped before it was ready. See the messages above.'
        }
        if ((Get-Date) -gt $deadline) {
            throw 'The API did not start within 90 seconds.'
        }
        Start-Sleep -Milliseconds 300
    }

    Write-Host 'Starting the UI... Press Ctrl+C to stop both.' -ForegroundColor Cyan
    # Vite is run through node directly, because npm.cmd would ask for confirmation on Ctrl+C.
    node 'node_modules\vite\bin\vite.js' --open
}
finally {
    if ($api -and -not $api.HasExited) {
        # On Ctrl+C the API is already shutting down by itself, so give it a moment.
        if (-not $api.WaitForExit(3000)) {
            taskkill.exe /PID $api.Id /T /F | Out-Null
        }
    }
    Pop-Location
}
