# Arrête l'environnement Docker Compose.
. "$PSScriptRoot/_common.ps1"
Invoke-Checked { docker compose -f (Join-Path $RepoRoot "docker-compose.yml") down } "Arrêt de Docker Compose"
