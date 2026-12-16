# 3d-unity-ai

Generic bots for Unity games on the IT Kamianets 3D Engine: noticing, chasing, attacking, giving up, patrolling.

### Install

In Unity open Window > Package Manager > + > Add package from git URL and enter the URL with the version tag:

```text
https://github.com/IT-Kamianets/3d-unity-ai.git#v<version>
```

or add it to `Packages/manifest.json` of the game (pin a tag, never a branch):

```json
{
  "dependencies": {
    "com.itkamianets.3d-unity-ai": "https://github.com/IT-Kamianets/3d-unity-ai.git#v0.3.0"
  }
}
```

The versions are the tags `v0.3.0`, `v0.4.0` and so on, listed on the [releases page](https://github.com/IT-Kamianets/3d-unity-ai/releases) with their changelog. Unity needs 6000.6 or newer.

### Logic

- `AiTarget` marks what bots hunt (the player, a rival, a caravan): a team number and an `Alive` flag the game keeps up to date.
- `AiAgent` goes on the bot next to a Unity `NavMeshAgent`. Every `TickInterval` seconds it
  - **notices** the nearest `AiTarget` of another team inside `SenseRadius`, if walls do not block the view (`RequireLineOfSight`);
  - **chases** it over the NavMesh;
  - **attacks**: inside `AttackRange` it stops, turns to face the target and raises `AttackRequested` every `AttackCooldown` seconds. The game's handler does the damage, plays the animation or fires the projectile;
  - **gives up** when the target is dead or further than `LoseRadius` for `LoseSeconds`, and walks back home or on to its patrol points.
- **Ranged attackers** set `AttackRange` high, `AttackNeedsSight` (they close in until they can see the target) and `MinDistance` (they step back, still attacking, when the target comes closer): state `Retreat`.
- States: `Idle`, `Patrol`, `Chase`, `Attack`, `Retreat`, `Dead` (`Stop()` switches the bot off for good).
- Bots think on a staggered, adjustable tick, not every frame, so many bots stay cheap.

The game bakes the NavMesh (with `com.unity.ai.navigation`), chooses the numbers (how far a bot sees, how hard it hits) and decides what an attack is. This package has no monster types, no health, no loot.

### With combat

`AiHealthLink` (in the optional `ITKamianets.Engine.AI.Combat` assembly, compiled when `3d-unity-combat` is installed) joins a `Health` to the `AiTarget` and `AiAgent` on the same object: the target is alive while the health is, teams follow the health, and the agent stops when it dies and wakes after `Restore`.

### Status

v0.2: `AiAgent`, `AiTarget`, `AiState`; ranged attackers (`AttackNeedsSight`, `MinDistance`, `Retreat`). Used by Temnorid Arena, Conquest and Dungeons.

### Roadmap

- Groups that share what they see.
- Tests that bake a small NavMesh.
