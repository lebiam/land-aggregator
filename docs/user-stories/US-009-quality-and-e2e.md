# US-009 — Quality and E2E

## Contexte
Garantir que la V0 est testable, documentée et reproductible de bout en bout.

## Objectif
Finaliser tests, scripts, documentation, CI et un scénario end-to-end Playwright.

## Critères d'acceptation
- `scripts/verify.ps1` enchaîne format/build/tests backend, lint/tests/build frontend, e2e si
  possible, et échoue au premier problème.
- Tests Domain et Application **exécutés et verts**.
- Tests d'intégration écrits (exécutés si Docker disponible).
- Tests frontend unitaires verts.
- Scénario Playwright : carte → 2 parcelles adjacentes → assiette → score → faisabilité → note →
  sections visibles.
- README complet, `implementation-log.md` avec **résultats réels**.

## Règles métier
Ne jamais déclarer un test vert sans l'avoir exécuté. Documenter les blocages réels.

## Tests attendus
Tout le harnais ci-dessus.

## Definition of Done
DoD globale d'`AGENTS.md` satisfaite ou écarts documentés.
