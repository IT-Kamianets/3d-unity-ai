# AI.md: 3d-unity-ai (for coding agents)

`com.itkamianets.3d-unity-ai` gives games generic bots: noticing targets, chasing them over a NavMesh, stopping at
attack range, asking the game to attack, giving up when the target is lost, and patrolling in between. The
behaviour numbers and what an attack does belong to the game: there are no monster types, health or loot here.
Namespace `ITKamianets.Engine.AI`, assembly `ITKamianets.Engine.AI` (Runtime, no references) and the optional
`ITKamianets.Engine.AI.Combat`. Needs `com.unity.modules.ai` and `com.unity.modules.physics`; the game bakes the
NavMesh (`com.unity.ai.navigation`). Unity 6000.6. Version in `package.json`.

## Public API by file

| File | Public API |
| --- | --- |
| `Runtime/AiAgent.cs` | `enum AiState { Idle, Patrol, Chase, Attack, Dead, Retreat }`; `AiAgent : MonoBehaviour` (`[RequireComponent(NavMeshAgent)]`): fields `Team`, `SenseRadius`, `LoseRadius`, `LoseSeconds`, `RequireLineOfSight`, `SightBlockers`, `AttackRange`, `AttackCooldown`, `AttackNeedsSight`, `MinDistance`, `TickInterval`, `PatrolPoints`, `PatrolWait`; event `AttackRequested(AiAgent, Transform)`; `State`, `Target`, `Nav`; `Stop()`, `ResetMind()`. |
| `Runtime/AiTarget.cs` | `AiTarget : MonoBehaviour`: static `All` list, `Team`, `Alive`, `EyeHeight`, `Position`, `Eye`. |
| `Runtime/Combat/AiHealthLink.cs` | `AiHealthLink : MonoBehaviour` (`[RequireComponent(Health)]`), `ShareTeam`. Keeps `AiTarget.Alive` and the teams in step with a `Health` and stops a dead agent. |
| `Runtime/*.asmdef`, `Runtime/Combat/*.asmdef` | `ITKamianets.Engine.AI`; `ITKamianets.Engine.AI.Combat` references `ITKamianets.Engine.Combat` and compiles only with the define `ITKP_HAS_COMBAT` (set by a version define when `com.itkamianets.3d-unity-combat` is installed). |

## Usage rules

- Put `AiTarget` on everything bots hunt and keep `Alive` current. Put `AiAgent` next to a `NavMeshAgent` on the bot;
  a bot notices the nearest living `AiTarget` of another team inside `SenseRadius`.
- Do the damage, the animation or the projectile in the `AttackRequested` handler. The package never deals damage.
- Call `Stop()` when the bot dies and `ResetMind()` after a respawn. With `3d-unity-combat` installed, add
  `AiHealthLink` instead of wiring that by hand.
- Ranged attackers: high `AttackRange`, `AttackNeedsSight`, and `MinDistance` to step back (`Retreat`).
- Bots think every `TickInterval` seconds on a staggered tick, not every frame; keep it above zero for many bots.
- Keep game specifics (monster types, tuning, loot) in the game. This package declares no dependency on another
  `3d-unity-*` package; `3d-unity-combat` is optional through the `AI.Combat` assembly only. Do not make it required.

## Traps

- `AiAgent` does nothing while the object is not on a NavMesh (`Nav.isOnNavMesh`), and `Dead` is final until
  `ResetMind()`.
- Line of sight uses a raycast against `SightBlockers` (default everything): set it, or targets behind their own
  colliders may count as blocked.
- `AiTarget.All` is a static list: the game must disable or destroy targets properly so it stays accurate.
- `AiHealthLink` polls `Health` in `Update` because `Health` has no "restored" event.
- Every visible file or folder in this package needs its `.meta` with a unique guid, committed. Create C# files
  in Unity (it writes the `.meta`), or write it by hand and check with `node .release/check-package.mjs`. Never
  rename a file without its `.meta`: references use the guid.

## Verification honesty

CI does not run Unity (no license): C# is not compiled. This package has no `Tests/` folder yet (the roadmap lists
tests that bake a small NavMesh). CI checks the changeset, `package.json`, the `.meta` pairs and the release step.
Compile and try the bots in Unity 6000.6 before opening a pull request and say so in it.

## Releasing

Not by hand. Add `.changeset/<topic>.md`; the owner merges; the "chore(release): publish" pull request bumps
`package.json` and writes `CHANGELOG.md`; merging it creates the tag `v<version>` and a GitHub release.
See `AGENTS.md` and `CONTRIBUTING.md`.
