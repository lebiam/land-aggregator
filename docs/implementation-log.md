# Journal d'implémentation

Résultats **réels** des commandes (jamais inventés). Mis à jour au fil de l'eau.

## Environnement détecté (2026-06-21)

| Outil | Version | Statut |
|---|---|---|
| .NET SDK | 10.0.201 | ✅ |
| Node.js | v25.8.0 | ✅ |
| npm | 7.5.6 | ⚠️ ancien shim ; pnpm présent |
| PowerShell | 7.6.0 | ✅ |
| git | 2.30.1 | ✅ |
| Docker | absent | ❌ |
| psql (client) | absent | ❌ |

### Blocages réels connus
- **Docker indisponible** dans l'environnement de build. Conséquences :
  - les **tests d'intégration** (Testcontainers PostGIS) et le **docker-compose** ne peuvent
    pas être *exécutés* ici ; le code est écrit et destiné à tourner sur un poste avec Docker.
  - la **migration EF** et le **seed** ne sont pas exécutés ici (pas de base accessible).
  - Les tests **Domain** et **Application** ne dépendent d'aucune base : ils sont exécutés et
    leurs résultats réels sont reportés ci-dessous.

## Journal

### Étape 1 — Documentation
- AGENTS.md, docs/memory (00–05), ADR (001–004), user stories (US-001..009),
  implementation-plan.md, api-contract.md créés.

### Étape 2 — Backend Domain + tests unitaires
- Solution `LandAggregator.sln` (7 projets, central package management, .NET 10). Restore OK.
- Domain : entités, enums, `OpportunityScoringService`, `FeasibilityService`,
  `IOpportunityNarrativeGenerator` + `DeterministicNarrativeGenerator`.
- **Note environnement** : `DOTNET_ROOT` était positionné sur `C:\Users\abi\.dotnet`
  (sans runtime 10.0) ; il faut le forcer sur `C:\Program Files\dotnet` pour exécuter le test
  host. Les scripts PowerShell gèrent ce point.
- `InvariantGlobalization=true` ⇒ formatage français via un `NumberFormatInfo` dédié
  (`FrenchFormatting`) plutôt que `CultureInfo("fr-FR")`.

**Résultat réel** (`dotnet test` Domain.Tests) :
```
Passed!  - Failed: 0, Passed: 45, Skipped: 0, Total: 45 - LandAggregator.Domain.Tests.dll (net10.0)
```

### Étape 3-4 — Application, Infrastructure, API
- Application : ports, `NtsGeometryService` (NetTopologySuite + ProjNet, transforms 2154↔4326,
  union, surface, contiguïté), use-cases (parcelles, LandUnit, score, faisabilité, note), DTOs,
  validators FluentValidation.
- Infrastructure : `AppDbContext` (EF Core 10 + Npgsql + NetTopologySuite, géométries
  `geometry(MultiPolygon,2154)`, jsonb, index GIST), repositories explicites, `DatabaseSeeder`
  idempotent (GeoJSON 4326 → 2154 + calcul d'adjacence), migration `InitialSchema` générée.
- API : controllers minces, `ProblemDetailsExceptionHandler` (400/404/422/500),
  middleware correlation-id, CORS configurable, OpenAPI, health check Postgres, commandes
  `dotnet run -- migrate|seed`.

**Résultats réels** :
```
dotnet build LandAggregator.sln        -> Build succeeded (0 Error)
dotnet test Domain.Tests               -> Passed! Failed: 0, Passed: 45
dotnet test Application.Tests          -> Passed! Failed: 0, Passed: 14
dotnet ef migrations add InitialSchema -> Done (Build succeeded)
```
Les tests Application incluent la validation **réelle** du seed (`SeedDataTests`) à travers le
pipeline géométrique (GeoJSON 4326 → Lambert-93 → surface/adjacence), sans base de données.

**Avertissement build connu** : `NU1903` (advisory haute sévérité sur
`System.Security.Cryptography.Xml`) remonte de façon **transitive** via l'outillage de test
(Testcontainers / Mvc.Testing) et l'outillage EF design-time. Cette dépendance n'est pas sur le
chemin d'exécution de l'API en production (assemblies de test / design-time uniquement). Le pin
en 10.0.0 ne lève pas l'advisory (plage NuGet inclusive) ; non bloquant (build : 0 erreur).

### Blocage Docker confirmé
- `LandAggregator.IntegrationTests` (Testcontainers PostGIS) **compile** mais ne peut pas être
  **exécuté** ici (Docker absent). Il s'exécutera dans la CI Azure (Docker disponible) et en
  local avec Docker Desktop. Couverture : santé, parcelles, bbox, voisins, création LandUnit
  (mono / 2-3 adjacentes / 422 non contiguës), score, faisabilité, note, derniers résultats.

### Étape 5-9 — Frontend Angular 21 / Nx
- Workspace **Nx 23** intégré généré via les générateurs officiels, app standalone
  **Angular 21.2** + 4 librairies (`@ws/api-client`, `@ws/map`, `@ws/land-unit`,
  `@ws/shared-ui`). Carte **Leaflet** (fond OSM), **PrimeNG 21** (thème Aura), signals.
- Parcours complet : carte → fiche parcelle → sélection → création d'assiette → score →
  faisabilité → note imprimable (`window.print`). Aucun calcul métier côté front.
- **Gestionnaire de paquets : pnpm 10** (npm du poste = ancien shim 7.5.6). Lockfile
  `pnpm-lock.yaml` commité.
- **Scope d'import des libs : `@ws/*`** (nom de workspace généré). Fonctionnel ; renommage
  cosmétique non effectué pour ne pas régresser la build vérifiée.

**Résultats réels** (depuis la racine du repo) :
```
pnpm exec nx build land-aggregator-web   -> Application bundle generation complete (Successfully)
pnpm exec nx run-many -t lint            -> Successfully ran target lint for 6 projects (0 warning)
pnpm exec nx run-many -t test            -> Successfully ran target test for 5 projects
   api-client: 2  | map: 3 | land-unit: 2 | shared-ui: 1 | land-aggregator-web: 1  = 9 tests
```

- **e2e Playwright** (`e2e/src/opportunity-journey.spec.ts`) : scénario carte → 2 parcelles
  adjacentes → assiette → score → faisabilité → note, écrit et **lint-clean**, mais **non
  exécuté ici** (nécessite la stack complète + Docker). S'exécute via `scripts/test-e2e.ps1`.

### Récapitulatif des vérifications réelles
| Vérification | Commande | Résultat |
|---|---|---|
| Build backend | `dotnet build LandAggregator.sln` | ✅ 0 erreur |
| Format backend | `dotnet format --verify-no-changes` | ✅ |
| Tests Domain | `dotnet test Domain.Tests` | ✅ 45/45 |
| Tests Application | `dotnet test Application.Tests` | ✅ 14/14 |
| Migration EF | `dotnet ef migrations add` | ✅ généré |
| Build frontend | `nx build land-aggregator-web` | ✅ |
| Lint frontend | `nx run-many -t lint` | ✅ 6 projets, 0 warning |
| Tests frontend | `nx run-many -t test` | ✅ 9 tests / 5 projets |
| Tests intégration | Testcontainers PostGIS | ⏸️ écrits, non exécutés (Docker absent) |
| e2e Playwright | Playwright | ⏸️ écrit, non exécuté (stack + Docker) |
