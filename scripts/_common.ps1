# Shared helpers for the dev scripts.
$ErrorActionPreference = "Stop"

$RepoRoot = Split-Path $PSScriptRoot -Parent
$ApiSolution = Join-Path $RepoRoot "apps/api/LandAggregator.sln"
$ApiProject = Join-Path $RepoRoot "apps/api/src/LandAggregator.Api/LandAggregator.Api.csproj"
$WebApp = "land-aggregator-web"
$WebE2E = "e2e"

# Point DOTNET_ROOT at the actual dotnet installation so the test host finds the shared runtime.
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue
if ($dotnet) { $env:DOTNET_ROOT = Split-Path $dotnet.Source }

function Test-Docker {
    if (-not (Get-Command docker -ErrorAction SilentlyContinue)) {
        throw "Docker est introuvable. Installez Docker Desktop puis réessayez."
    }
    docker info *> $null
    if ($LASTEXITCODE -ne 0) { throw "Le démon Docker ne répond pas. Démarrez Docker Desktop." }
}

function Invoke-Checked([scriptblock]$Action, [string]$Message) {
    Write-Host "==> $Message" -ForegroundColor Cyan
    & $Action
    if ($LASTEXITCODE -ne 0) { throw "Échec : $Message (code $LASTEXITCODE)" }
}
