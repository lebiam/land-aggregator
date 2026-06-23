# ADR-004 — Modular monolith

- **Statut** : Accepté
- **Date** : 2026-06-21

## Contexte

Le domaine est encore en construction. Le coût opérationnel des microservices (déploiement,
observabilité, cohérence distribuée) n'est pas justifié à ce stade.

## Décision

Le produit démarre comme un **monolithe modulaire** : un seul déployable backend
(ASP.NET Core), avec des **modules à frontières nettes** (`Domain`, `Application`,
`Infrastructure`, `Api`). Le graphe parcellaire est une **table SQL** (pas de graph DB).

## Justification

- Simplicité de déploiement et de test prioritaire.
- Les frontières de modules permettent une extraction future en service si nécessaire.
- Pas de Neo4j / message broker / Kubernetes en V0 (non-objectifs explicites).

## Conséquences

- Dépendances : `Api → Application → Domain`, `Infrastructure → Application + Domain`.
- Les ports (interfaces) vivent dans `Application`, les adaptateurs dans `Infrastructure`.
- Une éventuelle extraction de module se fait le long de ces frontières.
