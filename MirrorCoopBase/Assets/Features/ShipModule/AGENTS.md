# ShipModule — the ship core

Hull, flight, slots, seats, riders, stats and the run. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file.

## Assembly
`Features.ShipModule` (layer 4; references: Camera, CameraModule.Contracts (the throttle's detent shake), Grab, CharacterMovable, FloatingController, GameFlow, Stats, Connection, NetworkModel, WeaponModule.Contracts, DebugModule.Contracts, QuickOutline, TextMeshPro): the ship core: hull, flight, slots, seats, riders, stats, the run; what the feature modules of layer 5 and the ship core need from each other is in `ShipModule/Scripts/Contracts/`: `IShipModuleCondition`, `IShipBreachCondition`, `IShipLandingRepair`, `IShipRunStartListener`, `IShipServerImpactEvents` + `ShipRockImpact` / `ShipRockImpactKind`, the server writers `IShipConditionWriter` (the synced condition, core adapter `ShipConditionWriter` over the bridge) and `IShipModuleWorkingState` (suspend / resume a socket's modifiers, adapter `ShipModuleWorkingState`), and the registry of enabled components `IComponentRegistry<T>` / `IReadOnlyComponentRegistry<T>` (one generic `ComponentRegistry<T>`, bound once per type by the module that owns the component: deck spawn points, hull damage points, tool racks, impact syncs; a scene component adds itself in `OnEnable`); the hull volume (`ShipHullVolume`, `ShipHullBox`) is in `Hull/` and the knockback the flight owns (`ShipKnockback`, `IShipKnockback`) in the core; the core references none of the ship feature modules.

The ship's assemblies (an arrow = references; split on 2026-10-25 so features do not meet in one installer, asmdef and
folder):
```
ShipImpactModule ──┐
ShipDamageModule ──┼──> ShipModule (core + Contracts/) ──> Grab, Camera, CharacterMovable, ... (layers 1-3)
TurretModule ──────┘
ShipDamageModule <── ShopModule                      GameCoreModule ──> all of them
```
The three feature modules do not reference each other: the damage module hears the impacts through
`IShipServerImpactEvents`, the turret reads `IShipModuleCondition`, both from the core's `Contracts/`.

Module pages: [ShipImpactModule](../ShipImpactModule/AGENTS.md), [ShipDamageModule](../ShipDamageModule/AGENTS.md), [TurretModule](../TurretModule/AGENTS.md).

## Flight
**How the code works now** (`ShipFlightSettings`, `ShipFlight`, `ShipRoute`,
`ShipRunService`):
- there are two flight modes (`ShipFlightMode`). The default is `TravelInSpace` (`ShipFlightConfig_Default.asset`):
  the ship really flies to the next station;
- on launch the route is chosen and the next pad spawns right away at the destination: a random direction inside a
  170° cone ahead (`ShipRoute.ChooseDestination`). The flight length is set in time in `ShipRunConfig`:
  seconds(loop) = `FirstFlightSeconds` (120) + loop × `PerLoopFlightSeconds` (15; was 120), capped by `MaxFlightSeconds`
  (180; was 0 = no cap; `ShipRunConfigValidator` checks the values at startup), and the destination lies seconds × `CruiseSpeed`
  from the hover point (960 m on loop 0, 1 440 m from loop 4 on at 8 m/s; was 1 680 m and 8 400 m at 14 m/s): 2 to 3
  minutes of straight cruise at flight speed 1, faster engines shorten it (`ShipFlightStatService.EvaluateRouteWork`). Tests shorten it with their own copy
  of the config (`LoopSmokeShipRunConfigOverride`) or, in editor / development builds, with
  `IShipFlightLengthDebug.DebugUseFlightSeconds` (`DeckFeelHarness`);
- on takeoff the ship moves over 11 s (was 9 s) to a hover point (+180 m forward, was +350 m; +100 m up) and **keeps the heading it had at
  the station**: the autopilot does not turn to the destination (`ShipFlight`);
