# WatcherModule — the parcel thieves

The director's card `ship_watcher_thieves`: a swarm of watchers (the `Monster Watcher` pack's floating eye with a tail)
flies at the cruising ship, hangs at the rim of its hull and gnaws it, and one of them at a time steals the contract's
parcel from the deck and flies off with it. Guns and slaps fight them. Replaces the old "hull bugs" prototype (never
merged). Read the [root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

**Status (2026-12-06):** compiled, EditMode tests green, checked in Play mode as host (one player): spawn, flight
around the hull, gnawing the rim, theft and escape (the parcel then `Lost`), gun hits, a real slap from the deck's
edge, stun and return, death and removal, the cleanup at landing. Not checked with two players; the numbers are tuned
only roughly.

## Assembly
`Features.WatcherModule` (layer 8: it needs ContractModule (7) for the parcel; references: Ship, ShipDamage, Grab,
ContractModule, ContractModule.Data, BehaviourTreeModule (+ `.Network`), TargetModule, WeaponModule.Contracts,
DirectorModule.Contracts, GameCoreModule.Contracts, Connection, NetworkModel, Mirror, Zenject). Installed by
`WatcherModuleInstaller` in `GlobalSceneInstaller`; `WatcherSwarmModel` and `WatcherClaimsModel` in `DataInstaller`;
`WatcherConfiguration_Default` in `ConfigurationInstaller` (Addressables `Configurations`). Editor:
`Features.WatcherModule.Editor` (Tools -> Watcher -> Build Watcher Assets). Tests: `Features.WatcherModule.Editor.Tests`.

## Assets (`GameResources`, built by `WatcherAssetsBuilder`; the pack's own files are not touched)
- `Prefabs/Watcher.prefab`: root on layer `FieldRock` with `NetworkIdentity`, `NetworkTransformUnreliable` (local
  space = ship space, position and rotation, no scale), `ZenAutoInjecter`, a kinematic `Rigidbody` + trigger sphere
  (radius 0.72 m; weapons strike it through `WatcherHitbox`, the slap through the `Target`), `Target` (Hittable,
  `Only While Simulated` off, its part the root body, aim point `AimPoint` 0.64 m above the middle, toward a player on
  the deck), `WatcherShipMount`, `WatcherMotor`,
  `WatcherHealth`, `WatcherStateSync`, `WatcherParcelCarrier` (`CarryPoint` 0.9 m below the middle),
  `WatcherSlapReaction`, `WatcherTreeRunner`. Under it `Model`: the pack's `Watcher_skin` with `Materials/Watcher.mat` (URP Lit with the
  pack's albedo, normal and metallic maps: the pack's own material is the built-in Standard shader and draws magenta
  under URP), scaled to a 1.6 m longest side (x1.77) with its middle on the root, both measured in the idle clip's
  pose (bind-pose bounds left the body floating 1.9 m above its root), its `Animator` (our controller, no root motion),
  `RigBuilder` + `TailRig` (`Rig` with `TailIK`: a `ChainIKConstraint` from `BN_Tail_01` to `BN_Tail_03` reaching for
  the root's `TailTarget`), `WatcherTailLag` (moves `TailTarget` on a damped spring toward `TailRest`, the tip's idle
  place on the pelvis; the spring runs in the watcher's parent's space, i.e. the ship's: `TailStiffness` 60,
  `TailDamping` 7, at most `TailMaxLag` 0.45 m behind, `WatcherTailSpringRule`) and `WatcherAnimator`. **Not a
  `DampedTransform` chain:** that constraint keeps each bone's last pose in world space and chases it at a finite rate
  even at damp position 0, so on a ship flying 32 m/s the tail bones fell behind the body and the skin stretched into a
  long spike (measured: tail segments 0.03-0.07 instead of 0.198); the IK only turns the bones, so they keep their
  lengths (measured in flight: 0.200 / 0.198 / 0.188, the pack's own).
- `Animations/Watcher.controller`: one state per `WatcherClip` (Idle, BattleIdle, Walk, Run, Attack1, Attack2, Hit,
  Stun, Die), no transitions, no parameters. The pack's clips do not loop, so idle, battle idle, walk, run and the stun
  (`sturn`) are looping copies `Watcher_<clip>.anim`; the others are the pack's clips.
- `Configurations/WatcherConfiguration_Default.asset` (all tuning numbers, see below).

## The card (server)
`WatcherThreatHandler` registers `ship_watcher_thieves`. `CanStart`: server, cruise, the prefab set, no swarm out.
`Start` spawns `SwarmSizeMin..Max` (3-5) watchers (`WatcherSpawnService`) on an arc of 200 degrees around the bow, 45 m
from the hull's middle and 6 m above the deck, each **a child of the ship** facing it. The run (`WatcherThreatRun`) is
over when the last watcher is gone; cancelling it (a relief hold) calls the swarm off: they fly away.
`WatcherCleanupSystem` removes every watcher once the ship leaves the cruise (landing, wreck, end of the run).
Director data (`DirectorConfiguration_Default`): tension 0.45, weight 0.6, cooldown 90 s, and a weight modifier on
`parcel_on_board` (0 -> x1, 1 -> x4): while the crew flies a parcel to the station the card weighs 2.4 instead of 0.6
(the signal comes from ContractModule's `ContractParcelDirectorSensor`; weight modifiers are DirectorModule's
`ThreatWeightModifier`). Debug window -> Director -> "Start: Watcher thieves" starts it (host, in cruise).

## Ship space
Everything a watcher does is in the ship's local space: it is the ship's child on every peer (the server spawns it
under the ship; a remote client's copy is put under its own ship in `WatcherShipMount.OnStartClient`), its motor moves
`localPosition` / `localRotation`, and the `NetworkTransformUnreliable` syncs those local values. So a watcher keeps up
with a ship flying 60 m/s with no lag or jitter of its own on clients, and its path planning is plain box geometry.
The hull for the brain (`WatcherShipSenses.TryGetObstacle`) is the box around `ShipHullVolume.Boxes` with its top cut
at the deck's surface (`ShipDeckGeometry.TryGetDeckSurfaceY` at the box's middle): `WatcherHullObstacle`.

## Flight
- `WatcherPathRule` (pure): the next waypoint so a flight **never goes through the hull**: a clear straight line (the
  hull's box grown by 0.15 m) goes to the goal; from under the hull out to its nearest side; from over the deck out
  toward the goal (at least the margin above the deck); to a goal over the deck (the parcel) up beside the hull to
  `OverTopClearance` (4 m) above the deck, across, and down onto it; between two places beside the hull the shortest way
  round the hull's box grown by `HullMargin` (1.2 m), through one corner or two neighbouring ones. Watchers never land
  on the deck; only a thief comes down over it, to the parcel.
- `WatcherMotor` (server, every frame) flies to the waypoint with `WatcherFlightRule` (pure): the velocity turns at most
  `TurnRateDegrees` (200 deg/s) and changes speed at most `Acceleration` (14 m/s²), so new waypoints bend the course
  instead of snapping it; it slows down onto a goal (linear over `SlowDownDistance` 4 m and never faster than it can
  brake at half its acceleration: no overshoot into the hull) but not onto a point on the way; slower than 1.5 m/s it
  turns freely (a hover's corrections); far from the target the course weaves (a sine, `WeaveShare` 0.35 of the way
  ahead sideways and a third of that up and down, `WeaveFrequency` 0.45 Hz, faded out over the last
  `WeaveFadeDistance` 8 m before a stop). The body turns to its course (or to the hull while gnawing) exponentially
  (`FaceSharpness` 5), pitched at most 30 degrees, banked 0.4 degree per degree it still has to turn (at most 35).
  Top speed `FlySpeed` 12 m/s, with the parcel `CarrySpeed` 6 m/s (ship space, on top of the ship's own speed).

## Brain (`WatcherTree`, server, `NetworkBtTreeRunner`, 10 thinks a second)
By priority:
1. `Dead` -> `WatcherDeathNode`: drops the parcel there, activity Dead (die clip on every peer), sinks at 1.5 m/s,
   removed after `DeathSeconds` (2.5).
2. `Stunned` (a slap, `WatcherSlapReaction`) -> tumble (activity Stunned: the `sturn` clip) while the throw slows down.
3. `Carrying the parcel` -> `WatcherFlyOffNode`: out from the hull's middle on its side and up `EscapeClimb` (10 m)
   above the deck, at the carry speed (6 m/s); at `EscapeDistance` (120 m) from the middle it **lets the parcel go there** and is
   removed.
4. `Leaving` (called off, older than `GiveUpSeconds` 100, or no cruising ship) -> `WatcherFlyOffNode` without a parcel.
5. `Parcel free on the deck` (`WatcherTargetRule.CanSteal`: the active contract's parcel exists and is `OnBoard`,
   nobody holds it, it lies on the deck (over the hull's footprint, at most `ParcelMaxHeightAboveDeck` 2.5 m above the
   deck), no other watcher has claimed it, the watcher is at least `StealDelaySeconds` (20) old: first the swarm gnaws) -> `WatcherStealNode`:
   claims it, flies (over the side and the clearance) to `ParcelHover` (0.9 m) above it and takes it within
   `GrabDistance` (0.6 m) after gnawing at it for `GrabHoldSeconds` (1.5: the crew's moment to slap it off).
6. Else `WatcherGnawNode`: the nearest free rim spot (`WatcherHullRule.FillGnawSpots`: the four corners and the middle
   of every side, `GnawStandOff` 0.45 m out of the box, its middle `GnawHeightAboveDeck` 1.1 m above the deck's
   surface: beside the rim at a standing player's chest, where the ordinary slap reaches it (measured in play: 0.96 m
   from the slap's aim origin of a player at the bow's edge, the slap reaches 1.3 m; 0.4 m below the deck it was
   2.9 m, out of reach); all taken: the
   nearest, shared; claims in `WatcherClaimsModel`), flies there, hangs there facing the hull (activity Gnaw:
   battle idle) and bites every `BiteSeconds` (2.5): `WatcherBiteService` takes `BiteHullDamage` (0.15 HP,
   `ShipDamageCause.Gnaw`, the watcher's net id as the source) through `IShipHull` and gives ShipDamageModule's
   `IShipImpactDamageService` an impact of `BiteImpactStrength` (0.01) at the rim (the deck's surface) (a small chance of a
   breakdown or a breach); every bite counts up the synced bite count (attack1 / attack2 in turn on every peer).
   Pushed more than 2.4 m off its spot it flies back first.
The runner keeps the watcher in `WatcherSwarmModel` while it is spawned and removes it (`NetworkServer.Destroy`) in
`LateUpdate` when the tree asks (never inside the tick). Window > GiveMeTheMoon > BT Inspector shows a watcher's tree.

## The parcel
`WatcherParcelCarrier`: a synced net id of the carried item; every peer pins it to `CarryPoint` with `Grabbable`'s
public hold (no player can take it meanwhile; the deck lets go of a held item, `ShipDeckCargo.ServerReleaseGrabbed`)
and lets it go loose when the id is cleared or the watcher is removed. **The rule (the old bugs' rule):** a carrier
that is killed or slapped drops the parcel right where it is, and it stays recoverable (over the deck the deck catches
it again; off the ship it drifts weightless like every loose item, `ShipOverboardItemSystem`, and a player can fetch
it); a thief that gets away lets it go `EscapeDistance` out, far behind the flying ship, where the overboard rule
removes it and ContractModule marks the parcel `Lost`. The parcel crate comes from ContractModule's
`IContractParcelSource` (`ContractParcelService`); its state from `IReadOnlyActiveContractModel`.

## Health, guns and the slap
- `WatcherHealth` (server value, `SyncVar`, shown in the inspector): `Health` 48, a weapon target under its own id
  range (`0xA7C0...` + net id, registered in `IWeaponTargetRegistry`); `WatcherHitbox` on the trigger sphere (layer
  `FieldRock`, which every weapon's hit layers include) reports it. A pistol shot (12) leaves it alive: four shots, six
  of the heavy turret gun (8), 48 minigun hits. Every damaging hit counts up the synced hit count: the `hit` clip on
  every peer. At 0 it dies (`die`).
- The slap: the ordinary player slap (AttackModule) lands on the `Target` on the peer that simulates the slapping body;
  the server's copy (`WatcherSlapReaction`) hurts it by `SlapDamage` (15: four slaps kill), drops the parcel, throws it
  away from the hull (`WatcherHullRule.ThrowVelocity`: away from the middle, 0.6 of the hand's swing direction and a
  little up, `KnockbackSpeed` 14 m/s, slowing by `StunDrag` 2/s) and stuns it for `StunSeconds` (2.2); then the brain
  flies it back to a rim spot.
- No explosion damage yet.

## Look (every peer, local)
`WatcherAnimator`: the loop by the synced activity (`WatcherStateSync`) and the speed this peer sees the body move at
in ship space (`WatcherClipRule`: below `WalkClipSpeed` 1 m/s idle, from `RunClipSpeed` 7 m/s run, walk between, each
kept down to 0.8 of its threshold; gnawing the battle idle; stunned `Stun`; dead `Die`); a new hit plays `Hit`, a new
bite `Attack1` / `Attack2`, over the loop until 0.85 of the clip; all by `CrossFadeInFixedTime` (0.2 s) on the
controller's states. The tail (Animation Rigging ChainIK on a ship-space spring) swings with the watcher's own turns and dashes on each peer; nothing of the
look is synced. No sounds, no labels.

## Known limits
- **Not checked with two players** (no remote client: the client parenting and the ship-space sync on a client are
  untested).
- Balance is rough. In play an unattended swarm of 4-5 with the first numbers (1 HP every 1.6 s each, impact 0.04)
  took the hull to 0 in about three minutes and the run was lost; now 0.15 HP every 2.5 s each (impact 0.01) and they
  give up after 100 s (at most about 30 HP from five), not re-measured.
- In play a thief had the parcel 6 s after the swarm came and was 70 m out before anyone could react; now the steal
  waits 20 s, the thief gnaws 1.5 s over it and carries it at 6 m/s to 120 m; not re-measured.
- The director cancels the card when the cruising ship passes a point of interest (the `players_at_poi` relief hold):
  the swarm flies off at once; in play this cut two of three swarms short.
- The hull is one box (the hull volume's bounding box cut at the deck): a watcher keeps off its sides; modules and the
  helm on the deck are flown over at the 4 m clearance, a taller module would be flown through.
- A gnawing watcher hangs beside the rim at chest height, not under it, so that the slap reaches it.
- Each peer's tail and clips are local: two peers may show a bite a frame apart.
- The parcel let go far out is lost through the overboard removal; if the crew turns the ship back in time they can
  still catch it.
- A remote client that has no ship bound when a watcher appears logs an error and shows it at the ship-space point in
  the world (cannot happen in cruise).
- The pack's model is not in `Assets/Global/Packages/` (the task said not to move it).

## Tests
`Features.WatcherModule.Editor.Tests`: `WatcherPathRuleTests` (clear line to the goal, round a corner to the far
side, out sideways from under the hull, a climb before going over the deck, and five flights of straight steps that
never cross the hull's box and reach the goal: side to side, from under the hull onto the deck, from the deck down to
the rim, from below and behind onto the deck, from high ahead to the stern's rim), `WatcherHullRuleTests` (eight rim
spots out of the hull at their height over the deck, facing it; on-deck checks; the escape point; a slap toward the hull still
throws away from it; the spawn arc), `WatcherTargetRuleTests` (nearest free spot, a taken one skipped, all taken ->
the nearest, none; stealing only a free parcel on board and on the deck, not claimed, after the delay),
`WatcherFlightRuleTests` (turn rate and acceleration limits, settles on a goal, weaves to both sides, turns gradually,
banks into a turn), `WatcherClipRuleTests` (by speed, kept just below the run speed, by activity),
`WatcherDamageRuleTests` (one pistol shot does not kill, four do, never below 0, negative damage does nothing),
`WatcherTailSpringRuleTests` (a fast-moving rest never leaves the tip farther than the max lag, it settles on a still
rest, it swings past the rest after a dash).
The card's weight boost: DirectorModule's `ThreatWeightRuleTests`.
