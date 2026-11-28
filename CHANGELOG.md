# Changelog

## 0.3.0

Fixes from the November 2026 code review:

- A target that dies is dropped at once. `AttackNeedsSight` works without `RequireLineOfSight`. Patrols wait at each point.
- `AiHealthLink` (optional assembly, compiled with `3d-unity-combat`) keeps `AiTarget.Alive` and the teams in step with `Health` and stops a dead agent.
- Engine dependencies are declared in `package.json`, so a registry resolves the whole tree.

## 0.2.0

- Ranged attackers: `AttackNeedsSight`, `MinDistance`, `AiState.Retreat`.

## 0.1.0

- `AiAgent`, `AiTarget`, `AiState`: sensing, chasing over a NavMesh, attack requests, target loss, patrol.
