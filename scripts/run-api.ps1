# Lance l'API sur http://localhost:5080.
. "$PSScriptRoot/_common.ps1"
Invoke-Checked { dotnet run --project $ApiProject --urls "http://localhost:5080" } "Démarrage de l'API"