- in cruise it flies along its heading at `CruiseSpeed` (8 m/s; was 14, slowed for the 2026-10-26 playtest so players
  can follow the flight) × the `FlightSpeed` stat × the **throttle** (0..1, see "Throttle lever" below), eased to that
  target with `ShipFlightSettings.CruiseAcceleration` (4.5 m/s², was 8; `ShipCruiseSpeed`; it also starts every cruise
  from 0, which replaced the old `TravelAccelSeconds` ramp: about 1.8 s to 8 m/s, 3.6 s to two propellers'
  16 m/s, about 14 s to two large engines' 64 m/s, and as long to stop again). The helm turns at `TurnRate` 55°/s (was 80) and sways with `SwayStiffness` 7 (was 10). Throttle 0 holds the
  ship still in the field; a knockback still moves it. The HUD's time estimate still assumes full throttle. The pilot in the helm
  seat turns the heading and sways the ship sideways. The destination lies up to 85° off the takeoff heading, so the
  crew finds it **by the navigator's sonar**: the station is a contact on the radar module's sonar console (see
  [SonarModule](../SonarModule/AGENTS.md)); without a navigator the crew finds it by eye (there is no minimap any more);
- **the base ship** (since 2026-12-07): `ShipPlatform.prefab` starts with one propeller (`engine-left`, the only
  engine socket since 2026-12-08; the propeller adds +100 % flight speed, as the two it replaced did) and the rusty
  helm (`control`) as `ShipSocket._startingModule`; the turret and the radar are bought. The starting modules are
  installed by `ShipSocket.ServerResetInstall` when the run binds at the director's server start; it checks
  `NetworkServer.active`, not `isServer`: in a build the director may start before the ship's sockets spawn.
  Modules are not installed or taken out by hand any more: buying one in the shop installs it at once (see "Buying a
  ship module" in [ShopModule](../ShopModule/AGENTS.md); `ShipSocket.ServerReplaceInstall`, `ShipSocketRule.CanReplace`,
  any phase). The engine sockets have `ShipSocket._hideModuleRenderers` on: the ship model draws its engines itself, the
  engine slot view still spawns (its logic works) with its renderers off. Without a helm the ship still launches but
  does not steer. **Helm tiers** (2026-12-06): three control modules differ only by turn speed,
  `ModuleDefinition._turnRateMultiplier` times `TurnRate` (`ShipModules.GetTurnRateMultiplier` ->
  `ShipFlight.SetTurnRateMultiplier` every server step): `HelmModule_Rusty` (`helm_rusty`, x0.45, $100),
  `HelmModule_Steady` (`helm_steady`, x0.7, $250) and `HelmModule` (`helm`, "Pro Helm", x1, $500).
  All three are removable and sold in the shop's Navigation tab; each has its own item prefab (`HelmItem`,
  `HelmItem_Rusty`, `HelmItem_Steady`, in the NetworkManager's spawn prefabs in `GlobalScene`). The branch "no control module" in `ShipFlightControl.ServerStep` stays as a
  guard; normal play never gets there;
- arrival is by distance: the ship is within `ApproachDistance` (70 m) of the destination (`ShipRoute.HasArrived`).
  In this mode `ShipTransit` only gives the HUD estimate, live from the current position: distance / cruise speed;
  the HUD does not show it since 2026-12-05;
- on landing the ship eases onto the pad's landing point (`LandingSeconds` = 11 s, was 9 s) and the phase becomes `Build`;
- after a landing farther than 800 m from the world origin the world is shifted back to it
  (`ShipWorldShiftService.RecenterIfFar`, `WorldShift`; clients get it through `ShipRunDirector`);
- at every launch (`TravelInSpace` only) the server generates a **flight field** of rocks between the stations
  (`FlightFieldModule`) on a worker thread and publishes it in the `LiveField` model a tick after it is done, during
  the takeoff; every peer builds only the rocks near its camera from the placement list. The field follows world shifts and is cleared on landing, wreck / abort and the end of the run.
  The server checks the ship's hull against the field's rocks in every flight phase: a small rock breaks and damages
  the hull, a large one knocks the ship back (see "Rock collisions" in [ShipImpactModule](../ShipImpactModule/AGENTS.md));
- the old mode `HoverInPlace` is still in the code: the ship hangs at the hover point, progress is the `ShipTransit`
  timer and the next pad spawns at landing. It is chosen in the config asset or, in editor / development builds,
  through `IShipRouteDebug.DebugUseFlightMode`.

## Throttle lever
One lever on the deck (`ShipPlatform/Throttle`, ship-local (-1.75, 0.3, -1.3), behind the helm on the left: about
5 m from the helm socket, out of the pilot's 4 m aim range; moved from beside the helm so the pilot cannot reach it,
and `CanUse` refuses a seated player anyway) is both the launch lever
and the throttle; it replaced `ShipLaunchLever` / `ShipLaunchInteractable` (the old lever's NetworkIdentity was kept, so
the scene's sceneId still matches). Code in `ShipModule/Scripts/Throttle/`, numbers in `ShipThrottleConfiguration_Default`
(Addressables `Configurations`, checked by `ShipThrottleConfigurationValidator`):
- **Holding it** goes through the Grab module's held-control contract (`IHeldControl` / `IHeldControlDriver`, see
  [GrabModule](../GrabModule/AGENTS.md)): aim at the grip, hold E: `ShipThrottleInteractable` (on `Throttle/HandlePivot/Handle`)
  asks the server to take it; while E is held the mouse drags it the way it goes as the
  player sees it (`ShipThrottlePullRule`, from the lever's forward and the player's view on the deck: away from the
  player = up, toward = down, to a side = that side, blended at an angle) and the view is locked; release
  E and it stays. One holder by `PlayerKey` (`HolderKey` in the synced Shared `ShipThrottle` model, bridge
  `ShipThrottleLever` on the lever's identity); a seated player cannot use it. It lets go on release, out of reach or
  usable no more (UseController's server check), on disconnect (`UseController.OnStopServer`), on death
  (`ShipRunRiderService.ServerReleaseRider`) and on every landing / reset (`ShipBase` → `ShipThrottleLever.ServerReset`:
  the handle back at Stop, no holder).
- **The handle** (`ShipThrottleHandle`, holder's peer): the mouse moves the hand target (`ThrottlePerLookUnit`), the
  heavy handle follows with `SmoothDamp` (`HandleSmoothSeconds`, top speed `HandleMaxSpeed`), soft detents
  Stop 0 / Slow 0.3 / Half 0.6 / Full 1 pull it in within `DetentPullRadius` (`IShipThrottleDetentRule` / `ShipThrottleDetentRule`), a click on
  entering one (`DetentClickRadius`) gives a light `ICameraShakeService`
  shake (`CameraShake_ThrottleDetent`) for the holder, and a handle let go within a detent's pull radius drops into it.
  The holder sends the position at most every `SendIntervalSeconds` (0.05 s) and the last one on release
  (`ShipThrottleLocalHold`; a take the server does not confirm within `TakeTimeoutSeconds` ends the local hold).
- **The server** (`ShipThrottleServerControl`) accepts a position only from the holder (key) in reach (UseController)
  and runs it through `IShipThrottleLaunchRule` (`ShipThrottleLaunchRule`): at a station that cannot launch (`ShipBase.LaunchReadiness`: not in
  Build, the route ended, a required module missing) the handle stays at Stop; at one that can, reaching `LaunchMark`
  (0.15) takes off through the run service as the old lever did; in flight any 0..1. The flight reads the synced
  position (`ShipFlightControl`).
- **Look:** a dark base, two quadrant plates with a tick scale (minor every 0.1, detents coloured, the orange launch
  mark) and STOP / SLOW / HALF / FULL labels, the arm and the grip (`ShipModule/GameResources/Throttle/` marks);
  `ShipThrottleDisplay` tilts the handle from `StopAngle` to `FullAngle`: the holder's own hand at once, others the
  synced value eased over `RemoteSmoothSeconds`. At a station its hint
  (`ShipThrottleHintProvider`) says how to take off or why the ship cannot.
- **Debug:** the debug window's Ship → "Throttle = N" (`ShipThrottleDebugSystem` / `IShipThrottleDebug`, host) moves it
  as a push would; the loop tests launch through it.

## Riding the ship
**Standing and walking on the flying deck.** A player on the deck is a physical body all the time, at a station and in
flight: the ship is a carrier (`ICarrier`, see [MovingPlatformModule](../MovingPlatformModule/AGENTS.md)) and
`CarrierRider` carries the body with it, so walking, jumping, landings and the hover spring are the station ones. Other
players see it through PlayerReplicaModule: the owner's state packets are in the ship's axes and each copy rides its own
peer's copy of the ship (see [PlayerReplicaModule](../PlayerReplicaModule/AGENTS.md)). Nothing boards a player at the
takeoff or catches it over the deck any more: the player who stands on the deck when the ship lifts off is carried
because the float probe stands on the deck, and one who jumps or walks off the edge simply falls. A player counts as
aboard (`IShipRiders.IsAboard`, `IsLocalPlayerAboard`, used by the impact camera shake and the tests) when it is bound
to a seat of this ship or its `ICarrierRider.Carrier` is this ship's `ShipCarrier` (`ShipBase.Carrier`).
Not done yet, postponed to the ragdoll work: the ship's inertia on the bodies (a turn or a speed change carries them
exactly, nobody is thrown), the ship's hit impulses on players and players pushing players. How smooth a client's copy
stays on the flying deck with a bad link is checked by `CoopClientDeckWalkLagTest` (see
[Tests/Coop](../../Tests/Coop/AGENTS.md)).
While `ShipRider` binds a player to a seat it also marks the movement held (`CharacterMovableBase.SetHeld`), so a
ragdoll body stands at the seat instead of walking (see PlayerBodyModule).

**The ship as a carrier.** `Riding/ShipCarrier` (`ICarrier`, on the ship's root, runs first in each physics step)
calls `ShipBase.ServerFlightStep`: the server's flight is stepped once per physics step with the physics step time, and
the ship's body goes to the flight's pose by `MovePosition` / `MoveRotation`, interpolated in flight (set at takeoff),
so the ship and the riders, cargo and camera that follow its drawn transform move smoothly. Snaps, landings and world
shifts still place it at once (`ApplyDisplayPose`). `ShipCarrier` keeps the ship's step poses (`ShipBase.TakeStepPose`: the pose the flight moved the body to in this
step, since `MovePosition` only lands in the physics step; reading the body gave the last step's pose and made a
player on a client's deck slide during the autopilot),
its id is the pose sync's `netId`, and `Holds` is the deck's walk boxes (0.3 m past them) up to 6 m above the deck
surface. A step longer than 5 m is a placement (the world shift at a landing, a berth snap), not a move:
the poses before and now are the same then, so nobody is carried by it. The world shift moves the players itself:
`ShipRunDirector.ServerShiftWorld` calls every player's `IPlayerBodyPlacement.ServerShift` (each owner moves its own
body, the copies follow; carrying them too dropped both players into the void at a landing). A client's ship moves on physics steps too: `ShipCarrier` calls `ShipBase.ClientFlightStep`, and
`ShipPoseSync.ClientStep` samples its buffer at the step's show time (a `SmoothServerClock` eased toward
`NetworkTime.time`, minus the 0.06 s interpolation delay; none for the local pilot) and moves the body there
(`ShipBase.MoveBody`), interpolated while flying (set in `OnClientFlightChanged`).

**Seats bind.** Only a seat binds a player to the ship: `ShipRider` (the network side: the synced seat offset, ship,
seat and key, the commands, the order of a frame) with its parts in `Scripts/Riding/`: `ShipRideBody` (binding the
body: kinematic, no collisions, no interpolation or spring, placed at the seat offset each frame; releasing gives it
all back) and `ShipSeatRide` (a moving seat point such as a turret's, the standing spot when getting up). The server
seats a player (`ShipSeats.ServerTrySit` → `ShipRider.BindToSeat` + `ServerLockSeat`: the seat offset and the ship in
SyncVars); the owning client binds itself when the synced sockets name it (`ShipSeats.ClientSyncSeat`), every other
peer from the synced ship (`OnRideShipChanged`). A seated player's copy is left alone by the copy driver while bound.
On the owner's peer the leave button (Q, `CharacterInputBuffer.LeaveHeld`) stands up from any seat (`CmdStand`);
the seat's interactable only sits a player down; `OwnerRequestStand` stands up from code (tests); the helm and turret input goes through `OwnerSendSeatInput`. An explosion that knocks a
seated player down stands them up too: `ShipRiderExplosionEject` (on `DummyPlayer`, an ExplosionModule receiver) calls
`ShipRider.ServerStand` on the server. Standing up:
- at a station the server releases the rider on every peer (`ShipRider.ServerRelease`) onto the still deck;
- in flight the server moves the rider to the standing spot and clears `_seated`; the owner, seeing that, releases the
  binding there (`ReleaseStandingRider`, a client ends the ride on the server with `CmdEndRide`) and leaves with the
  seat's velocity in the world, so the carrier takes the ship's speed off and the player stands still on the deck.
More about the binding:
- **the ship going away releases its riders** on every peer (`ShipBase` → `ShipRiders.ReleaseAllOnLeave` →
  `ShipRider.ReleaseFromLeavingShip`): when its map starts to unload (`ConnectionNetworkEvents.MapUnloading`, before the
  players are moved to the next map; a hull loss, the whole crew dead or Start) and again in `OnDestroy`. Every
  rider bound to it there gets its body back (not kinematic, collisions, hover) where it
  stands, without the ride's velocity; the server also clears the rider's ride and
  seat SyncVars, every seat and the throttle. Before 2026-10-26 a hull loss in flight left the crew bound to a ship the
  next map no longer had: frozen in the void of the lobby and unable to walk in the next run;
- a landing releases every seated rider after the berth snap and the origin shift (`ShipRunService.FinishLanded` →
  `ShipRiders.ServerReleaseRiders`);
- a client that spawns the ship while it flies gets the flight state through the `ShipPoseSync._flying` hook: Mirror's
  generated SyncVar deserialization calls the hook on the first spawn too, whenever the value differs from the default;
  the same holds for `ShipRider._syncedRideShip` of a player already seated;
- in editor and development builds every bind and release is logged with `[ShipRide]` (`Debug/ShipRideDiagnostics`,
  compiled only under `UNITY_EDITOR || DEVELOPMENT_BUILD` together with its call sites): who, where on the deck
  (ship-local, height above the deck), flying on this peer, host / client.

The old ways were removed on 2026-11-24: the kinematic standing ride (`ShipDeckWalk` with `RideVertical`, the synced
standing offset `ShipRideOffsetStream` / `RideOffsetBuffer`, the takeoff boarding and the catch over the deck with
`ShipDeckRideRule`, the deck edge drop and the reboard delay) and its "Deck ride: new / old" toggle.

## Overboard (drifting in open space)
A player who leaves the ship in flight, or the ground's areas in the lobby and at a station, does not fall: it drifts
in open space. Code in `Scripts/Overboard/`, numbers in `ShipOverboardConfiguration_Default` (Addressables
`Configurations`).
- **The server decides** (`ShipOverboardSystem`, every tick, asks the pure `ShipOverboardRule.Decide` about every
  player's `ShipOverboardRider`; synced: overboard and since when). A takeoff or a landing starts the safe space over
  (`ShipOverboardRider.WasFlying`), so a player left at a station does not go overboard when the ship leaves.
  A player held by a station (`ShipOverboardRider.IsHeld`: a seat, a telescope on a point of interest) is safe in
  flight (counts as aboard, so a drift ends) and on the ground (counts as inside) since 2026-12-04.
  - **In flight:** a player who rode the ship in this flight (`IShipRiders.IsAboard`) and is out of the ship's volume
    (the deck's walk area widened by `VolumeEdgeMeters` 2.5 m, `VolumeMinHeightMeters`..`VolumeMaxHeightMeters`
    −1.5..8 m over the deck surface) drifts. Back: the owner's peer catches its drifting body over the deck after
    `MinDriftSecondsBeforeCapture` (1 s) when `ShipCarrier.Holds` it (`ICarrierRider.CatchInAir`: it rides the ship,
    keeping its speed relative to the ship up to `CatchKeptSpeedMeters`, 6 m/s since 2026-11-29 (was 0: it stopped dead),
    `CarrierMotion.CaughtVelocity`), the owner's packets say it rides, and the server ends the drift. Since 2026-12-03
    the catch also arms a slide (`CharacterMovableBase.BeginCatchSlide`): from the first step the movement drives the
    body on the ground, for up to `CatchSlideMaxSeconds` (1 s), its speed above what the walk wants is braked at
    `CatchSlideDeceleration` (8 m/s²) instead of the walk's brake (which stopped 6 m/s in under 0.1 s, an abrupt halt), so
    from 6 m/s it slides about 0.75 s and 2 m. The owner's packets carry the slide and copies slide with it, see
    CharacterMovableModule in the root AGENTS.md. Since 2026-12-03 `BoardLikePlatform` (on by default, a test
    toggle) replaces the catch: over the deck (`ShipCarrier.Holds`) the owner's peer ends the drift itself, the body falls
    onto the deck with its own speed and boards the ship by standing on it like a lobby platform (`CarrierRider`), and
    the server then ends the drift for everyone; a body that falls past the edge first drifts again. Off: the catch above. Past `MaxDistanceMeters` (400 m) or
    `MaxDriftSeconds` (240 s): `IShipOverboardEvents.OnDriftLimitReached`, PlayerLifeModule kills it
    (`DamageType.Drift`). Since 2026-11-29 any registered `OverboardArea` is safe in flight too, and a drift ends right
    over its floor after `MinDriftSecondsBeforeCapture`: a contract point's platform in the field (see ContractModule).
  - **On the ground** (no ship: the lobby; or the ship standing at a station): the safe space is any `OverboardArea`
    or the standing ship's volume. An `OverboardArea` is a list of floor colliders, its space their live bounds
    (its `Gravity Space`, a box where every point counts as over a floor, is for closed places such as a mini-game's level)
    widened the same way (`ShipOverboardRule.IsInArea`), so it follows a moving platform, and an optional return
    point. Placed on the lobby's floors in `LobbyScene` (return point: the lobby's `SpawnPoint`), on `TestPlatform`
    (MovingPlatformModule) and on `StationPad` (no return point). Lobby areas register in a
    `ComponentRegistry<OverboardArea>`; a station pad is spawned without a context, so `OverboardAreas` takes the
    current pad's area from `IShipStationPads.CurrentPad`. A player who was inside and leaves drifts; right over a floor
    or the standing ship's deck again (inside its bounds, above its top: `IsOverFloor`, `IsOverShipDeck`; beside or
    under it the gravity would pull the player off again) after `MinDriftSecondsBeforeCapture` the drift ends and it
    falls back onto the floor; past `AreaMaxDistanceMeters`
    (900 m from the nearest area since 2026-12-19, was 220: the dive's two platforms are 1.6 km apart) or `AreaMaxDriftSeconds` (0: no time limit, since 2026-12-18 for the dive field, was 60 s) it is put back (`IPlayerBodyPlacement.ServerPlace`)
    at the nearest area's return point, else on the standing ship's deck spawn point; no death. **Temporarily off in
    the lobby (2026-11-27):** past the limit nothing happens when an area with a return point is found, so a player
    blown far away there keeps drifting; the stations' deck return still works (`ShipOverboardSystem.ReturnToArea`).
- **The drift** (`CharacterDrift`, CharacterMovableModule): each peer drifts the body it simulates: weightless
  (`IMovableBody.SetWeightless`), the movement neither walks nor jumps; where the body is simulated for real (the
  owner, the server for an AI body) the speed fades to a slow drift, while a copy keeps the velocity its packets
  bring (since 2026-12-03: a copy fading on its own between packets shook in a fast flight), the owner's
  move keys push it weakly, 2 m/s² up to 2 m/s along the view (`Move Keys Push` in `ShipOverboardConfiguration_Default`, off on 2026-12-20,
  on again since 2026-12-21; the rope and the backpack are the ways to fly fast). They turn it much more than they push it, as in the old
  fast flight: the pose turns by the flight a push 15 times stronger would give (`Move Keys Turn Scale`, `CharacterDriftKeysTurn`; not on
  the rope's flight to a rock; another player's copy has the keys only flat, so it does not see the turn up or down). The debug window's Flight → "Fly with the move keys" checkbox (`Debug/ShipOverboardDebugSystem`, off at the start, this
  peer only) makes that push 10 times stronger in the editor and development builds (not while it lies limp in a knockdown); the ragdoll turns smoothly to fly head first (PlayerBodyModule), the more the faster it flies: upright below `Head First Min Speed` 0.3 m/s, fully head first from `Head First Full Speed` 6 m/s (since 2026-12-19; before, fully head first from 0.3 m/s and a slower body kept its turn, so a slow flight swapping sides swung the body half a turn over). The fall kill
  skips a drifter (`IShipOverboardQuery`). Ends also on death (`ShipRunRiderService.ServerReleaseRider`). Not restored
  on a rejoin.
- **A body with `OverboardDriftBody` that is switched off is gone** (`OverboardDriftBody.IsGone`, since 2026-12-30): the dive's rocks wait like that to be used again.
- **Loose items drift too** (`ShipOverboardItemSystem`, server, every 0.2 s, rule `ShipOverboardRule.DecideItem`, since
  2026-11-27): a grabbable item nobody holds, or since 2026-12-13 a loose body that is no item marked with
  `OverboardDriftBody` (the dive's asteroids and crystals; one spawned out in space drifts at once through `ILooseBodyDrift`), and the server's physics moves (not held, not pinned deck cargo, not
  installed: not kinematic) that is outside every safe space (the ship's volume, in flight or standing, and any
  `OverboardArea`) loses its gravity and gets `ItemDriftLinearDamping` / `ItemDriftAngularDamping` (1.2 / 0.4; linear was 0.6 until 2026-11-27, now as fast as a player's drift fade; since 2026-12-15 an
  `OverboardDriftBody` whose owner set its own damping, `SetDriftDamping`, gets that instead: a dive rock's size class), so its
  speed fades to a slow drift; one thrown off the flying ship hangs where it was and falls behind. Right over a floor or
  the deck again after `MinDriftSecondsBeforeCapture` it gets its gravity and damping back; farther than
  `ItemMaxDistanceMeters` (900 m since 2026-12-19 for the dive's path of rocks, was 220, 100 until 2026-12-18) from the ship and every area it is removed (`NetworkServer.Destroy`, also a scene
  item such as the lobby's weapons, and the helm if it is thrown away). Nothing synced: clients see it by its network body.
- **Rocks far from the platforms are not checked** (since 2026-12-21; before, all 278 rocks asked all 104 floors of the dive's two
  platforms every 0.2 s, about 30 ms in one frame). An area's `OverboardBodyZone` (a trigger ball on a child on the Ignore Raycast
  layer, sized on start from the floors, `OverboardBodyZoneShape`) knows the marked bodies (`OverboardDriftBody`) near it; one that drifts
  outside every zone (`FarDriftBodies`) is checked only every `Far Body Check Seconds` 10 s (its removal past the max distance). Items
  (grabbables) are always checked: one may be let go of out in space. With a ship, or with an area that has no zone, every body is
  checked as before: **a new platform in `DiveScene` needs a zone**. Zones stand on both platforms of `DiveScene`; the lobby, the stations and the
  points have no marked bodies and no zones.
- **One check asks less** (since 2026-12-22): the floors' bounds are read from the colliders once a frame or physics step
  (`OverboardFloorBounds`), and a body is asked only what the rule needs (a drifting one whether it is over a floor, any other
  whether it left the safe spaces; the distance only for one outside every zone). With 5 000 rocks in the dive a check went from 15.7 to
  about 4.4 ms, still in one frame every 0.2 s.
- Not done yet: the "man overboard" sonar contact.

## The station pad's ground
`StationPad.prefab` (every station; the first one is the instance in `GameScene`) stands on floating rock islands like
the lobby (2026-11-27; it was a flat 20 x 42 m `Deck` box): `RockIslands/Island_Main` covers the old deck's footprint
(x -11..11, z -14.5..30, about 280 PolyOne rocks laid flat side up, top at 0.4 m with dips of at most 0.4 m and no holes,
an uneven rim and rocks hanging below), and six far islands (the lobby's, copied) stand 40-65 m away, 17-22 m below or
25-31 m above the pad so they stay out of the ship's approach. Every rock has a MeshCollider of its own shape on
`Ground` and all of them (about 500) are the pad's `OverboardArea` floors. `GameScene`'s old ground planes and step cube
are gone. The ship's landing point, the kiosk, the delivery pad and the terminal are unchanged.

## Cargo on the deck
The flying deck is moved by code, not by physics, so it carries the grabbable items on it itself (`ShipDeckCargo`, run
by `ShipBase.LateUpdate` on every peer):
- **only in flight.** At takeoff (`ShipBase.BeginTakeoff` → `ServerBoardDeckItems`) and then every 0.2 s the server
  takes every loose item over the deck (at most 2.2 m above its surface; the scan buffer grows as needed, it was 24 colliders while one player's ragdoll has 20) and pins it in ship space (kinematic, network
  body off); an item that physics already put to rest is pinned where it lies. When the flight ends (landing after its
  origin shift, a wreck or a reset) the server lets go of all of them: each gets the loose-item physics back from
  `Grabbable.ApplyLoosePhysics` (server: dynamic and awake; client: its network body), so at a station items lie,
  topple and can be pushed off the deck as anywhere else;
- **an item let go in flight** (`HeldItemRegistry.OnItemReleased`, any item, also one carried aboard at the station)
  over the deck up to `ShipFlightSettings.CargoCatchMaxHeight` (6 m) above its surface is caught in that frame where it
  left the hand (its place is taken at the release, against the ship as last drawn: until 2026-11-30 it was taken at the
  catch, when the ship had moved on, so at 64 m/s the item landed 1-2 m behind or off the deck), levelled
  to its heading in ship space, and **falls onto the deck in ship space** (`DeckCargoFall`: gravity, a `Rigidbody.SweepTest`
  for the ship's parts and other items, not players: it would hang in the air once they walk away; the deck surface under it from `ShipDeckGeometry` with the item's lowest collider point
  from `DeckCargoLowestPoint`). Clients run the same fall from the synced start pose; the server then sets the entry to
  its resting place (`DeckCargoEntry.IsResting`), which corrects them and is what a player joining later gets;
- before 2026-10-26 the deck pinned every item it found over it, falling or not, at a station too and for good: an
  item dropped from the hand or still falling when the scan caught it hung in the air there, could not be pushed off
  the deck at a station, and on a client that took it while its own peer still showed it in the hand the network body
  stayed off for good (the item froze there for that client).

## Ship model (2026-12-07)
`ShipPlatform/ShipModel` is `GameResources/Models/Ship/Ship.fbx` (13.4 x 7.9 x 6.4 m in the file, rig Generic:
`Ship_Rig` bones for the wire and the windsock, for Animation Rigging later; material `Ship_Stylized.mat`, URP Lit with
`Ship_Stylized_Color.png`). The file is made for a 1.7 m hero; the game's hero is scaled 1.76 (about 3 m), so the
model has scale 1.76 (about 23.6 x 13.9 m). It sits at (0.10, -0.79, -3.48), rotated -90° on Y, so its bow faces +Z,
the cabin and the engines are at the stern (z -13.3 .. -5.5) and the open deck (y 0.30) runs to z 7.3. The barrel and
the two crates of the model are switched off (cargo comes later). The model itself has no colliders. `Deck` has
eleven walk boxes (`ShipBase._deckColliders`, `_deck` = the first) — the open deck 0.30, the well -0.16, five stair
steps, the stern platform 2.27, the bow 0.90. `ShipPlatform/HullColliders` (layer Ground) follows the model part by
part, because the active ragdoll reacts to the real shape: thin rotated boxes (about 0.2 thick) for walls, panels and
slopes, Y-direction capsules for pipes, rails and the mast, solid boxes for blocks (the stern red box, bench, front
wheels) and four rotated boxes as an octagon for the stern engine wheel. Keep that style when adding parts; no
MeshColliders and no generated boxes. Below the decks: `SternBody` fills the stern block under the stern deck (y 0.15
.. 1.71), the stern side engine pods are two crossed boxes each plus a casing box, the bow wheel pair under the bow are
octagons (axis along x). The hull bottom is at y -0.79, so `StationPad`'s `LandingPoint` / `BuildBerth` stand at y 1.11
(the pad's rocks reach 0.21 under the hull); the lobby pad is an instance of that prefab. `RideVolume` (14.8 x 5 x 23.5, from y 0, so it covers a player standing on the stern) and the
`ShipHullVolume` boxes (stern block + open deck) were fitted to the model. The red box on the stern is two colliders
(`SternRedPlatform` up to 2.86, `SternRedBox` from z -8.09 back) so the throttle lever standing on the platform in front
of it stays clear for the aim.

In flight, a ship slowed below `ShipFlightSettings._hoverRockMaxSpeed` (or flying in place) hangs in the air and rocks
gently (`ShipHoverRock`: a roll and a smaller pitch, `_hoverRock*`), fading in and out; not while taking off, landing
or turning, and never at a station. It is part of the flight rotation, so the pose sync and the carrier take it along.

The cabin is the open booth on the stern's right (x 0.5 .. 6, roofed, open on its left side): `ControlSocket` stands
in it at (3.3, 2.29, -7.9), the helm facing the window. `TurretSocket` is on the bow protrusion at (1.4, 0.92, 8.7).
The engine sockets are hidden (`MeshRenderer` off, the model draws the engines) and stand on the stern floor where the
crew can reach them for repairs: left (-5, 2.29, -6.6), right in the booth (5.4, 2.29, -11.6). Each socket's
`ModuleDamageEffects` child moved with it. The radar socket is on the stern's left (-4.39, 2.29, -6.41) and the tool
rack on the deck's left side (both placed by hand). Not moved yet: the throttle, the spawn points, the hull damage
points and the neon lamps (they follow the old, smaller deck; the rear damage points are under the stern platform).

## Loop status (2026-10-11)
- modules stay on the ship after a normal landing. `ServerResetForBuild` resets every socket to its starting module
  (the propellers and the rusty helm) or to empty only at the
  start and end of a run and on a wreck (`ShipRunService.FinishAtCurrentPose`, only when the next pad is missing; the unused `ServerAbort` was
  removed on 2026-10-25);
- an empty socket shows what it takes through its `EmptySocketHint` child (`ShipSocketEmptyHint`, never usable, its
  trigger on only while the socket is empty, `ShipSocket.OnInstallChanged`); a socket with a module shows no hint.
  Only sockets without a starting module have it (radar, turret); the propellers and the helm are always there. A
  `ShipSitInteractable` with `_volume` set (the turret seat, the helm) turns that volume on only while a module stands
  in its socket, so an empty turret socket shows no seat.
  The socket's own root box is off on the engine, radar and turret sockets: through it the aim found the socket's
  `ShipModuleRepairInteractable` and showed "Broken module" on working modules. `ControlSocket` keeps its box (the
  helm seat uses it);
- since 2026-12-07 the ship's sockets have no `ShipInstallInteractable` / `ShipUninstallInteractable` (a purchase
  installs, see "the base ship" above); the two classes are still in the code and some coop / LoopSmoke play mode
  tests still drive them (`CoopClientShipWork`, `CoopWeaponsTest`, `LoopSmokeHandCheck`, `LoopSmokeTurretTierCheck`):
  those tests need rewriting for the purchase flow. Engine and turret slot views carry a
  trigger `AimCollider` (layer Interactable) so the aim finds the module itself, not only the socket's box;
  `ShipSocket.ServerClearInstall` (replaced by a purchase, or sold in the shop's Sell tab) stands up whoever sits at the
  module first; the loose `HelmItem` carries only the helm's look (no `ShipSeat` / `ShipHelmStation`: an uninjected
  station on a spawned item threw in `Update`);
- free module drops at stations (`ShipStationCatalog.Drops`, `ShipStationDropService.SpawnDrops`) are off: the crew
  buys its modules in the shop. The switch is `ShipStationCatalog._areDropsEnabled` (off); a run always starts on
  loop 0 (the playtest stage presets were removed on 2026-12-05);
- the final ship stats are synced to clients (`ShipStats` model) and gameplay reads every one of them: `FlightSpeed`
  (cruise speed, base 1 (the starter ship without engines); per engine socket, two sockets: the large engine +3.5
  (1 000), the rocket engine +1.5 (400), the propeller +0.5 (150), so a pair flies 64 / 32 / 16 m/s, each kind's pair twice the one before; until 2026-11-30 +0.5 / +0.25 / +0.1),
  `DodgeRange` (side sway), `Hull` and `Armor` (see "Ship hull" in Key places below) and `SonarRange` (the sonar's range in metres, base 0,
  the radar module +1000; see [SonarModule](../SonarModule/AGENTS.md)); no module changes `DodgeRange`, `Hull` or `Armor`. The unused `Thrust` and
  `Handling` stats are removed (2026-10-25);
- **ship hull:** `ShipStatType.Hull` is the hull HP, an accumulative stat (current + max, start 100/100 in
  `ShipAccumulativeStatsConfiguration_Default`). Only `ShipHullService.ServerApplyDamage(ShipDamage)` (`IShipHull`)
  takes it down; `Armor` is a damage reduction (`ShipHullConfiguration`: 1 % per point, at most 75 %; base armor 0).
  The current and max hull are synced in the `ShipStats` model (`Hull`, `HullMax`), so a player joining at a station
  sees the right value; every player has a hull bar in the game HUD that flashes on a hit. The hull is full at the
  start of a run (every `ServerResetForBuild`) and is repaired for free on every landing while
  `ShipHullConfiguration.RepairOnLanding` is on (default). A module modifier on `Hull` raises the max and adds the same
  amount to the current hull; taking it off lowers the max and only clamps the current hull to it (never heals).
  Hull 0 sends the whole crew to the lobby once, through the same exit as "the whole crew is dead"
  (`IShipHullEvents.OnDestroyed` -> `PlayerLifeSystem`, after `AllDeadReturnDelay`), not through a `Wreck`.
  Small rocks the ship flies into deal hull damage (see "Rock collisions" in [ShipImpactModule](../ShipImpactModule/AGENTS.md)); large rocks deal none by
  default (`ShipRockImpactConfiguration.LargeRockDamage` = 0);

## Known limits
- A client that spawns the ship while it flies is not tested: a join in flight is turned away, so no test reaches it;
  it relies on the SyncVar hooks above firing on the first spawn. The server kills a fallen player by its server
  position (`FallKillSystem`), which is its copy of the player, the copy delay (0.1 s) plus half a round trip behind
  the owner.
- **No world shift in flight.** On loop 4 the ship is ~8-9 km from the origin before the landing recenter (float
  step there is ~1 mm); deck and camera jitter at that distance is not checked yet.

Known issue: in the first cruise of a `DeckFeelHarness` run the player jumps about 136 m in one frame, dies and the
crew returns to the lobby, so the harness ends with "FAIL ship cannot launch". Seen on 2026-10-06 and again on
2026-10-16, also on the base commit. The `[ShipRide]` log showed the cause: the harness's walk legs in cruise were
written for a confined deck and walk the player off the narrow nose of the deck, which drops it off the ship by design.
It is not a riding bug; the harness is not fixed yet (and since 2026-11-24 it measures the carried deck, not the bound
ride it was written for).

## Key places
| What | Where |
|---|---|
| Ship, flight, riders | `Assets/Features/ShipModule/Scripts/`: `ShipBase` (ties its parts: `ShipDeckGeometry`, `ShipModules`, `ShipRiders`, `ShipSeats`, `ShipFlightControl`, `ShipDeckCargo`), `ShipFlight`, `ShipPoseSync`, `ShipRider` (+ `Riding/ShipCarrier`, `Riding/ShipRideBody`, `Riding/ShipSeatRide`, `ShipRideDiagnostics`, see "Riding the ship" above), `ShipRunDirector`, `ShipRunService` (phase machine) with `ShipStationPads`, `ShipStationDropService`, `ShipRoute`, `ShipFlightStatService`, `ShipWorldShiftService`, `ShipRunRiderService`, `ShipRunBindingModel` |
| Flight and landing settings | `ShipFlightSettings` (+ `ShipFlightConfig_Default.asset`), `ShipRunConfig` |
| Modules and slots | a module is one `ModuleDefinition` asset (`ShipModule/GameResources/Modules/`: id, slot type, item prefab, slot view, name, price, stat modifiers); `ModuleCatalog` lists them all and resolves a module id (`ModuleCatalogValidator` checks it at startup); `ShipItem`, `ShipSocket` (+ `ShipSocketRule`, state in the `ShipSockets` model), `Ship*Interactable`; catalogs in `ShipModule/GameResources/Configurations/` (Addressables) |
| Stats | `Assets/Features/StatsModule/`, `ShipStatType` (`DodgeRange` 2, `Armor` 4, `FlightSpeed` 5, `Hull` 6, `SonarRange` 7: assets store the numbers, so never renumber; 1 and 3 were the removed `Thrust` / `Handling`, do not reuse them, and `ShipStatsConfigurationValidator` / `ModuleCatalogValidator` reject a stat number the enum does not define), `ShipStatEntity`, `ShipStatSheet` (server: base values from `ShipAccumulativeStatsConfiguration` plus module modifiers; `Hull` is the only accumulative ship stat: modifiers raise its max), synced `ShipStats` model; player movement stats are `PlayerStatType` / `PlayerStatsConfiguration` in `CharacterMovableModule/Scripts/PlayerStats/` |
| Ship hull | contracts in `GameCoreModule/Scripts/Contracts/` (`IShipHull`, `ShipDamage`, `ShipDamageCause`, `IShipHullEvents`: any module can deal damage or listen); `ShipModule/Scripts/Hull/`: `ShipHullService` (the one damage entry and the landing repair), `ShipHullDamageRule` (armor), `ShipHullStat` (the bound ship's Hull / Armor stats, publishes `ShipStats`), `ShipHullEventBus`, `ShipHullConfiguration` (+ `ShipHullConfigurationValidator`); HUD bar `ShipHullView` / `ShipHullPresenter` in `LobbyModule` (game HUD; flash timing in `ShipHullHudConfiguration`); hull 0 -> lobby in `PlayerLifeSystem` with `CrewLobbyReturnSchedule`; the debug window's Ship → "Hit the hull" hits it with `DebugDamage` (or the typed damage), "Destroy the hull" takes it to 0 (host, editor / development builds, `ShipHullDebugSystem` / `IShipHullDebug`) |
| World shift | `WorldShift` (count and total of the shifts), `ShipWorldShiftService`, `ShipPoseSync`; content outside the ship module follows a shift through `IWorldShiftFollower` (server: `ShipWorldShiftService.ApplyWorldShift`, remote clients: `ShipRunDirector.RpcShiftWorld`) |
| Cargo on the deck | `ShipDeckCargo` (+ `DeckCargoItem`, `DeckCargoFall`, `DeckCargoLowestPoint`, synced `DeckCargoEntry` list in `ShipPoseSync`), see "Cargo on the deck" above |
| Seats and the helm | Seats: `ShipSitInteractable` seats a player (`ShipSeats`); what the seated player does lives in the slot view's `ISeatStation` (a turret: `ShipTurretStation`; the helm: `ShipHelmStation`): a new seat role is a new station, not a branch in the rider or the seats. There is no seat role enum any more (`ShipSeatRole` is gone): `ShipSeat` is only the sit point. **Occupancy** is keyed by the player's stable `PlayerKey` (rule "Player data and rejoin" in the [root AGENTS.md](../../../../AGENTS.md)): `ShipSocketState.OccupantKey` in the synced `ShipSockets` model, written by the server through `ShipSeatRule` (one occupant, only the occupant stands up); every `ShipRider` carries its key in a SyncVar the server writes at spawn (`ShipRider.Key`), and any peer finds the player of a key with `IShipRiders.TryFindByKey` (a lookup in `ShipRiderKeyModel`, where every rider registers itself while spawned on that peer, riding or not). A disconnecting player frees its seat (`ShipRider.OnStopServer` -> `ShipBase.ServerRemoveRider`), so a player who comes back with the same key stands on the deck at a spawn point and the seat is free. **The helm** (`HelmItemView` with `ShipHelmStation`, `ShipModule/Scripts/Helm/`): on the seated owner's peer the move stick's sideways axis (A / D) steers; the host's flight reads its own stick at once, a client pilot sends it at most every `ShipFlightSettings.HelmSteerSendSeconds` (0.03 s) through its rider's generic seat input (`ShipRider.OwnerSendSeatInput` -> `ShipSeats.ServerReceiveSeatInput`, which hands it only to the station of the seat the sender holds, `ISeatStationOwnerInput`); `HelmSteer` keeps that steer for the current pilot only, so a pilot who leaves or stands up steers nothing. The flight asks `IShipSteering` (`ShipSteering`: the first slot view implementing `IShipSteeringStation` with a pilot) for the steer, and the client pose sync asks it whether the local player steers (no interpolation delay then). While seated, that peer also sees the whole ship: `ShipHelmStation` begins CameraModule's ship view around `ShipViewAnchor`, cut in and out behind a brief black screen (`ILoadingScreenService.CoverBriefly`, `ShipFlightSettings.HelmViewCoverSeconds` / `HelmViewUncoverSeconds`); pressing to sit or stand there goes through `ISeatStationCoveredUse` (`ShipSitInteractable.OwnerUse`): the screen covers first and the request is sent in the dark, so the jump to the seat is hidden too (Jump to stand up is not covered that way), (a child of `ShipPlatform` at the ship's middle that follows only the ship's heading, so the view stays level) and ends it on standing up; the anchor is looked up only then, as a helm view can be built without a ship. Jump stands up from any seat (`ShipRider`) |
| Deck debugging | `ShipModule/Scripts/Debug/` (editor / development builds only): `DeckFeelHarness` (deck feel measurements), `ShipHullDebugSystem` (the on-screen ship stats line was removed on 2026-12-06), `WeaponDebugTargetSystem`, and, in their own modules, `ShipImpactModule/Scripts/Debug/ShipRockImpactDebugSystem` (see [ShipImpactModule](../ShipImpactModule/AGENTS.md)) and `ShipDamageModule/Scripts/Debug/ShipDamageDebugSystem`: each registers its actions in the debug window (see [DebugModule](../DebugModule/AGENTS.md)); `ShipDebugActionConditions` holds their availability checks (host, a ship, in flight). There are no debug keys any more |

## Tests
- `Features.ShipModule.Editor.Tests`
- EditMode guard: `ShipSocketIdTests` (every ship socket has a unique id).
- EditMode guard: `ShipItemNetworkBodyTests` (every network transform in a feature prefab targets its own prefab: the
  wrench and the hammer were copies whose network body still synced `PropellerItem`'s transform, so clients saw them
  frozen where they spawned or were let go).
- The throttle's `ShipThrottleLaunchRuleTests` (a station that cannot launch keeps Stop, the launch mark takes off, any
  share in flight without a launch), `ShipThrottleHandleTests` (inertia and top speed, soft detents, one click per
  detent, a max position at Stop, the drop into a detent on release, mode names), `ShipThrottleLocalHoldTests` (send
  rate and the last position on release, lost to another holder, to the server's let go, to an unconfirmed take) and
  `ShipCruiseSpeedTests` (the acceleration limit down to 0, no limit, the ship standing still at throttle 0).
- The helm's and the seats' `HelmSteerTests` (the host pilot's stick, a client pilot's sent steer and its send cadence, no steer left from a pilot who stood up) and `ShipSeatRuleTests` (one occupant by key, only the key holds the seat, a rejoined player's key, a freed seat equals a never-seated one).
