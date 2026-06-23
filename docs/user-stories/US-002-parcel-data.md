# US-002 — Parcel Data (données parcellaires)

- **ID** : US-002
- **Thème** : Données / Géospatial
- **Dépendances** : US-001
- **ADR liés** : ADR-002 (PostGIS & CRS)

## Contexte

Tout le parcours métier (carte, sélection, assiette, analyse) repose sur des parcelles dotées
d'une géométrie et d'un zonage. En V0 ces données sont **strictement fictives** mais doivent
être tracées (provenance) et géométriquement correctes.

## Récit utilisateur

> **En tant que** chasseur foncier,
> **je veux** visualiser et consulter des parcelles fiables (référence, surface, zonage,
> géométrie),
> **afin de** disposer d'une base de travail pour composer des assiettes foncières.

## Objectif

Stocker des parcelles fictives (géométrie **EPSG:2154**, zonage `UA/UB/UC/UNKNOWN`), tracées
par un `DataSetVersion`, et les exposer en **GeoJSON 4326** via l'API, avec une fiche détaillée.

## Périmètre

**Inclus** : modèle `Parcel` + `ZoningProfile` + `DataSetVersion`, seed idempotent, endpoints
de lecture, filtres.
**Exclu** : graphe d'adjacence (US-003), données réelles, écriture de parcelles par l'API.

## Données de référence (seed)

| Zone | UrbanPlanningScore | Coefficient |
|---|---|---|
| UA | 90 | 1.20 |
| UB | 75 | 0.90 |
| UC | 60 | 0.60 |
| UNKNOWN | 40 | 0.40 |

≥ 10 parcelles, surfaces **300–2000 m²**, dont des parcelles adjacentes et isolées, au moins
une de chaque zone et une sans zonage (UNKNOWN).

## Critères d'acceptation

```gherkin
Scénario : Seed idempotent
  Quand j'exécute le seed deux fois de suite
  Alors le nombre de parcelles reste identique
  Et aucune donnée n'est dupliquée

Scénario : Liste GeoJSON en 4326
  Quand j'appelle `GET /api/parcels`
  Alors je reçois une FeatureCollection en EPSG:4326
  Et chaque feature porte id, cadastralReference, cityName, areaSquareMeters, zoneCode,
      currentBuildingFootprintSquareMeters

Scénario : Filtre par emprise (bbox)
  Quand j'appelle `GET /api/parcels?bbox=minLon,minLat,maxLon,maxLat`
  Alors seules les parcelles intersectant l'emprise sont renvoyées

Scénario : Filtres attributaires
  Quand j'appelle `GET /api/parcels?zoneCode=UA` ou `?cityCode=99001`
  Alors seules les parcelles correspondantes sont renvoyées

Scénario : Fiche détaillée
  Quand j'appelle `GET /api/parcels/{id}` sur une parcelle existante
  Alors je reçois identité, surface, zonage, géométrie GeoJSON et provenance (DataSetVersion)
  Et un identifiant inconnu renvoie HTTP 404 (ProblemDetails)
```

## Règles métier

- Géométrie **obligatoire, valide, non vide, SRID 2154**, surface **> 0**.
- La surface est **calculée/validée côté backend** depuis la géométrie, jamais fournie par le
  client.
- Les géométries sont stockées en 2154 et **reprojetées en 4326** à la sérialisation.
- Les `ZoningProfile` sont seedés selon le tableau ci-dessus (`docs/memory/01-domain-model.md`).
- Toute donnée provient d'un `DataSetVersion` (provenance tracée).

## Tests attendus

- **Intégration (PostGIS)** : migration, import du seed, `GET /api/parcels`, filtre `bbox`,
  fiche `GET /api/parcels/{id}`.
- **Application** : validation du seed via le pipeline géométrique (GeoJSON 4326 → 2154 →
  surface), zones et plage de surfaces attendues.

## Definition of Done

- [ ] ≥ 10 parcelles fictives seedées (300–2000 m², zones UA/UB/UC/UNKNOWN) ;
- [ ] seed **idempotent** vérifié ;
- [ ] endpoints `GET /api/parcels` et `GET /api/parcels/{id}` documentés OpenAPI ;
- [ ] géométries valides en 2154, sorties en 4326 ;
- [ ] tests d'intégration écrits (exécutés si Docker disponible), tests de seed verts.
