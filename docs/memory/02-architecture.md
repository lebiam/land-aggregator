# 02 — Architecture

## Vue d'ensemble

**Modular monolith** (`ADR-004`). Un seul déployable backend (ASP.NET Core), un frontend
Angular. Frontières de modules nettes pour autoriser une extraction future.

```
apps/api/src
├── LandAggregator.Domain          # entités, enums, value objects, services de domaine purs
├── LandAggregator.Application     # use cases (services applicatifs), DTOs, validators, ports
├── LandAggregator.Infrastructure  # EF Core, PostGIS, repositories concrets, migrations, seed
└── LandAggregator.Api             # controllers minces, ProblemDetails, OpenAPI, DI, health
```

### Règles de dépendance

```
Api → Application → Domain
Infrastructure → Application (implémente les ports) + Domain
Api → Infrastructure (uniquement pour le câblage DI / Program.cs)
```

- **Domain** ne dépend de rien (sauf NetTopologySuite pour les types géométriques).
- **Application** définit des **ports** (interfaces) implémentés par Infrastructure
  (ex. `IParcelRepository`, `ILandUnitRepository`, `IGeometryService`, `IUnitOfWork`).
- **Pas de generic repository**. Repositories explicites, focalisés.
- Logique métier dans Domain (services purs : scoring, faisabilité, note) et orchestration
  dans Application. Controllers **minces**.

## Géospatial / PostGIS

- Stockage en **EPSG:2154** (`ADR-002`). Calculs de surface et d'union via PostGIS
  (`ST_Union`, `ST_Area`, `ST_Touches`/`ST_DWithin`) — jamais côté frontend.
- Sérialisation frontend en **EPSG:4326** (GeoJSON FeatureCollection), transformation via
  `ST_Transform` ou NetTopologySuite + ProjNet.
- Le frontend n'envoie **que des IDs de parcelles** ; l'API reconstruit la géométrie depuis
  la base. On ne fait jamais confiance à une géométrie envoyée par le client.

### Création d'une LandUnit (pipeline)

1. Vérifier l'existence de toutes les parcelles.
2. Vérifier l'absence de doublon.
3. Vérifier la **contiguïté** (graphe `Adjacent` + vérité finale = géométrie via PostGIS).
4. Calculer l'union spatiale (`ST_Union`).
5. Vérifier que l'union est **continue** (un seul polygone connexe).
6. Calculer la surface totale depuis l'union (`ST_Area`).
7. Créer la LandUnit + les `LandUnitParcel`.

Sélection non contiguë ⇒ **HTTP 422 + ProblemDetails** expliquant quelles parcelles rompent
la continuité ; aucune LandUnit créée.

## API REST

- Tous les retours via **DTOs**, toutes les erreurs via **ProblemDetails** (RFC 7807).
- OpenAPI activé. Health checks (`/health`) incluant Postgres. CORS configurable pour le
  frontend local. Middleware de **correlation id** simple. Logs structurés `ILogger`.

## Frontend

Workspace **Nx** + Angular 21 standalone. Application `apps/web/land-aggregator-web` +
librairies :

- `libs/web/api-client` — services HTTP typés + modèles DTO.
- `libs/web/map` — composant carte Leaflet, couche parcelles GeoJSON, sélection.
- `libs/web/land-unit` — panneaux LandUnit / score / faisabilité / note.
- `libs/web/shared-ui` — composants UI transverses (disclaimer, états loading/empty/error).

Aucun calcul métier côté Angular. Le frontend orchestre l'UX et affiche les résultats backend.

## Stratégie de test

- **Domain.Tests** (xUnit) : scoring, faisabilité, note — purs, sans I/O. **Exécutables partout.**
- **Application.Tests** (xUnit) : use cases avec ports mockés.
- **IntegrationTests** (xUnit + Testcontainers PostGIS) : migrations, endpoints, contiguïté,
  union/surface. Nécessitent **Docker**.
- **Frontend** : tests unitaires (services, composants), Playwright e2e (parcours complet).

## Extensions futures (préparées, non codées en V0)

- **Moteur d'agrégation automatique** (V1) : consommera `ParcelRelation` pour générer des
  candidats `LandUnit`. Point d'extension : service applicatif dédié + table relations déjà
  en place.
- **IA / narration** (V2) : `IOpportunityNarrativeGenerator` avec implémentation V0
  déterministe ; une implémentation LLM pourra être branchée par DI sans toucher le domaine.
  Séparation stricte **calcul déterministe** (scores/faisabilité) vs **rédaction de synthèse**.
