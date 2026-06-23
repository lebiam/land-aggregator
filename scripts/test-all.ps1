# Tests backend + frontend + lint + builds. Échoue au premier problème.
. "$PSScriptRoot/_common.ps1"

$dockerAvailable = $false
try { Test-Docker; $dockerAvailable = $true } catch { Write-Host "Docker indisponible : tests d'intégration ignorés." -ForegroundColor Yellow }

# Backend — tests unitaires (toujours exécutables, sans base de données).
Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.Domain.Tests/LandAggregator.Domain.Tests.csproj") -c Release } "Tests backend Domain"
Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.Application.Tests/LandAggregator.Application.Tests.csproj") -c Release } "Tests backend Application"

# Backend — tests d'intégration (nécessitent Docker / PostGIS).
if ($dockerAvailable) {
    Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.IntegrationTests/LandAggregator.IntegrationTests.csproj") -c Release } "Tests backend Intégration (PostGIS)"
}

# Frontend — lint, tests, build.
Push-Location $RepoRoot
try {
    Invoke-Checked { pnpm install } "Restauration des packages Node (pnpm)"
    Invoke-Checked { pnpm exec nx run-many -t lint } "Lint frontend"
    Invoke-Checked { pnpm exec nx run-many -t test } "Tests frontend"
    Invoke-Checked { pnpm exec nx build $WebApp } "Build frontend"
}
finally { Pop-Location }

# Backend — build.
Invoke-Checked { dotnet build $ApiSolution -c Release } "Build backend"

Write-Host "Tous les tests et builds sont passés." -ForegroundColor Green
