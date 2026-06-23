# Tests end-to-end Playwright. Démarre l'environnement local si nécessaire.
. "$PSScriptRoot/_common.ps1"

Test-Docker

# S'assure que la base, les migrations et le seed sont prêts.
& "$PSScriptRoot/dev-up.ps1"

$apiProc = $null
$webProc = $null
try {
    Write-Host "==> Démarrage de l'API (arrière-plan)…" -ForegroundColor Cyan
    $apiProc = Start-Process pwsh -ArgumentList "-NoProfile", "-File", "$PSScriptRoot/run-api.ps1" -PassThru

    Push-Location $RepoRoot
    Invoke-Checked { pnpm exec nx e2e $WebE2E } "Tests end-to-end Playwright"
}
finally {
    if (Get-Location) { Pop-Location -ErrorAction SilentlyContinue }
    if ($apiProc) { Stop-Process -Id $apiProc.Id -Force -ErrorAction SilentlyContinue }
    if ($webProc) { Stop-Process -Id $webProc.Id -Force -ErrorAction SilentlyContinue }
}
