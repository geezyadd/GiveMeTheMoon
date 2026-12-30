# PirateModule

Lobby pirates: server-owned bodies that look and move like players and live on their own rock island in the lobby.
**Since 2026-12-13 the lobby has no pirates:** `PirateIsland` and its six walk points were taken off `RockIslands/Island_Pirates`
in `LobbyScene` (the rock island stays); the module and the `PoiPlatform_Islands` pirates are unchanged.
Built step by step from the spec "Lobby pirates" (2026-11-27). **Done:** step 1 (the island, the prefab, the server
spawn, the drift off the island, the explosion reaction) and step 2 (the brain: walk between the walk points, rest,
and drift back to the island after being blown off — the last one asked by the user instead of the spec's "does not
come back"), step 3 (stop and look at the nearest living player within 50 m — the user's number instead of the
spec's 6 m), step 4 (health 100, damage from players' weapons and explosions, punch and shot reactions like a
player's, lying while knocked down, a health bar over the head — the bar asked by the user), step 5 (death: a limp
corpse for 10 s, then removed; a new pirate 30 s later at a free walk point no player sees). Step 6 (the fall-off
death) was dropped by the user: pirates travel between islands. Stage 2 was redone by the user as an island patrol
(see Brain). Stage 3 (weapons, see "The weapon") written 2026-11-28. Next: stage 4 (kidnapping), then the late-join
and two-player pass.

## Key places
- Assembly `Features.PirateModule` (`Scripts/`, layer 6): Mirror, Zenject, CharacterMovable, Connection, ShipModule
  (the overboard areas and rule for the drift), BehaviourTreeModule (+ `.Network`). Tests:
  `Features.PirateModule.Editor.Tests` (EditMode: the spawn point, walk, sight, return, damage, patrol, shoot and wake rules). Also references
  PlayerLifeModule (the server list of player bodies the pirates see), GameCoreModule.Contracts (the ship's place,
  for waking an island), WeaponModule.Contracts and
  ExplosionModule.Contracts (health as a weapon target and an explosion receiver).
- `PirateConfiguration` (`GameResources/Configurations/PirateConfiguration_Default.asset`, Addressables group
  `Configurations`, bound in `ConfigurationInstaller`): the prefab, how many pirates (3), the body colour, and the
  brain's numbers (thinks 10 times a second, walk pace, arrive distance, give-up time, rest 2–5 s, watch distance 50 m, the patrol's stay 10–20 s, flight speed x2, the landing height and clearance).
- `PirateModuleInstaller` (installed in `GlobalSceneInstaller`): the spawn service, the spawn point, walk, sight and
  return, damage, patrol and shoot rules, `PirateSenses`, `PirateIslandClaims`, the prefab registration, the drift,
  respawn, island wake and cleanup systems.

## On the points of interest (2026-11-30)
`PirateIsland` also stands on ContractModule's `PoiPlatform_Islands` (on its middle island, which it must be on: the home
island is found among the patrol's by its transform), with six walk points around `CardCube` and the six islands as
the patrol. They are armed and **attack** (`_attackDistance` 100 m; 0 in the lobby, where they only patrol and shoot at a
player near them): `PirateHunt`, shared by the tree's nodes, picks the nearest living player within that distance. A
pirate stands and shoots while it has them in range and in sight (30 m, as in the lobby), else closes in on its island
up to the edge, or flies to the island nearest to them, taken by others or not (2 s after a landing at the earliest);
it also shoots while it drifts over and breaks off leaving an island when it gets a shot. `_wakeDistance` is 250 / `_sleepDistance`
350 m: every pirate is a ragdoll the server simulates, and 9 of them from the launch on halved the frame rate in the
editor, so they are there only while the ship or a player is near (`PirateIslandWakeSystem`, `PirateWakeRule`, over
`PirateIslandRegistry`). A sleeping island drops its waiting respawns and wakes with all its pirates; the weapon in a hand goes with its
pirate, one a dead pirate dropped stays. A world shift moves a point but not its pirates, so it puts every such island
to sleep, and it wakes with new pirates and newly measured patrol bounds. The lobby's island
has no wake distance: always awake, armed. `PirateCleanupSystem` removes the pirates of an island that sleeps or is gone
(a platform is destroyed alone, not with a scene). `PirateIslandClaims` compares only pirates of the same patrol: the
claims are indices in that patrol's list.

## Island and spawn
- `LobbyScene` → `RockIslands/Island_Pirates`: a rock island further from the spawn than the others, built like them.
  Its floors are in the lobby's `OverboardArea`, so standing on it is "inside" for the drift rules.
