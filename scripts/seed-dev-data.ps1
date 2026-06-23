# Seed idempotent des données de démonstration (parcelles, zonage, adjacence).
. "$PSScriptRoot/_common.ps1"
Invoke-Checked { dotnet run --project $ApiProject -- seed } "Seed des données de démonstration"
