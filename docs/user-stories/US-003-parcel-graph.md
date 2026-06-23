# US-003 — Parcel Graph (graphe parcellaire)

- **ID** : US-003
- **Thème** : Données / Géospatial
- **Dépendances** : US-002
- **ADR liés** : ADR-003 (V0 manuelle / V1 automatique), ADR-004 (graphe en SQL)

## Contexte

La V1 (génération automatique de candidats `LandUnit`) reposera sur un **graphe parcellaire**.
Plutôt que d'introduire une base graphe, on le matérialise dès la V0 dans une table SQL
(`ParcelRelation`). En V0 il sert surtout à la **contiguïté** et à l'affichage des voisins.

## Récit utilisateur

> **En tant que** chasseur foncier,
> **je veux** connaître les parcelles **adjacentes** à une parcelle donnée,
> **afin de** repérer les regroupements possibles pour une future assiette foncière.

## Objectif

Calculer et stocker les relations de voisinage (`ParcelRelation`, type `Adjacent`) après le
seed, et les exposer via un endpoint « voisins ».

## Périmètre

**Inclus** : calcul d'adjacence, persistance sans doublon, endpoint `neighbors`.
**Exclu** : génération automatique de `LandUnit` (V1), types `Near/Overlap/SameZoningArea`
au-delà de leur définition (non calculés en V0).

## Critères d'acceptation

```gherkin
Scénario : Calcul d'adjacence après seed
  Quand le seed est exécuté
  Alors les relations Adjacent entre parcelles qui se touchent sont calculées et persistées
  Et la longueur de frontière commune est renseignée lorsqu'elle est disponible

Scénario : Voisins d'une parcelle
  Quand j'appelle `GET /api/parcels/{id}/neighbors`
  Alors je reçois la liste des voisins avec parcelId, cadastralReference, relationType
      et sharedBoundaryMeters (si disponible)

Scénario : Pas de doublon logique
  Étant donné deux parcelles A et B adjacentes
  Alors une seule relation est stockée (canonique : SourceParcelId < TargetParcelId)

Scénario : Pas d'auto-relation
  Alors aucune relation ne relie une parcelle à elle-même

Scénario : Parcelle isolée
  Quand j'appelle `neighbors` sur une parcelle isolée
  Alors je reçois une liste vide
```

## Règles métier

- **Adjacence symétrique**, stockée **une seule fois** (`SourceParcelId < TargetParcelId`).
- **Pas de relation parcelle ↔ elle-même**.
- Calcul via géométrie PostGIS (`ST_Touches` / `ST_DWithin` avec tolérance faible) ; la
  géométrie reste la **source de vérité**.
- Recalcul **idempotent** : les relations du dataset sont régénérées (pas d'accumulation).
- **Aucune** génération automatique de `LandUnit` à partir du graphe en V0 (ADR-003).

## Tests attendus

- **Intégration (PostGIS)** : calcul d'adjacence sur le seed, endpoint `neighbors`, absence de
  doublon et d'auto-relation.
- **Application** : sur le seed, les cellules adjacentes de la grille sont détectées et les
  parcelles isolées n'ont pas de voisin (vérifié via le service géométrique, sans DB).

## Definition of Done

- [ ] relations `Adjacent` calculées de façon **reproductible** après seed ;
- [ ] `GET /api/parcels/{id}/neighbors` documenté OpenAPI ;
- [ ] invariants (symétrie, canonicité, pas d'auto-relation) garantis ;
- [ ] tests écrits (intégration + géométrie).
