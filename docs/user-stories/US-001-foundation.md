# US-001 — Foundation (socle technique)

- **ID** : US-001
- **Thème** : Plateforme / DevEx
- **Dépendances** : aucune
- **ADR liés** : ADR-004 (modular monolith)

## Contexte

Le dépôt est vide. Avant toute fonctionnalité métier, il faut un socle technique
**reproductible** : solution backend modulaire, workspace frontend, base PostGIS locale,
scripts d'automatisation, CI et documentation. Ce socle conditionne toutes les US suivantes.

## Récit utilisateur

> **En tant que** développeur de l'équipe Land Aggregator,
> **je veux** un environnement de développement prêt à l'emploi (backend, frontend, base de
> données, scripts, CI),
> **afin de** pouvoir construire, lancer et tester le produit en une commande, de façon
> identique sur chaque poste.

## Objectif

Mettre en place :
- la solution **.NET 10** `LandAggregator.sln` avec 4 projets (Domain / Application /
  Infrastructure / Api) et 3 projets de tests ;
- le workspace **Nx + Angular 21** (`apps/web/land-aggregator-web`, `libs/web/*`) ;
- **PostgreSQL/PostGIS** via Docker Compose ;
- les **scripts PowerShell** (`dev-up`, `dev-down`, `run-api`, `run-web`, `migrate`,
  `seed-dev-data`, `test-all`, `test-e2e`, `verify`) ;
- la **CI Azure DevOps** (`azure-pipelines.yml`) ;
- la documentation initiale (`AGENTS.md`, `docs/memory`, ADR, README).

## Périmètre

**Inclus** : structure, configuration, scripts, CI, healthcheck, `.env.example`.
**Exclu** : toute logique métier (parcelles, scoring, etc.) — couverte par US-002+.

## Critères d'acceptation

```gherkin
Scénario : Build backend
  Étant donné un poste avec le SDK .NET 10
  Quand j'exécute `dotnet build apps/api/LandAggregator.sln`
  Alors la compilation réussit sans erreur

Scénario : Build et lint frontend
  Étant donné les dépendances Node installées (pnpm)
  Quand j'exécute `nx build land-aggregator-web` puis `nx run-many -t lint`
  Alors le build réussit et le lint ne remonte aucune erreur

Scénario : Base de données locale
  Quand j'exécute `docker compose up -d`
  Alors un conteneur PostGIS écoute sur le port 5433
  Et le healthcheck passe à l'état "healthy"

Scénario : Secrets
  Étant donné le dépôt
  Alors `.env.example` est présent
  Et `.env` est ignoré par git
  Et aucun secret n'est commité

Scénario : Santé applicative
  Étant donné l'API démarrée et la base disponible
  Quand j'appelle `GET /health`
  Alors je reçois HTTP 200
```

## Règles métier

Aucune règle métier (socle). L'architecture doit respecter le **modular monolith** (ADR-004) :
dépendances `Api → Application → Domain`, `Infrastructure → Application + Domain`.

## Tests attendus

- Build backend (`dotnet build`).
- Build + lint frontend (`nx build`, `nx run-many -t lint`).
- Smoke test `GET /health` (couvert ensuite par les tests d'intégration, US-002).

## Definition of Done

- [ ] `dotnet build` et `nx build` réussissent ;
- [ ] `docker compose up -d` démarre PostGIS (port 5433, healthcheck) ;
- [ ] tous les scripts PowerShell existent et sont exécutables ;
- [ ] `azure-pipelines.yml` build et teste backend + frontend ;
- [ ] `.env.example` fourni, `.env` ignoré, aucun secret commité ;
- [ ] documentation initiale à jour (`AGENTS.md`, `docs/memory`, ADR, README).
