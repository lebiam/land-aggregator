# Plan d'implémentation V0

Ordre d'exécution (voir prompt §26). État tenu à jour dans `implementation-log.md`.

1. **Docs** — AGENTS.md, memory, ADR, user stories, plan, api-contract. ✅
2. **Socle** — solution .NET (4 projets + 3 tests), workspace Nx/Angular, docker-compose,
   `.env.example`, scripts, README.
3. **Données** — EF Core + PostGIS, migrations, `DataSetVersion`, seed idempotent
   (parcels.geojson, zoning-profiles.json), calcul d'adjacence.
4. **Parcelles** — entités Parcel/ZoningProfile/ParcelRelation, endpoints parcelles + neighbors.
5. **Carte** — Leaflet, chargement GeoJSON, sélection.
6. **LandUnit** — création manuelle, contiguïté, union spatiale, surface, statut.
7. **Score** — `OpportunityScore` déterministe + tests Domain.
8. **Faisabilité** — `FeasibilityScenario` + tests Domain.
9. **Note** — `OpportunityNote` + `IOpportunityNarrativeGenerator` + impression navigateur.
10. **Qualité** — e2e Playwright, scripts, CI, doc, log final.

## Découpage backend par couche

- **Domain** : entités, enums, value objects (`Crs`, `CalculationVersions`), services purs
  `OpportunityScoringService`, `FeasibilityService`, `OpportunityNoteService`,
  `IOpportunityNarrativeGenerator` + `DeterministicNarrativeGenerator`, exceptions.
- **Application** : ports (`IParcelRepository`, `ILandUnitRepository`, `IZoningRepository`,
  `IGeometryService`, `IUnitOfWork`, `IDataSetVersionRepository`), use cases
  (`CreateLandUnitHandler`, `ScoreLandUnitHandler`, `FeasibilityHandler`, `NoteHandler`,
  `GetParcels...`), DTOs, validators FluentValidation.
- **Infrastructure** : `AppDbContext` (EF Core + Npgsql.NetTopologySuite), configurations,
  migrations, repositories, `PostgisGeometryService` (union/area/contiguïté/transform),
  `SeedService`.
- **Api** : controllers minces, `ProblemDetails` handler, health checks, CORS, correlation id,
  OpenAPI, `Program.cs`.

## Découpage frontend

- `api-client` : modèles + `ParcelApiService`, `LandUnitApiService`.
- `map` : `MapComponent` (Leaflet), `ParcelSelectionService` (signals).
- `land-unit` : `LandUnitPanel`, `ScorePanel`, `FeasibilityPanel`, `OpportunityNotePanel`.
- `shared-ui` : `DisclaimerBanner`, `StateContainer` (loading/empty/error).
- app `land-aggregator-web` : page carte + routing.
