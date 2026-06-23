# Démarre l'environnement de développement complet (DB + migrations + seed).
. "$PSScriptRoot/_common.ps1"

Test-Docker

if (-not (Test-Path (Join-Path $RepoRoot ".env"))) {
    Copy-Item (Join-Path $RepoRoot ".env.example") (Join-Path $RepoRoot ".env")
    Write-Host "Fichier .env créé depuis .env.example." -ForegroundColor Yellow
}

Invoke-Checked { docker compose -f (Join-Path $RepoRoot "docker-compose.yml") up -d } "Démarrage de PostgreSQL/PostGIS"

Write-Host "==> Attente de la disponibilité de la base…" -ForegroundColor Cyan
$attempt = 0
do {
    Start-Sleep -Seconds 2
    $status = (docker inspect --format "{{.State.Health.Status}}" land-aggregator-db) 2>$null
    $attempt++
} until ($status -eq "healthy" -or $attempt -ge 30)
if ($status -ne "healthy") { throw "La base n'est pas devenue disponible à temps." }
Write-Host "Base disponible." -ForegroundColor Green

Invoke-Checked { dotnet restore $ApiSolution } "Restauration des packages .NET"
Push-Location $RepoRoot
try { Invoke-Checked { pnpm install } "Restauration des packages Node (pnpm)" }
finally { Pop-Location }
& "$PSScriptRoot/migrate.ps1"
& "$PSScriptRoot/seed-dev-data.ps1"

Write-Host ""
Write-Host "Environnement prêt." -ForegroundColor Green
Write-Host "  API     : pwsh scripts/run-api.ps1   (http://localhost:5080)"
Write-Host "  Frontend: pwsh scripts/run-web.ps1   (http://localhost:4200)"
