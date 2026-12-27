# Breaking changes

What games must change when they move to a new version of this package. Newest first. While the package is
`0.x`, a breaking change is a `minor` bump; list it here in the same pull request.

## 0.4.0

Needs Unity 6000.7 or newer. Upgrade the project first, or stay on the previous tag. No API was removed.

## 0.3.0

No API was removed. Behaviour changed: a target that dies is dropped at once, `AttackNeedsSight` now works without
`RequireLineOfSight`, and patrols wait at each point (`PatrolWait`). Check bots that relied on the old behaviour.

## 0.2.0

None. Adds ranged attackers (`AttackNeedsSight`, `MinDistance`, `AiState.Retreat`); a `switch` over `AiState` should
handle `Retreat`.

## 0.1.0

First release; nothing to migrate.
