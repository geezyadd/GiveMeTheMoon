# MeteorModule — meteor shower

The director's card `ship_meteor_shower`: a stream of meteors from one side in front of the flying ship. The crew dodges
them by turning or changing speed, or shoots them down. Read the [root AGENTS.md](../../../../AGENTS.md) first. Change
this module's description here.

## Assembly
`Features.MeteorModule` (layer 6; references: Ship, ShipImpactModule, ShipDamageModule, FlightFieldModule,
WeaponModule.Contracts, DirectorModule.Contracts, GameCoreModule.Contracts, NetworkModel, Mirror, Zenject). Installed by
`MeteorModuleInstaller` in `GlobalSceneInstaller`; `MeteorShowerConfiguration_Default` in `ConfigurationInstaller`
(Addressables `Configurations`); GameCore's `MeteorNetworkChannelSystem` registers the client handlers on every client
start. Tests: `Features.MeteorModule.Editor.Tests`.

## How a shower goes
- **Start** (server, `MeteorShowerThreatHandler`, card `ship_meteor_shower` in the director's configuration, `Amount` =
  meteors): only while the ship flies (takeoff, cruise, landing: `IShipHullStepSource` has a step).
  `MeteorShowerPlanner.Plan` plans a schedule of shots (`MeteorShot`) from the ship's heading:
  - one **direction** within `MaxYawDegrees` (70) of the heading and `PitchDegrees` (5-25) above the horizon, never
    from behind;
  - **no warning**: the first meteor launches at once, the rest spread over `ShowerSeconds` (12) with some jitter;
  - per shot: its launch time, size, course (up to `MeteorJitterDegrees` (6) from the shower's direction) and aim
    offset (up to `AimSpreadMeters` (4), or 18-35 m for the `MissChance` (0.3) that miss on purpose).
- **Launch and aim** (server, `MeteorShowerSystem` -> `MeteorShowerServer.LaunchDue`, every physics step): a shot whose
  time came is aimed by `MeteorShowerPlanner.Aim` from the ship's position and its velocity over the last physics step
  (`MeteorShipVelocity`) at that moment (intercept): it flies **straight** at `Speed` (110 m/s) and reaches where the
  ship will be `FlightSeconds` (2.5) later if it keeps that velocity, plus the offset, so it appears about 275 m away.
  A crew that sees it and turns or changes speed makes it miss. Shots still to launch are dropped while the ship does
  not fly;
  - with `LargeChance` (0.5) one meteor of the shower is large (never more than one).
- **Network** (`MeteorShowerServer`): the shower's start goes to every peer (`MeteorShowerMessage`: id, meteor count),
  then each meteor at its launch (`MeteorLaunchMessage`: index, start point, velocity, launch time, size; times on the
  network clock). Every peer flies the same lines itself (`MeteorShowerView`); a meteor never launched is dropped
  `PendingSeconds` (shower seconds + 1) after the start. Only the server decides hits and kills and sends them (`MeteorEndMessage`). A
  meteor nobody stopped ends on every peer at the same time, `FlightAfterAimSeconds` (1.5) after its aim point, with no
  message. Joining is closed in flight, so no late joiner needs a shower.
- **Hit** (server, `MeteorShowerSystem`, every physics step): the meteor's path over the step, taken into the ship's
  space at its last and current pose, against every hull box grown by the meteor's radius (`MeteorHullHitRule`; the
  hull boxes are the ones rocks are tested against). `MeteorShipImpact` then:
  - applies hull damage through `IShipHull` (`ShipDamageCause.Meteor`; small 4, large 12, before armor);
  - may break a module or open a breach through `IShipImpactDamageService` (strength small 0.35, large 0.9);
  - pushes the ship with the rock knockback rule (a small push, or a large rock's knockback);
  - plays the impact's shake and dust on every peer through `ShipImpactSync`.

  Hull damage raises the director's tension as any hull hit does.
- **Shooting down:** each peer's meteor view carries a trigger on layer `FieldRock` with `IWeaponTargetCollider` (id
  `MeteorTargetIds`: tag 0x3E, shower id, index), so every weapon that hits field rocks hits meteors.
  `MeteorWeaponTargetSystem` answers those ids on the server as one `IWeaponTargetSource`. A small meteor has 1 health
  (any hit breaks it), a large one 60 (a few pistol hits). A meteor shot down or a hit breaks on every peer with the
  field rocks' break effect.
- **Look** (every peer, `MeteorShowerView`): no warning of any kind (the user's call). Meteors are pooled `MeteorView` prefabs (a field rock mesh with an emissive material, the trigger)
  under a `MeteorShowers` root that a scene change destroys and rebuilds. Trails: the server picks one of the
  configuration's `Trails` at random per shower (`MeteorShowerMessage.TrailIndex`), every meteor of that shower flies
  with it (`MeteorView.SetTrail`: each look a pooled meteor got is kept as a child, only the shower's one is on), its
  widths times the size's `TrailWidthScale` (small 4, large 10), its lengths times `TrailTimeScale` (0.15: the pack's trails are made
  for a slow swing, at 110 m/s their full length would streak tens of metres as a thin line). The looks
  are `GameResources/Prefabs/Trails/MeteorTrail_Void|Fire|Electric`: variants of Vefects' trails
  (`Assets/Global/Packages/Vefects/Trails VFX URP`, only the VFX they use is in the repo) with their AudioSource removed. No sounds (the FMOD sound step comes later).
- World shifts (none in flight now) move the lines on the server and every peer (`IWorldShiftFollower`).

## Debug
Debug window -> Director -> "Start: Meteor shower" (host, while the ship flies) starts a shower now.

## Known limits
- The aim assumes the ship keeps its velocity at the meteor's launch (no turn rate, no acceleration). A ship that turns
  or changes speed after a launch is missed by that meteor; that is how the crew dodges.
- Meteors pass through field rocks and through other meteors.
- The numbers are first guesses, not tuned in play.

## Tests
`Features.MeteorModule.Editor.Tests`:
- `MeteorShowerPlannerTests`: the direction is in front and above, the first meteor comes at once and the stream fits
  the shower's seconds, an aimed meteor reaches where the ship will be by its velocity at launch, a ship that turns
  after the launch is missed, a missing one passes away, at most one large meteor;
- `MeteorHullHitRuleTests`: through, beside, the radius, stopping short, the ship flying into a meteor, the ship's turn;
- `MeteorTargetIdsTests`: the round trip and other targets' ids;
- `MeteorShowerTests`: health, the flight window, done, a meteor not launched yet, a world shift.
