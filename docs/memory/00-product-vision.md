# 00 — Vision produit

## Produit

**Land Aggregator** (nom métier français : **Agrégateur foncier**) est un outil
d'agrégation foncière. Il aide un promoteur, un chasseur foncier ou un investisseur
immobilier à **identifier, composer, analyser et prioriser** des opportunités foncières.

## Problème métier

Une opportunité foncière intéressante n'est presque jamais une parcelle cadastrale isolée.
C'est souvent une **assiette foncière** composée de plusieurs parcelles contiguës qu'il faut
mentalement « assembler » pour atteindre une taille et une constructibilité exploitables.
Aujourd'hui ce travail est manuel, lent, dépendant d'outils SIG hétérogènes et difficile à
expliquer / tracer.

## Utilisateur cible

- Promoteur / aménageur recherchant du foncier mutable.
- Chasseur foncier qualifiant des gisements.
- Investisseur immobilier comparant des opportunités.

Profil : à l'aise avec une carte, pas nécessairement technique. L'outil doit être utilisable
sans connaissance SIG.

## Promesse

> « À partir d'une zone géographique, de parcelles ou d'une stratégie foncière, identifier
> les assiettes foncières potentiellement exploitables, expliquer leur potentiel, leurs
> contraintes et leur niveau de risque. »

## Concept central

Le concept métier pivot est la **`LandUnit`** (assiette foncière), pas la `Parcel`.
Une `LandUnit` contient **1..n** parcelles. Voir `ADR-001` et `01-domain-model.md`.

Chaîne de valeur :

```
Parcel → ParcelRelation/Adjacency → LandUnit → FeasibilityScenario → OpportunityScore → OpportunityNote
```

## Objectif V0

Permettre un parcours complet et **réellement exécutable** :

1. Ouvrir une carte.
2. Visualiser des parcelles fictives (PostGIS).
3. Sélectionner une ou plusieurs parcelles.
4. Créer **manuellement** une `LandUnit` à partir de parcelles **contiguës**.
5. Calculer côté backend la géométrie union et la surface.
6. Calculer un **score d'opportunité déterministe et explicable**.
7. Générer un **scénario de faisabilité** simplifié.
8. Générer une **note d'opportunité** structurée et imprimable.
9. Consulter hypothèses, limites et avertissements.

La V0 **n'implémente pas** l'agrégation automatique. Elle prépare la V1 (graphe parcellaire,
relations d'adjacence, LandUnit multi-parcelles, points d'extension scoring/IA).

## Vision V1

- Import de données cadastrales et urbanistiques **réelles**.
- Gestion de contraintes d'urbanisme.
- Calcul automatique des parcelles adjacentes et **génération de candidats LandUnit**.
- Scoring de combinaisons multi-parcelles, détection d'assiettes cohérentes.
- Données propriétaires (si légalement disponibles), risques, transports, équipements,
  prix / marché / DVF.
- Recherche géographique par stratégie, suivi d'opportunités.

## Vision V2

- Aide IA à la rédaction et à la synthèse (via `IOpportunityNarrativeGenerator`,
  implémentation LLM optionnelle).
- Import et analyse de documents (PLU, etc.).
- Monitoring, observabilité produit, collaboration.

## Non-objectifs (V0)

Auth réelle, données réelles, APIs publiques, scraping, données propriétaires, e-mails, CRM,
pipeline commercial, calcul juridique/financier réel, LLM, PDF backend, microservices,
message broker, Kubernetes, Neo4j, sur-architecture.

## Avertissements métier (obligatoires dans le produit et la note)

> « Cette application fournit une pré-analyse indicative fondée sur des données et règles
> simplifiées. Elle ne remplace pas une étude d'urbanisme, une validation réglementaire, une
> analyse cadastrale officielle, une étude architecturale, une étude financière ou une
> décision d'investissement. »

Les données V0 sont **fictives**. Le produit ne doit jamais laisser croire que les règles
urbanistiques sont complètes, que la constructibilité est juridiquement validée, que le score
est une garantie, que la faisabilité est une étude promotionnelle, ou que les données sont
officielles / à jour.
