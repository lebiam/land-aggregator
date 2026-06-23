# ADR-003 — V0 manuelle, V1 automatique

- **Statut** : Accepté
- **Date** : 2026-06-21

## Contexte

La génération automatique de candidats `LandUnit` (assemblage multi-parcelles optimal) est un
problème combinatoire et métier complexe, à fort risque si lancé trop tôt.

## Décision

- La **V0** permet la **création manuelle** de `LandUnit` par sélection de parcelles contiguës.
- La **V1** sera responsable de la **génération automatique** de candidats à partir du graphe
  `ParcelRelation`.

## Justification

- Réduire le risque technique et **valider le workflow métier** (carte → sélection → assiette
  → score → faisabilité → note) avant d'automatiser.
- Le graphe parcellaire et le modèle multi-parcelles sont déjà en place en V0, donc la V1
  s'ajoute sans refonte.

## Conséquences

- En V0, `ParcelRelation` est calculé (seed) mais **non consommé** pour générer des LandUnits.
- Un point d'extension (service applicatif d'agrégation) est prévu mais non implémenté.
- La contiguïté est vérifiée à la création manuelle (graphe + vérité géométrique PostGIS).
