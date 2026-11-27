# PirateModule

Lobby pirates: server-owned bodies that look and move like players and live on their own rock island in the lobby.
Built step by step from the spec "Lobby pirates" (2026-11-27). **Done:** step 1 (the island, the prefab, the server
spawn, the drift off the island, the explosion reaction) and step 2 (the brain: walk between the walk points, rest,
and drift back to the island after being blown off — the last one asked by the user instead of the spec's "does not
come back"), step 3 (stop and look at the nearest living player within 50 m — the user's number instead of the
spec's 6 m), step 4 (health 100, damage from players' weapons and explosions, punch and shot reactions like a
player's, lying while knocked down, a health bar over the head — the bar asked by the user), step 5 (death: a limp
corpse for 10 s, then removed; a new pirate 30 s later at a free walk point no player sees). Next: the fall-off death,
then the late-join and two-player pass.

## Key places
- Assembly `Features.PirateModule` (`Scripts/`, layer 6): Mirror, Zenject, CharacterMovable, Connection, ShipModule
  (the overboard areas and rule for the drift), BehaviourTreeModule (+ `.Network`). Tests:
  `Features.PirateModule.Editor.Tests` (EditMode: the spawn point, walk, sight and return rules). Also references
  PlayerLifeModule (the server list of player bodies the pirates see), WeaponModule.Contracts and
  ExplosionModule.Contracts (health as a weapon target and an explosion receiver).
- `PirateConfiguration` (`GameResources/Configurations/PirateConfiguration_Default.asset`, Addressables group
  `Configurations`, bound in `ConfigurationInstaller`): the prefab, how many pirates (3), the body colour, and the
  brain's numbers (thinks 10 times a second, walk pace, arrive distance, give-up time, rest 2–5 s, the way back's height, clearance and edge margin, watch distance 50 m).
- `PirateModuleInstaller` (installed in `GlobalSceneInstaller`): the spawn service, the spawn point, walk, sight and
  return rules, `PirateSenses`, the prefab registration and the drift system.

## Island and spawn
- `LobbyScene` → `RockIslands/Island_Pirates`: a rock island further from the spawn than the others, built like them.
  Its floors are in the lobby's `OverboardArea`, so standing on it is "inside" for the drift rules.
- `PirateIsland` (NetworkBehaviour on the island) holds the `PirateWalkPoint`s (`PirateWalkPoints/PirateWalkPoint_0..5`).
  In `OnStartServer` it asks `PirateSpawnService` to spawn the configured number at distinct random points
  (`PirateSpawnPointRule`, tested). A pirate is instantiated, moved into the island's scene (it goes away with the
  lobby) and `NetworkServer.Spawn`ed without an owner. Its components are injected on every peer by the prefab's
  `ZenAutoInjecter`, like a player's.
- `PiratePrefabRegistrationSystem` registers the prefab with the Mirror client on every client start.

## The body
- `Pirate.prefab` is the player's body without the human player's parts (camera, input, inventory, profile, player life,
  spectator, hand/Grab, emotes, weapons, attack, ship rider). Components are on the prefab with serialized references.
- **Who simulates it:** `BodySimulationAuthority` (FloatingControllerModule) — the owner of a player's body, or the
  server for a body nobody owns. Movement, float spring, carrier riding, ragdoll and the replica's state packets use it
  instead of `isOwned`, so the server simulates a pirate the way an owner simulates a player, and clients show a copy
  through PlayerReplicaModule.
- `PirateBodyDriver` hands the movement `PirateMovementControls` on the server (`CharacterMovableBase.SetServerInput`)
  and turns the body (`CharacterMovableBase.SetServerLook`; copies get the look through the state packets). The
  controls carry the brain's walk wish and, while drifting, its push (`IDriftSteering`, read by `CharacterDrift`).
