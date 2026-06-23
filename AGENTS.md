# AGENTS.md — Land Aggregator (Agrégateur foncier)

> Ce fichier est **obligatoire à lire** avant toute modification du dépôt par un agent
> (humain ou IA). Il fait foi sur l'architecture et les règles de travail.

## 0. Protocole de lecture du contexte

Avant toute modification, dans l'ordre :

1. Lire ce fichier `AGENTS.md`.
2. Lire `docs/memory/` (00 à 05).
3. Lire les ADR pertinents dans `docs/adr/`.
4. Lire la User Story concernée dans `docs/user-stories/`.
5. Vérifier `git status`.

## 1. Règles d'architecture non négociables

- **LandUnit-first** : le concept métier central est `LandUnit` (assiette foncière),
  pas `Parcel`. Une `LandUnit` contient 1..n parcelles. Voir `ADR-001`.
- **Modular monolith** : un seul déployable, frontières de modules nettes
  (Domain / Application / Infrastructure / Api). Voir `ADR-004`.
- **Jamais de logique métier dans les controllers.** Les controllers sont minces et
  délèguent à des services applicatifs (`apps/api/src/LandAggregator.Application`).
- **Jamais de calcul métier dans Angular.** Le frontend affiche ce que le backend calcule
  (surface, score, faisabilité, géométrie union). Voir `docs/memory/04-coding-rules.md`.
- **Jamais d'entité EF Core exposée par l'API.** Toujours passer par des DTOs.
- **Géométries stockées en EPSG:2154 (Lambert-93), renvoyées au frontend en EPSG:4326.**
  Voir `ADR-002`. Le frontend n'envoie **que des IDs de parcelles** ; l'API reconstruit
  toujours la géométrie depuis la base.
- **Pas de generic repository, pas de MediatR gratuit, pas de microservice, pas de
  message broker, pas de graph database** en V0. Le graphe parcellaire est une table SQL.

## 2. Règles métier (explicabilité & prudence)

- Tout score est **déterministe, explicable, versionné** (`CalculationVersion`) et
  conserve un `InputsSnapshotJson`. On ne réécrit jamais un résultat : on en crée un nouveau.
- Tout calcul doit pouvoir répondre à « **pourquoi ce score ?** ».
- Aucun appel LLM en V0. Génération de note **déterministe** via
  `IOpportunityNarrativeGenerator`.
- Les résultats V0 **ne sont jamais** présentés comme un conseil juridique, fiscal,
  urbanistique ou financier. Chaque sortie porte un disclaimer (voir
  `docs/memory/00-product-vision.md`).
- Données V0 **strictement fictives et locales**.

## 3. Definition of Done (DoD)

Une tâche est terminée seulement si :

- [ ] build backend réussi (`dotnet build apps/api/LandAggregator.sln`) ;
- [ ] tests backend réussis (au minimum Domain + Application ; intégration si Docker dispo) ;
- [ ] build frontend réussi ;
- [ ] lint frontend réussi ;
- [ ] tests frontend réussis ;
- [ ] tests e2e réussis **lorsque l'environnement le permet** ;
- [ ] documentation impactée mise à jour (`docs/`, `README.md`, ADR si décision structurante) ;
- [ ] aucun secret commité ;
- [ ] API documentée (OpenAPI + `docs/api/api-contract.md`) ;
- [ ] scénario V0 fonctionnel de bout en bout.

## 4. Règles de contribution

- Toujours ajouter / mettre à jour les tests d'une fonctionnalité.
- Toujours mettre à jour les documents impactés.
- Créer un **ADR** pour toute décision structurante.
- **Ne pas** implémenter la V1 automatique (agrégation auto de LandUnits) sans demande explicite.
- Toute fonctionnalité doit être validée par une **commande exécutable** (voir `scripts/`).
- Ne pas désactiver de warnings sans justification écrite.
- Ne pas commiter automatiquement : laisser l'utilisateur committer.

## 5. Procédure de validation avant fin de tâche

1. Lancer `scripts/verify.ps1` (ou les commandes équivalentes) et **reporter les résultats réels**.
2. Ne jamais déclarer un test « vert » sans l'avoir exécuté.
3. En cas de blocage réel (ex. SDK/Docker absent), le documenter dans
   `docs/implementation-log.md` avec la commande et la sortie exacte.