- `PirateIsland` also lists the patrol islands (`_patrolIslands`: every lobby rock island except `Island_Main`,
  its own included). `PiratePatrolIsland` reads an island's rock bounds, picks a random spot on its top, and casts
  rays up and down for rock over or under a point.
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
- **Drift:** `PirateDriftSystem` (server, every 0.2 s) checks every pirate (`PirateDriftRegistry`, not every spawned object since 2026-12-22) with the loose items' rule
  (`ShipOverboardRule.DecideItem`, `OverboardAreas`): outside every area → drift, over a floor again after a moment →
  back to normal, but only over the island the pirate flies to (`ServerSetLanding`). `PirateDrift` syncs the flag
  and runs `CharacterDrift` with the player's drift numbers (`ShipOverboardConfiguration.Drift`), its push scaled by
  `FlightSpeedScale`. The rule's "too far, remove" answer is ignored (no fall-off death).

## The weapon
- **Sight:** rays ignore bodies and items. An awake ragdoll stands outside its character's object, so
  `PirateSenses` knows it by `RagdollBody`; until 2026-11-30 it took every ragdoll, its own too, for rock, and no
  pirate ever fired.
- `PirateConfiguration.Weapons`: the hand weapons a pirate may get, one at random per new pirate — only the knockdown
  gun and the rocket launcher (the user's choice: the pistol does nothing to players, no grenade launcher). The spawn
  service spawns the weapon's own item (`HandWeaponDefinition.ItemPrefab`) in the island's scene and gives it to
  `PirateWeaponHand`.
- `PirateWeaponHand` (prefab, every peer): a synced item id; each peer pins the item to `ArmPoint` with Grabbable's
  public hold (`ApplyHold` / `FollowHolder` / `ApplyRelease`, so no player can grab it), equips it on the pirate's
  `WeaponHolderSync` and places the model in the real right hand (`HandWeaponGrip` with the player's bones and numbers,
  `HandWeaponPoseDriver`). Clients turn it along the synced aim (`HandWeaponAimSync`).
- `WeaponHolderSync` treats a body nobody owns as held by the server: the server pulls the trigger
  (`OwnerAdvance`), takes the shot without a command and tells every client; the host's client skips the RPC (it
  already showed the shot). A server holding has no player key.
- Shooting (`PirateGunner`, `PirateShootRule`, tested): only while resting and watching a player — in `ShootRange`
  (30 m), a clear line from the pirate's chest to the player's (`PirateSenses.CanSee`, bodies and items do not block),
  when the weapon's cooldown is over (`PirateWeaponHand.IsWeaponReady`) and after a pause of
  `ShotPauseMin/MaxSeconds` (0 since 2026-11-28 for tests, so it fires on the cooldown; was 1.5–3; a newly watched
  player gets the shortest one first); the shot goes off the line by up to `AimSpreadDegrees` (4°). One press per shot
  (single-shot weapons). While a player is in range and in sight the pirate keeps resting (no walk). A living player
  on its island (over it, rock below, at most 5 m above the top: `PirateSenses.IsAnyPlayerOn`) keeps it there past the
  stay; it flies on to patrol only once the player has left the island. The aim comes from the pirate's chest, not the muzzle: from the muzzle it fed back through the reaching arm
  and swung the weapon side to side up close.
- Death: `PirateDeath` drops the item loose on the server (`ServerDrop`); a player can pick it up.

## Brain (`Scripts/Brain`, server only)
- `PirateTreeRunner` (`NetworkBtTreeRunner<PirateTree>` on the prefab): the spawn service gives it the island
  (`ServerSetIsland`) before `NetworkServer.Spawn`, and it passes a `PirateBrainBody` (driver, drift, health, the
  patrol islands, the home island, the current and target island) to the tree through `TreeArguments()`.
- `PirateTree`, by priority:
  0. `Guard("Dead")` / `Guard("Knocked down")` → lie still (`RagdollKnockdown` decides when it gets up).
  1. `Guard("In open space", drifting)` → `PirateFlyNode`: flies to its target island (else the one under it, else
     the nearest) with `PirateReturnRule`: rock above → out sideways, rock below → toward the spot, else up past the
     island's top plus `ReturnClearance` and level to a random spot `ReturnHeight` over it; lands only there.
  2. `Sequence("Patrol")`: `PirateStayNode` (10–20 s: walk to random spots of the island, rest at each, look at the
     nearest player within `WatchDistance` and shoot at them only while resting) → pick the next island (`PiratePatrolRule` over
     `PirateIslandClaims`: islands no other pirate stands on or flies to first) → `PirateLeaveNode` (walk off the
     edge toward it; the drift starts and branch 1 takes over).
- Window > GiveMeTheMoon > BT Inspector shows a pirate's tree live (select it in the host's Play mode).

## Known limits
- Dropped pirate weapons are never cleaned up: many deaths pile weapons up in the lobby.
- Landing sometimes fails: a pirate coming from below goes up past the island, falls back beside it and loops.
  The user accepted it for now ("looks funny"); fix later.
- The flight steers around one island's bounding box plus rays; other islands in the way can still stop it.
- A walk goes straight to its spot (no path finding); a blocked walk or leave gives up after a while.
- Checked by hand as host only; the two-player pass is the last step.