- The walk animation follows the wish's length like a player's stick, not the body's speed: keep the walk pace at 1
  (the player's walk) or the legs play the slower walk of the blend.
- `PirateBodyColor` paints the body in the configured colour through a property block, on every peer.
- Reactions copied from the player's prefab with the player's numbers: `PlayerExplosionReaction` (an explosion throws
  the ragdoll and knocks it limp), `Target` + `PlayerHitPush` (a punch on the head; the server sees the attacker's copy
  land it and pushes the real body), `PlayerWeaponImpactReaction` (a shot pushes the struck limb, may knock down).
- **Health:** `PirateHealth` (server value, `SyncVar`, shown in the inspector) is a weapon target under its own id range
  (`TARGET_ID_BASE + netId`, registered in `IWeaponTargetRegistry`) and an explosion receiver. `PirateWeaponTargetPart`
  on each of the 21 solid colliders reports a struck collider as that target, so a player's shot does its
  `WeaponDefinition` damage. An explosion does `ExplosionDamage` (60) scaled by the wave's speed at the pirate over
  `ExplosionFullDamageSpeed` (20 m/s) (`PirateDamageRule`, tested). At 0 the pirate stops taking damage and dies.
- **Death:** `PirateDeath` watches the synced health on every peer (a late joiner too): at 0 the ragdoll goes limp
  for longer than the corpse lies (`RagdollKnockdown`) and the health bar hides. The server removes the pirate after
  `CorpseSeconds` (10) and queues its island in `PirateRespawnSystem` (`IPirateRespawnQueue`): after `RespawnSeconds`
  (30) `PirateSpawnService.ServerTrySpawnUnseen` puts a new pirate at a walk point with no living pirate within 1.5 m
  that no living player can see (`PirateSenses.CanAnyPlayerSee`: a ray from the player's head to the point's chest
  height not blocked by world colliders; bodies do not block); with no such point it retries every second. An island
  gone with its lobby drops its queued respawns.
- `HealthBar` child: a world-space canvas over the head with a red fill as wide as the health share
  (`PirateHealthBar`, faces each peer's camera).
- **Drift:** `PirateDriftSystem` (server, every 0.2 s) checks every spawned `PirateDrift` with the loose items' rule
  (`ShipOverboardRule.DecideItem`, `OverboardAreas`): outside every area → drift, over a floor again after a moment →
  back to normal. `PirateDrift` syncs the flag and runs `CharacterDrift` with the player's drift numbers
  (`ShipOverboardConfiguration.Drift`). The rule's "too far, remove" answer is ignored until the fall-off step.

## Brain (`Scripts/Brain`, server only)
- `PirateTreeRunner` (`NetworkBtTreeRunner<PirateTree>` on the prefab): the spawn service gives it the island
  (`ServerSetIsland`) before `NetworkServer.Spawn`, and it passes a `PirateBrainBody` (driver, drift, walk points,
  current point) to the tree through `TreeArguments()`.
- `PirateTree`, by priority:
  0. `Guard("Dead")` → nothing; `Guard("Knocked down")` → lie still until the ragdoll gets up (`RagdollKnockdown` decides when).
  1. `Guard("Blown off the island", drifting)` → `PirateReturnNode`: goes back around the island's rocks
     (`PirateIsland.RockBounds`, `PirateReturnRule`): from under the island out past its edge, up beside it above its
     top, then to a spot `ReturnHeight` above the nearest walk point; the drift ends over the floor and it lands.
  2. `Guard("Player close", ...)` → `PirateWatchNode`: a living player within `WatchDistance` (3D) → stop and turn to
     the nearest one (`PirateSenses` reads `IPlayerBodyRegistry.ServerBodies`; `PirateSightRule`).
  3. `Sequence("Wander")`: `PirateWalkNode` (another random point, `PirateWalkRule`; Failure after `WalkGiveUpSeconds`)
     → `PirateRestNode` (random 2–5 s).
- Window > GiveMeTheMoon > BT Inspector shows a pirate's tree live (select it in the host's Play mode).

## Known limits
- The way back goes around the island's bounding box, not its real shape: other rocks in the way (another island)
  can still stop it. The fall-off death (a later step) will cover a pirate that never makes it back.
- With a 50 m watch distance a pirate mostly stands and watches while players are near the island.
- A walk goes straight to its point (no path finding); a blocked walk gives up after `WalkGiveUpSeconds`.
- Checked by hand as host only; the two-player pass is the last step.
