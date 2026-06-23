# Applique les migrations EF Core sur la base configurée.
. "$PSScriptRoot/_common.ps1"
Invoke-Checked { dotnet run --project $ApiProject -- migrate } "Application des migrations EF Core"
