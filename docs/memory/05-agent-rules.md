# 05 — Règles agent

## Protocole de lecture du contexte

Avant toute modification : lire `AGENTS.md`, puis `docs/memory/00..05`, puis les ADR et la
User Story concernés, puis `git status`. Ne pas commencer à coder avant d'avoir le contexte.

## Règles de mise à jour de la mémoire

- Les fichiers `docs/memory/` sont la **source de vérité** produit/archi. Les tenir à jour.
- Toute décision structurante ⇒ nouvel **ADR** (`docs/adr/ADR-XXX-*.md`), jamais réécrire
  un ADR accepté (le superseder).
- Mettre à jour `docs/implementation-log.md` avec les résultats **réels** (commande + sortie).

## Interdiction de contourner les règles de domaine

- Ne jamais déplacer du calcul métier vers les controllers ou vers Angular.
- Ne jamais exposer une entité EF.
- Ne jamais faire confiance à une géométrie cliente.
- Ne jamais implémenter la V1 automatique sans demande explicite.
- Ne jamais présenter une sortie V0 comme un conseil juridique/fiscal/urbanistique/financier.

## Procédure de validation avant fin de tâche

1. Exécuter les builds et tests réellement (`scripts/verify.ps1` ou commandes équivalentes).
2. Reporter les **résultats réels** (jamais inventer un succès de test).
3. Documenter tout blocage réel (SDK/Docker absent) dans `docs/implementation-log.md`.
4. Vérifier la Definition of Done d'`AGENTS.md`.
5. Ne pas committer automatiquement ; laisser l'utilisateur committer.
