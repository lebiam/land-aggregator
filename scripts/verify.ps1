# Vérification complète : format .NET, build/tests backend, lint/tests/build frontend, e2e si possible.
. "$PSScriptRoot/_common.ps1"

Invoke-Checked { dotnet format $ApiSolution --verify-no-changes --verbosity quiet } "Vérification du format .NET"
Invoke-Checked { dotnet build $ApiSolution -c Release } "Build backend"
Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.Domain.Tests/LandAggregator.Domain.Tests.csproj") -c Release } "Tests backend Domain"
Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.Application.Tests/LandAggregator.Application.Tests.csproj") -c Release } "Tests backend Application"

Push-Location $RepoRoot
try {
    Invoke-Checked { pnpm exec nx run-many -t lint } "Lint frontend"
    Invoke-Checked { pnpm exec nx run-many -t test } "Tests frontend"
    Invoke-Checked { pnpm exec nx build $WebApp } "Build frontend"
}
finally { Pop-Location }

$dockerAvailable = $false
try { Test-Docker; $dockerAvailable = $true } catch { Write-Host "Docker indisponible : intégration et e2e ignorés." -ForegroundColor Yellow }
if ($dockerAvailable) {
    Invoke-Checked { dotnet test (Join-Path $RepoRoot "apps/api/tests/LandAggregator.IntegrationTests/LandAggregator.IntegrationTests.csproj") -c Release } "Tests backend Intégration"
    & "$PSScriptRoot/test-e2e.ps1"
}

Write-Host "Vérification terminée avec succès." -ForegroundColor Green
