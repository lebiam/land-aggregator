# 01 — Modèle de domaine

Identifiants publics : `Guid`. Timestamps : `DateTimeOffset` en **UTC**.
Géométries internes : **EPSG:2154** (Lambert-93), `MultiPolygon`. Sortie frontend : EPSG:4326.

## Parcel

Parcelle cadastrale (unité atomique).

| Propriété | Type | Notes |
|---|---|---|
| Id | Guid | PK |
| CadastralReference | string | obligatoire, unique par dataset |
| CityCode | string | code INSEE fictif |
| CityName | string | |
| Section | string | |
| Number | string | |
| Address | string? | |
| AreaSquareMeters | decimal | > 0 |
| Geometry | MultiPolygon | SRID 2154, valide, non vide |
| ZoneCode | string? | référence un ZoningProfile (UA/UB/UC/UNKNOWN) |
| CurrentBuildingFootprintSquareMeters | decimal? | emprise bâtie actuelle |
| DataSetVersionId | Guid | provenance |
| CreatedAt / UpdatedAt | DateTimeOffset | UTC |

Invariants : `CadastralReference` non vide ; `AreaSquareMeters > 0` ; géométrie présente,
valide, non vide, SRID 2154.

## ParcelRelation

Arête du **graphe parcellaire** (représenté en SQL, pas en graph DB — `ADR-004`).

| Propriété | Type | Notes |
|---|---|---|
| Id | Guid | |
| SourceParcelId | Guid | |
| TargetParcelId | Guid | |
| RelationType | ParcelRelationType | Adjacent / Near / Overlap / SameZoningArea |
| SharedBoundaryMeters | decimal? | longueur frontière commune |
| DistanceMeters | decimal? | pour Near |
| ComputedAt | DateTimeOffset | UTC |
| DataSetVersionId | Guid | |

Règles : pas de relation parcelle↔elle-même ; `Adjacent` est **symétrique** et stockée
**sans doublon logique** (on stocke avec `SourceParcelId < TargetParcelId`). En V0 les
relations sont calculées après import du seed. Aucune génération automatique de LandUnit
à partir du graphe en V0.

`ParcelRelationType` : `Adjacent`, `Near`, `Overlap`, `SameZoningArea`.

## LandUnit

Assiette foncière candidate (concept central).

| Propriété | Type | Notes |
|---|---|---|
| Id | Guid | |
| Name | string | obligatoire, ≤ 160 |
| Status | LandUnitStatus | |
| Geometry | MultiPolygon | union des parcelles, SRID 2154 |
| TotalAreaSquareMeters | decimal | calculée backend depuis l'union |
| ParcelCount | int | |
| CreatedAt / UpdatedAt | DateTimeOffset | UTC |
| CreatedBy | string | "local-dev" en V0 |

`LandUnitStatus` : `Draft`, `ToAnalyze`, `Interesting`, `ToContact`, `Rejected`, `Converted`.

## LandUnitParcel

Association LandUnit ↔ Parcel (clé composite `LandUnitId` + `ParcelId`).

| Propriété | Type |
|---|---|
| LandUnitId | Guid |
| ParcelId | Guid |
| AddedAt | DateTimeOffset (UTC) |

Une même parcelle peut appartenir à plusieurs LandUnits candidates.

## ZoningProfile

Règle de zonage **simplifiée** V0 (illustrative, **pas** un calcul légal).

| Propriété | Type |
|---|---|
| Id | Guid |
| ZoneCode | string |
| DisplayName | string |
| UrbanPlanningScore | int |
| BuildableFloorAreaCoefficient | decimal |
| IsFavorable | bool |
| RulesVersion | string |
| Disclaimer | string |

Profils seed :

| ZoneCode | UrbanPlanningScore | Coefficient |
|---|---|---|
| UA | 90 | 1.20 |
| UB | 75 | 0.90 |
| UC | 60 | 0.60 |
| UNKNOWN | 40 | 0.40 |

## FeasibilityScenario

Scénario simplifié, **historisé** (pas d'écrasement).

| Propriété | Type |
|---|---|
| Id | Guid |
| LandUnitId | Guid |
| EstimatedBuildableFloorAreaSquareMeters | decimal |
| EstimatedHousingCount | int |
| EstimatedParkingCount | int |
| RiskLevel | RiskLevel (Low/Medium/High) |
| AssumptionsJson | string |
| CalculationVersion | string |
| CreatedAt | DateTimeOffset (UTC) |

## OpportunityScore

Score **déterministe, explicable, historisé**.

| Propriété | Type |
|---|---|
| Id | Guid |
| LandUnitId | Guid |
| GlobalScore | decimal (1 décimale) |
| UrbanPlanningScore | decimal |
| GeometryScore | decimal |
| LocationScore | decimal |
| ParcelAssemblyScore | decimal (« Complexité parcellaire ») |
| FinancialPotentialScore | decimal |
| RiskScore | decimal |
| Explanation | string |
| CalculationVersion | string |
| InputsSnapshotJson | string |
| CreatedAt | DateTimeOffset (UTC) |

Pas d'`AcquisitionScore` en V0 (aucune donnée propriétaire fiable).

## OpportunityNote

Note structurée, persistée, imprimable.

| Propriété | Type |
|---|---|
| Id | Guid |
| LandUnitId | Guid |
| Title | string |
| Summary | string |
| StrengthsJson / WeaknessesJson / RisksJson / AssumptionsJson / DataProvenanceJson | string |
| Recommendation | string |
| GeneratedAt | DateTimeOffset (UTC) |
| GeneratorVersion | string |

## DataSetVersion

Traçabilité d'un lot de données importé.

| Propriété | Type |
|---|---|
| Id | Guid |
| SourceName | string |
| SourceVersion | string |
| ImportedAt | DateTimeOffset (UTC) |
| Status | DataSetVersionStatus (Imported/Published/Archived/Failed) |
| RecordCount | int |
| Checksum | string? |
| Notes | string? |
