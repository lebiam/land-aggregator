# US-007 — Feasibility Scenario (scénario de faisabilité)

- **ID** : US-007
- **Thème** : Cœur métier / Aide à la décision
- **Dépendances** : US-005, US-006
- **ADR liés** : ADR-001

## Contexte

Après le score, l'utilisateur veut une **pré-estimation illustrative** du potentiel
constructible (surface plancher, logements, stationnement, niveau de risque). Ce scénario est
volontairement simplifié, **déterministe** et **historisé** ; il ne constitue **jamais** une
étude promotionnelle, architecturale, technique ou financière.

## Récit utilisateur

> **En tant que** promoteur,
> **je veux** une estimation indicative du programme réalisable sur une assiette,
> **afin de** juger rapidement de son intérêt avant d'engager des études coûteuses.

## Objectif

Calculer et persister un `FeasibilityScenario` (surface plancher, logements, stationnement,
niveau de risque, hypothèses, disclaimer) et exposer le dernier scénario.

## Périmètre

**Inclus** : calcul déterministe, hypothèses tracées, disclaimer, endpoints.
**Exclu** : tout calcul réglementaire/financier réel, étude de programmation détaillée.

## Règles de calcul (déterministes)

- **Surface plancher estimée** = Σ (surface parcelle × coefficient de zonage).
- **Logements** = `floor(surfacePlancher / 65)` (65 m² / logement).
- **Stationnement** = `ceil(logements × 1.2)`.
- **Niveau de risque** (depuis le score global) : Low si ≥ 75 ; Medium si 55–75 ; High si < 55.
- **AssumptionsJson** : version de calcul, coefficients de zonage utilisés, surface moyenne par
  logement, ratio de stationnement, date de calcul, disclaimer.

## Exemples de référence

- UA, 1000 m² ⇒ plancher 1200 ; logements `floor(1200/65)=18` ; parking `ceil(18×1.2)=22`.
- UB, 1000 m² ⇒ plancher 900 ; logements 13 ; parking 16.

## Critères d'acceptation

```gherkin
Scénario : Calcul et persistance
  Quand j'appelle `POST /api/land-units/{id}/feasibility`
  Alors un scénario est calculé et persisté (sans écraser les précédents)
  Et la réponse contient surface plancher, logements, stationnement, niveau de risque,
      hypothèses et avertissement

Scénario : Faisabilité UA 1000 m²
  Alors surface plancher = 1200 m², logements = 18, stationnements = 22

Scénario : Niveau de risque
  Étant donné un score global de 80 / 60 / 40
  Alors le niveau de risque vaut respectivement Low / Medium / High

Scénario : Hypothèses et disclaimer
  Alors AssumptionsJson contient version, coefficients, 65 m²/logement, ratio 1.2, date et disclaimer
  Et le disclaimer « pré-estimation indicative … ne remplace pas une étude … » est attaché

Scénario : Dernier scénario
  Quand j'appelle `GET /api/land-units/{id}/feasibility/latest`
  Alors je reçois le scénario le plus récent (404 si aucun)
```

## Règles métier

- Pré-estimation **indicative**, jamais une étude. Coefficients = `ZoningProfile` V0.
- Calcul **déterministe** et **historisé** ; `CalculationVersion` persistée.
- Disclaimer **obligatoire** sur chaque scénario.

## Tests attendus

- **Domain (sans I/O)** : faisabilité UA, UB, multi-zones ; calcul des logements et du
  stationnement ; niveaux de risque selon le score ; présence des hypothèses et du disclaimer ;
  erreur si aucune parcelle.

## Definition of Done

- [ ] `POST .../feasibility` et `GET .../feasibility/latest` documentés OpenAPI ;
- [ ] scénario **reproductible** et **historisé** ; hypothèses + disclaimer présents ;
- [ ] tests Domain **exécutés et verts**.
