$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectPath = Join-Path $repoRoot "SuperFocusGlow\SuperFocusGlow.csproj"
$dllPath = Join-Path $repoRoot "SuperFocusGlow\bin\x64\Release\SuperFocusGlow.dll"
$packagePath = Join-Path $repoRoot "SuperFocusGlow\bin\x64\Release\SuperFocusGlow\latest.zip"

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw ".NET SDK wurde nicht gefunden. Installiere zuerst das .NET 10 SDK."
}

$dotnetVersion = (& dotnet --version).Trim()
if (-not $dotnetVersion.StartsWith("10.")) {
    Write-Warning "Gefunden wurde .NET $dotnetVersion. Dalamud API 15 erwartet .NET 10."
}

Write-Host "Baue Super Focus Glow (Release)..." -ForegroundColor Cyan
& dotnet restore $projectPath --locked-mode -p:Platform=x64
if ($LASTEXITCODE -ne 0) {
    throw "dotnet restore ist mit Exitcode $LASTEXITCODE fehlgeschlagen."
}

& dotnet build $projectPath --configuration Release --no-restore -p:Platform=x64
if ($LASTEXITCODE -ne 0) {
    throw "dotnet build ist mit Exitcode $LASTEXITCODE fehlgeschlagen."
}

if (-not (Test-Path $dllPath)) {
    throw "Build fertig, aber die erwartete Plugin-DLL wurde nicht gefunden: $dllPath"
}

Write-Host ""
Write-Host "Fertig. Diese DLL kannst du als Dalamud Dev Plugin Location eintragen:" -ForegroundColor Green
Write-Host $dllPath -ForegroundColor Yellow

if (Test-Path $packagePath) {
    Write-Host ""
    Write-Host "Das gepackte Release liegt hier:" -ForegroundColor Green
    Write-Host $packagePath -ForegroundColor Yellow
}
