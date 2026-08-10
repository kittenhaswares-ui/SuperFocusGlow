$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$projectPath = Join-Path $repoRoot "SuperFocusGlow\SuperFocusGlow.csproj"
$manifestPath = Join-Path $repoRoot "SuperFocusGlow\SuperFocusGlow.json"
$packagePath = Join-Path $repoRoot "SuperFocusGlow\bin\x64\Release\SuperFocusGlow\latest.zip"
$distDirectory = Join-Path $repoRoot "dist"
$distPackagePath = Join-Path $distDirectory "latest.zip"
$repositoryPath = Join-Path $repoRoot "repo.json"

& (Join-Path $repoRoot "Build-Release.ps1")

if (-not (Test-Path $packagePath)) {
    throw "Das Dalamud-Paket wurde nicht gefunden: $packagePath"
}

[xml]$project = Get-Content -Raw $projectPath
$version = [string]$project.Project.PropertyGroup.Version
$manifest = Get-Content -Raw $manifestPath | ConvertFrom-Json
$repository = Get-Content -Raw $repositoryPath | ConvertFrom-Json
$entry = @($repository)[0]

if ([string]::IsNullOrWhiteSpace($version) -or $null -eq $entry) {
    throw "Projektversion oder Repository-Eintrag konnte nicht gelesen werden."
}

$entry.Author = $manifest.Author
$entry.Name = $manifest.Name
$entry.Punchline = $manifest.Punchline
$entry.Description = $manifest.Description
$entry.RepoUrl = $manifest.RepoUrl
$entry.ApplicableVersion = $manifest.ApplicableVersion
$entry.Tags = $manifest.Tags
$entry.AssemblyVersion = $version
$entry.TestingAssemblyVersion = $version
$entry.LastUpdate = [DateTimeOffset]::UtcNow.ToUnixTimeSeconds().ToString()

New-Item -ItemType Directory -Force -Path $distDirectory | Out-Null
Copy-Item -Force $packagePath $distPackagePath

$json = ConvertTo-Json -InputObject @($entry) -Depth 10
$utf8WithoutBom = New-Object System.Text.UTF8Encoding($false)
[IO.File]::WriteAllText($repositoryPath, $json + [Environment]::NewLine, $utf8WithoutBom)

Write-Host ""
Write-Host "Custom Repository ist bereit:" -ForegroundColor Green
Write-Host $repositoryPath -ForegroundColor Yellow
Write-Host $distPackagePath -ForegroundColor Yellow
Write-Host ""
Write-Host "Dalamud-URL:" -ForegroundColor Green
Write-Host "https://raw.githubusercontent.com/kittenhaswares-ui/SuperFocusGlow/main/repo.json" -ForegroundColor Cyan
