# MindSpark Project Conventions

## Combined localhost setup
- API + Blazor WASM served from single URL via `MindSpark.Api`
- WASM publish output at `MindSpark.Wasm/publish/wwwroot/`
- API serves static files via `PhysicalFileProvider`

## Startup
```powershell
cd MindSpark.Api
dotnet run
```

## Publishing WASM
```powershell
cd MindSpark.Wasm
dotnet publish -c Release -o publish
```

## After starting server, always print the network URL
```powershell
$ip = (Get-NetIPAddress -AddressFamily IPv4 | Where-Object { $_.InterfaceAlias -notlike '*Loopback*' -and $_.InterfaceAlias -notlike '*Virtual*' }).IPAddress | Select-Object -First 1
Write-Host "Network: http://${ip}:5242"
```

## Network access
- `launchSettings.json` uses `http://0.0.0.0:5242` to listen on all interfaces
- `appsettings.json` has `ApiBaseUrl: "/"` so Blazor resolves API URL dynamically
- Provide the network IP to the user each time the server starts
