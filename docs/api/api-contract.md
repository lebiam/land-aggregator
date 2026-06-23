# Contrat d'API — Land Aggregator V0

Base URL dev : `http://localhost:5080`. Erreurs : **ProblemDetails** (RFC 7807,
`application/problem+json`). Géométries en sortie : **GeoJSON EPSG:4326**.

## Santé

### GET /health
200 si l'app est prête (inclut un check PostgreSQL). Sinon 503.

## Parcelles

### GET /api/parcels
Query optionnels : `bbox=minLon,minLat,maxLon,maxLat`, `zoneCode`, `cityCode`.
→ **200** GeoJSON `FeatureCollection`. Chaque feature : `geometry` (4326) + `properties` :
`id, cadastralReference, cityName, areaSquareMeters, zoneCode,
currentBuildingFootprintSquareMeters`.

### GET /api/parcels/{id}
→ **200** fiche détaillée : identité, surface, zonage, géométrie GeoJSON, provenance
(`dataSetVersion`), voisins immédiats (id, type de relation, frontière commune). **404** sinon.

### GET /api/parcels/{id}/neighbors
→ **200** liste `{ parcelId, cadastralReference, relationType, sharedBoundaryMeters? }`.

## LandUnits

### POST /api/land-units
Body : `{ "name": string(≤160), "parcelIds": [guid, ...] (≥1) }`.
Règles : parcelles existantes, sans doublon, **contiguës**. Géométrie reconstruite côté API.
→ **201** `LandUnitDto` complet + header `Location` (GET associé).
→ **400** validation (nom, liste vide). **404** parcelle inconnue.
→ **422** parcelles non contiguës — ProblemDetails listant les parcelles qui rompent la
continuité (`extensions.breakingParcelIds`).

### GET /api/land-units
Query : `status`, `minScore`, `maxScore`, `page`, `pageSize`. → **200** liste paginée
`{ items: LandUnitSummaryDto[], page, pageSize, total }`.

### GET /api/land-units/{id}
→ **200** détails : parcelles membres, surface, géométrie GeoJSON, dernier score, dernier
scénario, dernière note. **404** sinon.

### PATCH /api/land-units/{id}/status
Body : `{ "status": "Draft|ToAnalyze|Interesting|ToContact|Rejected|Converted" }`.
→ **200** LandUnit mise à jour. **400** statut invalide. **404** sinon.

## Score

### POST /api/land-units/{id}/score
Calcule et **persiste** un nouvel `OpportunityScore`.
→ **201** `OpportunityScoreDto` : composants, global, `explanation`, `calculationVersion`,
`inputsSnapshotJson`, `warnings[]`. **404** sinon.

### GET /api/land-units/{id}/scores/latest
→ **200** dernier score. **404** si aucun.

## Faisabilité

### POST /api/land-units/{id}/feasibility
→ **201** `FeasibilityScenarioDto` : surface plancher, logements, parking, `riskLevel`,
`assumptions`, `warnings[]`. **404** sinon.

### GET /api/land-units/{id}/feasibility/latest
→ **200** dernier scénario. **404** si aucun.

## Note d'opportunité

### POST /api/land-units/{id}/opportunity-note
Génère de façon **déterministe** à partir de LandUnit + dernier score + dernier scénario +
zonage + provenance. Déclenche au besoin score/faisabilité manquants (ou renvoie 422 si absents,
selon implémentation — voir code).
→ **201** `OpportunityNoteDto` (toutes les sections §15). **404** sinon.

### GET /api/land-units/{id}/opportunity-note/latest
→ **200** dernière note. **404** si aucune.
