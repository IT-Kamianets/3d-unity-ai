# Changelog

## Unreleased

Fixes from the November 2026 code review:

- A target that dies is dropped at once. `AttackNeedsSight` works without `RequireLineOfSight`. Patrols wait at each point.

## 0.2.0

- Ranged attackers: `AttackNeedsSight`, `MinDistance`, `AiState.Retreat`.

## 0.1.0

- `AiAgent`, `AiTarget`, `AiState`: sensing, chasing over a NavMesh, attack requests, target loss, patrol.
