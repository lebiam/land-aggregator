# US-005 — Manual LandUnit Creation (création manuelle d'assiette)

- **ID** : US-005
- **Thème** : Cœur métier
- **Dépendances** : US-002, US-003, US-004
- **ADR liés** : ADR-001 (LandUnit-first), ADR-002 (PostGIS/CRS), ADR-003 (création manuelle)

## Contexte

C'est le **cœur du parcours V0** : transformer une sélection de parcelles **contiguës** en une
**assiette foncière** (`LandUnit`), unité d'analyse de toutes les étapes suivantes (score,
faisabilité, note). La géométrie et la surface doivent être calculées côté backend.

## Récit utilisateur

> **En tant que** promoteur,
> **je veux** créer une assiette foncière à partir de parcelles contiguës que j'ai
> sélectionnées,
> **afin de** l'analyser comme une opportunité unique (potentiel, faisabilité, note).

## Objectif

Implémenter `POST /api/land-units` qui reconstruit la géométrie depuis les parcelles, vérifie
la **contiguïté**, calcule l'**union** et la **surface**, puis persiste la `LandUnit` ; plus la
lecture, la liste et le changement de statut.

## Périmètre

**Inclus** : création (1..n parcelles), contiguïté, union/surface, lecture/liste/statut.
**Exclu** : scoring (US-006), faisabilité (US-007), note (US-008), agrégation automatique (V1).

## Contrat API

- `POST /api/land-units` — body `{ "name": string(≤160), "parcelIds": [guid, …] (≥1) }`
- `GET /api/land-units` — liste paginée (filtres `status`, `minScore`, `maxScore`)
- `GET /api/land-units/{id}` — détails (parcelles, surface, géométrie 4326, derniers résultats)
- `PATCH /api/land-units/{id}/status` — `{ "status": "Draft|ToAnalyze|Interesting|ToContact|Rejected|Converted" }`

## Pipeline de création (source de vérité = géométrie)

1. Valider la requête (nom, liste non vide, sans doublon). 2. Vérifier l'existence des
parcelles. 3. Vérifier la **contiguïté**. 4. Calculer l'**union** spatiale. 5. Vérifier la
**continuité** de l'union. 6. Calculer la **surface** depuis l'union. 7. Créer la `LandUnit` +
les `LandUnitParcel`.

## Critères d'acceptation

```gherkin
Scénario : Assiette mono-parcelle
  Quand je poste { name, parcelIds:[A] }
  Alors je reçois HTTP 201 avec la LandUnit (surface, géométrie 4326, 1 parcelle)
  Et un header Location vers `GET /api/land-units/{id}`

Scénario : Assiette multi-parcelles adjacentes
  Étant donné deux parcelles A et B adjacentes
  Quand je poste { name, parcelIds:[A,B] }
  Alors je reçois HTTP 201
  Et la surface totale égale la surface de l'union (≈ somme des surfaces)

Scénario : Sélection non contiguë
  Étant donné une parcelle de la grille et une parcelle isolée
  Quand je poste la sélection
  Alors je reçois HTTP 422 (ProblemDetails)
  Et `extensions.breakingParcelIds` liste les parcelles qui rompent la continuité
  Et aucune LandUnit n'est créée

Scénario : Validation
  Quand le nom est vide ou dépasse 160 caractères, ou la liste est vide / contient un doublon
  Alors je reçois HTTP 400 (ProblemDetails) avec les erreurs

Scénario : Parcelle inexistante
  Quand un identifiant de parcelle n'existe pas
  Alors je reçois HTTP 404

Scénario : Changement de statut
  Quand j'appelle `PATCH /api/land-units/{id}/status` avec un statut valide
  Alors seul le statut est modifié (HTTP 200) ; un statut invalide renvoie 400
```

## Règles métier

- La **géométrie est la source de vérité finale** (au-delà du graphe d'adjacence).
- La géométrie n'est **jamais** fournie par le client ; l'API la **reconstruit** depuis les
  parcelles existantes.
- **Mono-parcelle autorisé**. `CreatedBy = "local-dev"` en V0. Statut initial `Draft`.
- Surface et union calculées **côté backend** (PostGIS / NetTopologySuite), jamais côté front.

## Tests attendus

- **Intégration (PostGIS)** : mono-parcelle, multi-parcelles adjacentes, **422** non contiguës,
  persistance de l'union et de la surface, lecture/liste/statut.
- **Application** : validators (nom, liste, doublons) ; contiguïté et union via le service
  géométrique (création OK / 422 / 404), vérifiées **sans base de données**.

## Definition of Done

- [ ] pipeline conforme à `docs/memory/02-architecture.md` ;
- [ ] 201 sur sélection contiguë (mono et multi), **422 + breakingParcelIds** sinon ;
- [ ] endpoints documentés OpenAPI ;
- [ ] tests d'intégration écrits (exécutés si Docker) + tests Application verts.
