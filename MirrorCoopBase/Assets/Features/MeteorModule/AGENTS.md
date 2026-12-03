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
  `MeteorShowerPlanner` plans it from the ship's pose and its velocity over the last physics step (`MeteorShipVelocity`):
  - one **direction** within `MaxYawDegrees` (70) of the heading and `PitchDegrees` (5-25) above the horizon, never
    from behind;
  - a **warning** of 3-5 s, then the meteors spread over `ShowerSeconds` (12) with some jitter;
  - each meteor flies **straight** at `Speed` (110 m/s) and reaches its aim point `FlightSeconds` (2.5) after its
    launch, so it appears about 275 m away. The aim point is where the ship will be then, if it keeps the velocity it
    had when the shower started, plus up to `AimSpreadMeters` (4). `MissChance` (0.3) of them pass 18-35 m away on
    purpose. Each course turns up to `MeteorJitterDegrees` (6) from the shower's direction;
  - with `LargeChance` (0.5) one meteor of the shower is large (never more than one).
- **Network** (`MeteorShowerServer`): the whole shower goes to every peer once (`MeteorShowerMessage`: direction, warning
  time, start point, velocity, launch time and size per meteor, times on the network clock). Every peer flies the same
  lines itself (`MeteorShowerView`). Only the server decides hits and kills and sends them (`MeteorEndMessage`). A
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
- **Look** (every peer, `MeteorShowerView`): the warning prefab (`MeteorWarningView`, glow and streaks, no sound) hangs
  `WarningDistanceMeters` (260) from the ship on the shower's side, from the shower's start until its last meteor is
  launched. Meteors are pooled `MeteorView` prefabs (a field rock mesh with an emissive material, a trail, the trigger)
  under a `MeteorShowers` root that a scene change destroys and rebuilds. No sounds (the FMOD sound step comes later).
- World shifts (none in flight now) move the lines on the server and every peer (`IWorldShiftFollower`).

## Debug
Debug window -> Director -> "Start: Meteor shower" (host, while the ship flies) starts a shower now.

## Known limits
- The aim uses the ship's velocity when the shower starts, for every meteor. A ship that turns or changes speed during
  the shower is missed by the later meteors; that is how the crew dodges.
- Meteors pass through field rocks and through other meteors.
- The numbers are first guesses, not tuned in play.

## Tests
`Features.MeteorModule.Editor.Tests`:
- `MeteorShowerPlannerTests`: the direction is in front and above, the warning comes before the first meteor, the
  stream fits the shower's seconds, an aimed meteor reaches the predicted ship position, a missing one passes away, at
  most one large meteor;
- `MeteorHullHitRuleTests`: through, beside, the radius, stopping short, the ship flying into a meteor, the ship's turn;
- `MeteorTargetIdsTests`: the round trip and other targets' ids;
- `MeteorShowerTests`: health, the flight window, done, a world shift.
