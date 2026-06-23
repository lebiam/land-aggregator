# Lance le frontend Angular sur http://localhost:4200.
. "$PSScriptRoot/_common.ps1"
Push-Location $RepoRoot
try {
    Invoke-Checked { pnpm exec nx serve $WebApp --port 4200 } "Démarrage du frontend Angular"
}
finally { Pop-Location }
