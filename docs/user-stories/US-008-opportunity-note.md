# US-008 — Opportunity Note

## Contexte
Synthèse lisible et imprimable d'une opportunité, traçable et prudente.

## Objectif
Générer une `OpportunityNote` **déterministe** (via `IOpportunityNarrativeGenerator`) à partir
de la LandUnit, du dernier score, du dernier scénario, du zonage et de la provenance.

## Critères d'acceptation
- `POST /api/land-units/{id}/opportunity-note` génère et persiste une note.
- Contient : titre, référence LandUnit, localisation, parcelles, surface, zonage, score global +
  détail, faisabilité, points forts, points de vigilance, risques/données manquantes,
  hypothèses, provenance, recommandation, disclaimer réglementaire.
- Recommandation : ≥ 75 « À approfondir » ; ≥ 55 « À qualifier » ; < 55 « À écarter ou à
  investiguer avec prudence ».
- `GET /api/land-units/{id}/opportunity-note/latest`.
- Frontend : affichage lisible + bouton « Imprimer / Enregistrer en PDF » (impression navigateur).

## Règles métier
Génération déterministe, `GeneratorVersion` tracée. Aucun LLM, aucun PDF backend en V0.

## Tests attendus
Domain : recommandation par seuil, structure de note. Front : rendu + bouton impression.

## Definition of Done
Note persistée, imprimable, tests verts (exécutés), endpoint documenté.
