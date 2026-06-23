# US-004 — Map and Selection (carte & sélection)

- **ID** : US-004
- **Thème** : Frontend / Expérience utilisateur
- **Dépendances** : US-002, US-003
- **ADR liés** : ADR-002 (4326 côté front)

## Contexte

L'utilisateur cible n'est pas forcément un spécialiste SIG. Il doit **voir** les parcelles sur
une carte et **les sélectionner** simplement pour composer une assiette, sans manipuler de
géométrie ni effectuer de calcul.

## Récit utilisateur

> **En tant que** promoteur,
> **je veux** ouvrir une carte, cliquer sur des parcelles et constituer une sélection,
> **afin de** préparer la création d'une assiette foncière sans connaissance technique.

## Objectif

Afficher les parcelles (Leaflet, fond OpenStreetMap) et permettre la **sélection / désélection
multiple**, avec une fiche parcelle et un panneau de sélection.

## Périmètre

**Inclus** : page carte, chargement GeoJSON, fiche parcelle, panneau de sélection, activation
du bouton de création.
**Exclu** : la création effective de l'assiette (US-005), tout calcul métier côté front.

## Écrans / libellés (français)

« Carte des opportunités », « Détails de la parcelle », « Parcelles sélectionnées »,
« Créer une assiette foncière », « Surface totale ».

## Critères d'acceptation

```gherkin
Scénario : Chargement des parcelles
  Quand j'ouvre la page « Carte des opportunités »
  Alors les parcelles visibles sont chargées depuis l'API et dessinées sur la carte
  Et l'attribution OpenStreetMap est affichée

Scénario : Détails d'une parcelle
  Quand je clique sur une parcelle
  Alors le panneau « Détails de la parcelle » affiche référence, surface, zonage et voisins

Scénario : Sélection / désélection
  Quand je clique sur une parcelle non sélectionnée
  Alors elle est ajoutée à la sélection et le compteur s'incrémente
  Quand je clique de nouveau dessus (ou sur « retirer »)
  Alors elle est retirée de la sélection

Scénario : Activation du bouton de création
  Étant donné une sélection vide ou un nom vide
  Alors le bouton « Créer une assiette foncière » est désactivé
  Quand la sélection contient ≥ 1 parcelle et un nom est saisi
  Alors le bouton devient actif

Scénario : États d'interface
  Alors les états chargement / vide / erreur sont gérés explicitement
  Et un échec de l'API affiche un message compréhensible
```

## Règles métier

- **Aucun calcul métier côté front** (ni surface, ni score, ni géométrie).
- Le front n'envoie **que des identifiants** de parcelles à l'API.
- Les géométries reçues sont en **EPSG:4326** (GeoJSON).
- Souscriptions RxJS nettoyées (`takeUntilDestroyed`), composants standalone, TypeScript strict.

## Tests attendus

- **Front unitaires** : service parcelles (construction des requêtes, ex. `bbox`), service de
  sélection (toggle/clear/compteur), rendu/lecture des parcelles, activation du bouton, états
  loading/erreur.

## Definition of Done

- [ ] page carte fonctionnelle (Leaflet + OSM, attribution correcte) ;
- [ ] fiche parcelle et panneau de sélection opérationnels ;
- [ ] bouton de création activé seulement si sélection + nom valides ;
- [ ] états loading / empty / error gérés ; accessibilité de base ;
- [ ] tests unitaires frontend verts ; lint vert.
