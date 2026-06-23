# US-006 — Opportunity Scoring (score d'opportunité)

- **ID** : US-006
- **Thème** : Cœur métier / Explicabilité
- **Dépendances** : US-005
- **ADR liés** : ADR-001 (analyse rattachée à la LandUnit)

## Contexte

Une opportunité doit être **priorisable** et surtout **explicable** : l'utilisateur doit
comprendre *pourquoi* une assiette obtient un certain score. Le calcul est **déterministe**
(aucun LLM) et **historisé** (jamais écrasé), pour la traçabilité.

## Récit utilisateur

> **En tant que** investisseur,
> **je veux** un score d'opportunité détaillé et expliqué pour une assiette,
> **afin de** comparer et prioriser mes opportunités en comprenant les facteurs en jeu.

## Objectif

Calculer et persister un `OpportunityScore` (composants 0–100 + score global pondéré +
explication textuelle + snapshot des entrées + version de calcul) ; exposer le dernier score.

## Périmètre

**Inclus** : 6 composants, score global, explication, historisation, endpoints.
**Exclu** : `AcquisitionScore` (aucune donnée propriétaire fiable en V0), tout LLM, critères
géométriques avancés (prévus, non implémentés).

## Règles de calcul (déterministes)

- **UrbanPlanningScore** : moyenne des scores de zone **pondérée par la surface** ; **−10** si
  plusieurs zones distinctes ; borné [0, 100].
- **GeometryScore** (surface totale) : ≥1500 → 90 ; ≥1000 → 75 ; ≥600 → 60 ; sinon 35.
- **ParcelAssemblyScore** (« Complexité parcellaire », nb parcelles) : 1 → 90 ; 2 → 75 ;
  3 → 60 ; >3 → 40.
- **FinancialPotentialScore** (surface plancher estimée = Σ surface×coef) : ≥1500 → 90 ;
  ≥1000 → 75 ; ≥500 → 60 ; sinon 35.
- **LocationScore** = 60 (neutre V0). **RiskScore** = 60 (neutre V0).
- **GlobalScore** = Urban×30% + Geometry×20% + Assembly×15% + Financial×15% + Location×10% +
  Risk×10%, **arrondi à 1 décimale**.

## Exemple de référence

Assiette mono-parcelle UA de 1500 m² : Urban 90, Geometry 90, Assembly 90, Financial 90
(plancher 1800), Location 60, Risk 60 ⇒ **GlobalScore = 84.0**.

## Critères d'acceptation

```gherkin
Scénario : Calcul et persistance
  Quand j'appelle `POST /api/land-units/{id}/score`
  Alors un nouveau score est calculé et persisté (l'ancien n'est pas écrasé)
  Et la réponse contient les 6 composants, le global, l'explication, la version et les warnings

Scénario : Score global d'exemple
  Étant donné une assiette mono-parcelle UA de 1500 m²
  Quand je calcule le score
  Alors GlobalScore = 84.0

Scénario : Pénalité multi-zones
  Étant donné une assiette UA(1000 m²) + UB(1000 m²)
  Alors UrbanPlanningScore = 72.5 (82.5 moyenne pondérée − 10 de pénalité)

Scénario : Explication
  Alors l'explication mentionne points positifs, limites, données manquantes,
      avertissements et la version de calcul

Scénario : Dernier score
  Quand j'appelle `GET /api/land-units/{id}/scores/latest`
  Alors je reçois le score le plus récent (404 si aucun)
```

## Règles métier

- Composants bornés **[0, 100]**, déterministes et reproductibles.
- **Pas d'`AcquisitionScore`** en V0. **Aucun LLM**.
- `CalculationVersion` et `InputsSnapshotJson` persistés pour répondre à « pourquoi ce
  score ? ». Les scores de localisation et de risque portent un **avertissement « provisoire »**.

## Tests attendus

- **Domain (sans I/O)** : UrbanPlanning (UA, multi-zones avec pénalité, même zone sans
  pénalité), Geometry (paliers), Assembly, Financial (paliers), GlobalScore (exemple 84.0),
  génération d'explication, déterminisme, erreur si aucune parcelle.

## Definition of Done

- [ ] `POST .../score` et `GET .../scores/latest` documentés OpenAPI ;
- [ ] scores **reproductibles** et **historisés** (CalculationVersion + InputsSnapshotJson) ;
- [ ] explication déterministe avec positifs/limites/manques/avertissements/version ;
- [ ] tests Domain **exécutés et verts**.
