# ADR-002 — PostGIS & CRS

- **Statut** : Accepté
- **Date** : 2026-06-21

## Contexte

Le produit cible d'abord le territoire **français** et nécessite des calculs métriques fiables
(surface, distance, frontière commune, union).

## Décision

- Les géométries internes sont stockées dans **PostgreSQL/PostGIS en EPSG:2154** (Lambert-93).
- Les réponses **GeoJSON** destinées au frontend sont renvoyées en **EPSG:4326** (WGS84).
- `Parcel.Geometry` et `LandUnit.Geometry` sont des **`MultiPolygon`**.

## Justification

- EPSG:2154 est un système projeté métrique adapté à la France métropolitaine : surfaces et
  distances en **mètres** sans reprojection coûteuse.
- Leaflet et le standard GeoJSON attendent du **WGS84 (4326)** côté client.

## Conséquences

- Toute écriture vérifie `SRID = 2154`, géométrie valide et non vide.
- Surface et union sont calculées en 2154 (PostGIS `ST_Area`, `ST_Union`), jamais côté front.
- Une transformation 2154 → 4326 est appliquée à la sérialisation GeoJSON
  (`ST_Transform` / ProjNet).
- Le seed est fourni en 4326 (lon/lat lisibles) et reprojeté en 2154 à l'import.
