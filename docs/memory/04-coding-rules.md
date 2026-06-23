# 04 — Règles de code

## .NET / Backend

- `Nullable` activé, `TreatWarningsAsErrors` raisonnable, pas de suppression de warning sans
  justification écrite.
- `async`/`await` partout en I/O, propager `CancellationToken`.
- `DateTimeOffset` UTC pour tout timestamp (`DateTimeOffset.UtcNow`).
- DTOs pour toutes les entrées/sorties d'API. **Jamais** d'entité EF exposée.
- FluentValidation pour valider les requêtes applicatives.
- ProblemDetails (RFC 7807) pour toutes les erreurs ; codes : 400 (validation), 404
  (introuvable), 409 (conflit), 422 (règle métier — ex. non contiguïté).
- Pas de generic repository, pas de MediatR sans valeur. Services applicatifs explicites.
- Controllers minces : binding + appel use case + mapping résultat → HTTP.
- Migrations EF Core (pas d'`EnsureCreated` en prod). Schéma versionné.
- Logique métier dans `Domain` (services purs, testables sans I/O).

## Angular / Frontend

- Standalone components, `strict: true` TypeScript, pas de `any` non justifié.
- **Aucun** calcul métier / surface / score / géométrie côté front.
- Services API typés, modèles alignés sur les DTOs backend.
- Pas de souscription RxJS non nettoyée (`takeUntilDestroyed`, `async` pipe, signals).
- Structure par feature ; états **loading / empty / error** systématiques.
- Affichage compréhensible des ProblemDetails. Accessibilité de base. Styles simples.

## Nommage

- Identifiants de code **en anglais**. Libellés / textes UI **en français**.
- Documents produit & User Stories **en français**.
- C# : PascalCase types/membres publics, camelCase locales. TS : camelCase, PascalCase classes.
- Suffixes explicites : `...Service`, `...Repository`, `...Dto`, `...Request`, `...Validator`.

## Tests

- Toute fonctionnalité ⇒ test ajouté/mis à jour. Tests déterministes, lisibles (Arrange/Act/Assert).
- Domain/Application : sans I/O. Intégration : Testcontainers PostGIS. Front : unit + Playwright.
- Ne jamais déclarer un test vert sans exécution réelle.

## Erreurs

- Exceptions de domaine typées (`DomainException`, `NotContiguousException`...) mappées en
  ProblemDetails par un middleware/handler central. Pas de `catch` silencieux.

## Documentation

- Mettre à jour `docs/` impactés. ADR pour décision structurante. OpenAPI + `api-contract.md`.

## Logs

- `ILogger` structuré, messages utiles, **jamais** de donnée sensible. Correlation id par requête.

## Sécurité

- Aucun secret commité (`.env` ignoré, `.env.example` fourni). Données V0 fictives.
- CORS restreint au frontend local. Validation stricte des entrées.

## Géospatial

- Stockage EPSG:2154, sortie 4326. `MultiPolygon` pour Parcel et LandUnit.
- Surfaces/unions **côté PostGIS/backend**. Validation des géométries (valides, non vides).
- Le frontend ne fournit que des IDs ; l'API reconstruit toujours la géométrie.
