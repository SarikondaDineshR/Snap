$ErrorActionPreference = "Stop"
$env:DOTNET_ROLL_FORWARD = "Major"
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:Storage__Provider = "Local"

dotnet run --project src/EventMemory.Api --urls http://localhost:5050 --no-launch-profile --no-build --no-restore
