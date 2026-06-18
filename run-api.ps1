# Run the Room Booking API (use when `dotnet` is not on PATH)
$dotnet = "C:\Program Files\dotnet\dotnet.exe"

if (-not (Test-Path $dotnet)) {
    Write-Error "dotnet SDK not found at $dotnet. Install .NET 7 SDK from https://dotnet.microsoft.com/download"
    exit 1
}

# Stop any stale API instance that locks DLLs or holds the port
$existing = Get-Process -Name "RoomBooking.Api" -ErrorAction SilentlyContinue
if ($existing) {
    Write-Host "Stopping existing RoomBooking.Api process(es)..."
    $existing | Stop-Process -Force
    Start-Sleep -Seconds 2
}

Write-Host "Starting API on http://localhost:5237 ..."
& $dotnet run --project "$PSScriptRoot\src\RoomBooking.Api\RoomBooking.Api.csproj"
