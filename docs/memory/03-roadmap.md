# 03 — Roadmap

## V0 — Création manuelle (périmètre actuel)

- Carte + chargement de parcelles fictives PostGIS.
- Sélection de parcelles, création **manuelle** de LandUnit (contiguës).
- Calcul backend géométrie union + surface.
- Score déterministe explicable + faisabilité illustrative + note imprimable.
- Graphe parcellaire (`ParcelRelation`) calculé sur le seed, **sans** génération auto.

**Critère de sortie V0 → V1** : parcours complet fonctionnel de bout en bout, scores
explicables et historisés, tests Domain/Application verts, e2e du parcours principal vert
quand l'environnement le permet, documentation à jour.

## V1 — Agrégation automatique

- Import de données cadastrales / urbanistiques réelles + versioning dataset.
- Calcul automatique d'adjacence à grande échelle, génération de **candidats LandUnit**.
- Scoring de combinaisons multi-parcelles, détection d'assiettes cohérentes.
- Contraintes d'urbanisme, risques, transports, équipements, prix/marché/DVF.
- Recherche par stratégie, suivi d'opportunités.

**Critère de sortie V1 → V2** : qualité des candidats validée sur jeu réel, performance du
calcul de graphe acceptable, scoring multi-parcelles évalué, données réelles tracées.

## V2 — IA, documents, monitoring

- Aide IA à la rédaction/synthèse (implémentation LLM de `IOpportunityNarrativeGenerator`).
- Import et analyse de documents (PLU…).
- Monitoring, observabilité produit, collaboration multi-utilisateurs, auth réelle.

## Principes de passage entre étapes

1. Ne pas démarrer une étape tant que les critères de sortie de la précédente ne sont pas tenus.
2. Toute donnée réelle entre **uniquement** via un `DataSetVersion` tracé.
3. Toute brique IA reste optionnelle et séparée du calcul déterministe.
