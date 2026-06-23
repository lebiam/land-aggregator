# Land Aggregator — Agrégateur foncier (V0)

Outil d'agrégation foncière. À partir d'une carte et de parcelles, il aide à **composer une
assiette foncière** (`LandUnit`), à l'**analyser** (score d'opportunité, faisabilité) et à
générer une **note d'opportunité** imprimable, le tout de façon **déterministe et explicable**.

> ⚠️ **Avertissement** : cette application fournit une pré-analyse indicative fondée sur des
> données et règles **simplifiées et fictives**. Elle ne remplace pas une étude d'urbanisme,
> une validation réglementaire, une analyse cadastrale officielle, une étude architecturale,
> une étude financière ou une décision d'investissement.

## Concept central

Une opportunité n'est pas une parcelle isolée mais une **assiette foncière** (`LandUnit`)
composée de 1..n parcelles contiguës :

```
Parcel → ParcelRelation → LandUnit → FeasibilityScenario → OpportunityScore → OpportunityNote
```

Voir `docs/memory/` et `docs/adr/` pour la vision, le modèle de domaine et les décisions.

## Prérequis / versions

| Outil | Version requise |
|---|---|
| .NET SDK | **10.0.x** |
| Node.js | **20+** (testé avec 25) |
| pnpm | **10+** |
| Docker + Docker Compose | requis pour PostGIS, les tests d'intégration et e2e |
| PowerShell | 7+ (scripts) |

## Démarrage local

```powershell
# 1) Démarre PostGIS, restaure les paquets, applique migrations + seed
pwsh scripts/dev-up.ps1

# 2) Dans deux terminaux séparés :
pwsh scripts/run-api.ps1   # API   -> http://localhost:5080
pwsh scripts/run-web.ps1   # Front -> http://localhost:4200
```

### Étapes manuelles équivalentes

```powershell
# PostgreSQL / PostGIS (port 5433)
docker compose up -d

# Migrations + seed (idempotent)
pwsh scripts/migrate.ps1
pwsh scripts/seed-dev-data.ps1
# (ou directement : dotnet run --project apps/api/src/LandAggregator.Api -- seed)

# Backend
dotnet run --project apps/api/src/LandAggregator.Api --urls http://localhost:5080

# Frontend
pnpm install
pnpm exec nx serve land-aggregator-web --port 4200
```

### URLs

- API : `http://localhost:5080` — OpenAPI : `http://localhost:5080/openapi/v1.json` — santé : `/health`
- Frontend : `http://localhost:4200`

## Tests

```powershell
# Tests unitaires backend (exécutables sans Docker) :
dotnet test apps/api/tests/LandAggregator.Domain.Tests
dotnet test apps/api/tests/LandAggregator.Application.Tests

# Tests d'intégration backend (Testcontainers PostGIS — nécessitent Docker) :
dotnet test apps/api/tests/LandAggregator.IntegrationTests

# Frontend (lint + tests + build) :
pnpm exec nx run-many -t lint
pnpm exec nx run-many -t test
pnpm exec nx build land-aggregator-web

# Tout-en-un :
pwsh scripts/test-all.ps1
pwsh scripts/verify.ps1
```

```powershell
# Tests end-to-end Playwright (nécessitent la stack complète + Docker) :
pwsh scripts/test-e2e.ps1
```

> Note : si `dotnet test` échoue avec « You must install or update .NET to run this
> application », forcez `DOTNET_ROOT` vers le dossier d'installation du SDK
> (les scripts PowerShell le font automatiquement).

## Architecture

**Monolithe modulaire** (ADR-004).

```
apps/api/src
├── LandAggregator.Domain         # entités, scoring/faisabilité/note (purs, testables)
├── LandAggregator.Application    # use cases, DTOs, ports, validators, géométrie (NTS+ProjNet)
├── LandAggregator.Infrastructure # EF Core + PostGIS, repositories, migrations, seed
└── LandAggregator.Api            # controllers minces, ProblemDetails, OpenAPI, health, CORS

apps/web/land-aggregator-web      # application Angular 21 (standalone) + Nx
libs/web/{api-client,map,land-unit,shared-ui}
```

- Géométries stockées en **EPSG:2154** (Lambert-93), renvoyées au frontend en **EPSG:4326**
  (GeoJSON). Surface et union calculées côté backend (ADR-002).
- Le frontend n'envoie **que des IDs** de parcelles ; l'API reconstruit la géométrie.
- Scores et scénarios **historisés** (jamais écrasés), avec `CalculationVersion` et
  `InputsSnapshotJson` pour répondre à « pourquoi ce score ? ».

## Modèle métier

`Parcel`, `ParcelRelation` (graphe parcellaire SQL), `LandUnit`, `LandUnitParcel`,
`ZoningProfile`, `FeasibilityScenario`, `OpportunityScore`, `OpportunityNote`,
`DataSetVersion`. Détails dans `docs/memory/01-domain-model.md`.

## Limites V0

- Données **fictives** ; pas de cadastre / urbanisme réels, pas de données propriétaires.
- Création de `LandUnit` **manuelle** uniquement (l'agrégation automatique est prévue en V1).
- Scores de localisation et de risque **neutres** (60/100) : critères avancés non intégrés.
- Coefficients de zonage **illustratifs** (pas un calcul légal de constructibilité).
- Pas d'IA / LLM, pas de génération PDF backend (impression via le navigateur).
- Le produit ne garantit ni la constructibilité, ni l'exactitude réglementaire des résultats.

## Vision V1 (préparée, non implémentée)

Import de données réelles, calcul automatique d'adjacence, **génération automatique de
candidats LandUnit**, scoring multi-parcelles, contraintes d'urbanisme, risques, marché/DVF,
recherche par stratégie. Point d'extension IA : `IOpportunityNarrativeGenerator`
(implémentation V0 déterministe, implémentation LLM future). Voir `docs/memory/03-roadmap.md`.

## Commandes principales

| Commande | Rôle |
|---|---|
| `scripts/dev-up.ps1` | DB + restore + migrate + seed |
| `scripts/dev-down.ps1` | Arrêt de Docker Compose |
| `scripts/run-api.ps1` / `run-web.ps1` | Démarrage API / Frontend |
| `scripts/migrate.ps1` / `seed-dev-data.ps1` | Migrations / Seed idempotent |
| `scripts/test-all.ps1` / `verify.ps1` / `test-e2e.ps1` | Tests et vérification |
