# PirateModule

Lobby pirates: server-owned bodies that look and move like players and live on their own rock island in the lobby.
Built step by step from the spec "Lobby pirates" (2026-11-27). **Step 1 is done:** the island, the prefab, the server
spawn, the drift off the island and the explosion reaction. The pirates only stand for now; walking (behaviour tree),
looking at players, HP and damage, death and respawn, and the fall-off death are the next steps.

## Key places
- Assembly `Features.PirateModule` (`Scripts/`, layer 6): Mirror, Zenject, CharacterMovable, Connection, ShipModule
  (the overboard areas and rule for the drift). Tests: `Features.PirateModule.Editor.Tests` (EditMode).
- `PirateConfiguration` (`GameResources/Configurations/PirateConfiguration_Default.asset`, Addressables group
  `Configurations`, bound in `ConfigurationInstaller`): the prefab, how many pirates (3), the body colour.
- `PirateModuleInstaller` (installed in `GlobalSceneInstaller`): the spawn service and rule, the prefab registration and
  the drift system.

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
- `PirateBodyDriver` hands the movement `PirateMovementControls` on the server (`CharacterMovableBase.SetServerInput`).
  They press nothing yet, so the pirate stands.
- `PirateBodyColor` paints the body in the configured colour through a property block, on every peer.
- `PlayerExplosionReaction` (PlayerBodyModule) is on the prefab: an explosion throws the ragdoll and knocks it limp
  like a player.
- **Drift:** `PirateDriftSystem` (server, every 0.2 s) checks every spawned `PirateDrift` with the loose items' rule
  (`ShipOverboardRule.DecideItem`, `OverboardAreas`): outside every area → drift, over a floor again after a moment →
  back to normal. `PirateDrift` syncs the flag and runs `CharacterDrift` with the player's drift numbers
  (`ShipOverboardConfiguration.Drift`). The rule's "too far, remove" answer is ignored until the fall-off step.

## Known limits
- No reaction to punches (`AttackModule`) or weapon hits yet: `PlayerHitPush` / `PlayerWeaponImpactReaction` and
  damage come with the HP step.
- A pirate that drifts away stays in the void forever (the fall-off death is a later step).
- Checked by hand as host only; the two-player pass is the last step.
