# ADR-001 — LandUnit-first

- **Statut** : Accepté
- **Date** : 2026-06-21

## Contexte

Le marché foncier raisonne en **opportunités** (assiettes mutables), rarement en parcelle
cadastrale isolée. Une opportunité combine souvent plusieurs parcelles contiguës.

## Décision

Le concept métier **central** du domaine est **`LandUnit`** (assiette foncière), pas `Parcel`.
Une `LandUnit` contient **1..n** parcelles via `LandUnitParcel`.

## Justification

- Une opportunité foncière peut contenir une ou plusieurs parcelles.
- La V0 doit fonctionner avec **une seule** parcelle ; la V1 avec **plusieurs**.
- Modéliser dès la V0 le multi-parcelles évite une refonte coûteuse et prépare le moteur
  d'agrégation automatique (V1) qui s'appuiera sur `ParcelRelation`.

## Conséquences

- Score, faisabilité et note se rattachent à la `LandUnit`, pas à la `Parcel`.
- La géométrie de la `LandUnit` est l'**union** des parcelles, calculée côté PostGIS.
- `Parcel` reste l'unité atomique de données et de provenance.
