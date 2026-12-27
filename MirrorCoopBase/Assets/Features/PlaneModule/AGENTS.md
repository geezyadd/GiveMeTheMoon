# PlaneModule

The player's plane, a prototype since 2026-12-27: **C** (`Ability3`) calls a plane
that flies up from behind and pulls the player in by a rope, **C** or **Q** (`Release`) lets them jump out; in it the **left mouse button** (`Fire`) is the machine gun and
the **right one** (`HandHold`), held, the rockets, **Shift** (`Sprint`), held, the boost. The plane is bought in the shop
like the other skills and comes with the machine gun alone; the rest is bought after it (see "The skill and its upgrades"). No tutorial step yet.

## The skill and its upgrades
- A ride lasts as long as `PlaneTimeUpgrade` says, counted from the cabin; then the server ends it like the leave key
  (`PlaneRideRule`). However it ended, the next call waits `Cooldown Seconds` (30 s). Both are in the synced `PlaneRide`.
- Upgrades (UpgradeModule, each player's own; the shop's Plane tab, hidden until the crew finds the first blueprint (since 2026-12-27, was open from the first level; see DioramaModule), prices are placeholders):
  | Upgrade | Values by level, the first one is free |
  |---|---|
  | `PlaneTimeUpgrade` ("Plane") | 0 (no plane) / 20 / 30 / 45 / 60 s in the cabin; its first purchase, 300, is the plane itself and opens the rest of the tab |
  | `PlaneRocketsUpgrade` | 0 / 2 / 4 / 6 rockets under the wings |
  | `PlaneRocketPowerUpgrade` | 300 / 600 / 1000 / 1600 damage to a rock |
  | `PlaneRocketReloadUpgrade` | 4 / 2.5 / 1.5 s until another rocket hangs in the place of a launched one |
  | `PlaneBoostUpgrade` | 0 / 2 / 4 / 7 s of boost |
- `PlaneBoostTank` (the pilot's peer only): held, the boost runs down; let go, it stays 0.6 s and comes back at 0.35 s a second;
  run dry, it has to be let go first. Every ride starts with a full one.
- `LocalPlaneSkill` feeds `LocalPlaneSkillModel` (the HUD) and `PlaneHints` (the keys of what the plane has, instead of the drift's).
- HUD: `PlaneSkillView` in `GameHudWindow.prefab` is an `AbilitySlotView` last in the row of the abilities (`Abilities/Content`), shown once the plane is bought, with a `HudLine` of the boost
  above it: the time left in the plane, then the cooldown. It stays while the ride locks the actions; the abilities leave the row then, so it moves to its left end.

## How it works
| Part | What it does |
|---|---|
| `LocalPlaneInput` | the keys; ignored while the controls or actions are blocked, seated or knocked down |
| `PlayerPlane` | the network path, on `DummyPlayer`: `CmdBoard` / `CmdLeave`, the synced `PlaneRide`, the pose stream |
| `PlaneApproach` | the plane's way to the player by time alone, the same on every peer; `PlanePassage` picks where it meets them |
| `PlanePilot` | the player on one ride: pulled in, sitting, jumping out |
| `PlanePilotFigure` | the hero seen meanwhile: a bare model with whole clips (`PlanePilotAnimator`), dressed and posed like the body, both arms stretched to the rope |
| `PlaneBoardingRope` | the drawn rope of the pull; it holds nothing |
| `PlaneControlLock` | movement, look and actions off from the key to the cabin and in the jump |
| `PlaneSeat` | holds the player's own body, asleep and hidden, where the figure is |
| `PlaneVehicle` | the plane's prefab: rigidbody, seat, view anchor, propellers |
| `PlaneFlight` | the turning alone, no scene: the nose goes after the view, the plane banks into the turn |
| `PlaneCopyMotion` | another player's plane, shown from the poses its pilot sends |
| `PlaneArms` | the plane's machine gun as an `IWeapon` and its rocket rack; both aim at the crosshair's point |
| `PlaneRockets` | the rockets' own network path, on `DummyPlayer` |
| `PlaneRocketRack` | the rockets hanging under the wings, launched in turn left and right |
| `PlaneRocketBlast` | the server's damage of a rocket to the dive's rocks |
| `LocalPlaneView` | the pilot's camera (CameraModule's ship view with the plane's own distance) and the action lock |

- The plane always flies forward at `Speed` (40 m/s); the mouse turns the view and the plane turns after it.
- The pilot's peer flies the plane. Every peer makes its own plane from `PlaneRide`; it is not a network object.
- **A / D** (`Movement`, left / right) held: a barrel roll that side (`PlaneRoll`, 400 degrees a second) on top of the bank; the
  course stays. The spin builds up along a curve over 0.9 s (`Roll Speed Up`). Let go in a fast spin, the plane finishes the
  round and eases out upright; after a short press it eases back.
- The view takes its pitch and yaw from the mouse and leans a little into the turn (`PlaneViewLean`: 19 degrees to the side of a
  held roll, 35 % of the bank in a turn, 25 degrees at most); it never goes round with the plane. It goes over the top (`OverTheTopLook` in
  CameraModule): pull the mouse on and the plane flies a loop, upside down with the view (`PlaneFlight` carries its up along
  with the nose). A view pulled over half a turn ahead does not turn the plane back (`PlaneLoopLead`). Half a loop leaves
  both upside down; nothing rights them but the mouse.
- **Getting in** (3.25 s, `Boarding` in the configuration, `PlaneBoardingMotion`): the controls go off with the key (back after
  1.5 s if the server refuses). The plane always comes from below along the camera's direction (`PlanePassage`): right under a
  floating player; with a floor under them it climbs out ahead, at the nearest free place. No nearer than `Climb Nearest` 15 m
  (was 6): the tail reaches 10 m back from the plane's middle and went through the player at 6 to 12 m. The player keeps their pose and
  turn until the rope pulls (the figure begins with the body's own hips, `RotationWithHips`); then they fly stretched along it,
  swing the feet forward, land on the plane's back at the edge of the cabin (`StandPoint`), stand there for 0.5 s and hop in.
  The view stays still on the key: the capsule takes over the shift the flying eye had (`RagdollEyeSteadier.Shift`; without it the
  camera jumped up by 0.9 m in space) and loses it during the pull; a walking player slides to a stop over 0.12 s.
  Every clip eases out of the pose last shown (`PlanePilotFigure.KeepShown`): the animator writes over the bones before each step, so
  a blend that read them back began in the wrong pose and snapped.
  The figure takes over all of the body it replaces: the turns and the places of the bones (the physical head sits up to 0.15 m off
  the model's neck) and how fast they turn (`ShownBodyMotion`, `BoneTurn`), so nothing jumps or freezes on the key. On the rope it
  turns after the rope from where it is turned now; a blend from the start turned it by 54-86 degrees in one frame.
  At the take-off `PlaneTakeOffEase` hides the frame or two in which the interpolated body stands still.
  The camera stays with the player until the hop. On its way in the plane goes through things.
- **Jumping out** (2.05 s, `PlaneJumpMotion`): the whole clip, which holds a rail and climbs over it, is played on the plane:
  `Climb Out Offset` puts the clip's rail on the edge of the cabin (measured: the hands are 0.4 m left of and 0.22 m above the
  hips). A change of the plane's size or `Seat` needs a new offset. The player leaves the plane only at 1.5 s, past its side, and
  loses its speed over 0.8 s. Something in the way ends the jump early, but only then: before that the player goes
  through things (the plane does not, see "What it flies into"). The body wakes in the figure's last pose (`AnimatedPoseSampler.TakeOver`), but from a standstill: for 0.3 s the
  figure stays in sight and eases into it (`PlaneBodyReturn`), and the view flies on with it (`RagdollEyeSteadier.GlideOn`).
- The camera only moves over on the exit and does not turn: the player's own look follows the plane's view
  (`CameraLookDriver`), and `ShipCamera` blends with `IgnoreTarget`; without it Cinemachine turned the view by 50 degrees and back.
- The cabin's canopy (`EZ_Canopy`) is off: the hero's head does not fit under it.
- On leaving, the player keeps `Exit Speed Share` of its speed.
- A death, a faint or a move of the player by the server (respawn, map change) ends the ride.
- A player who joins gets `PlaneRide` and sees the plane jump to its pilot's next pose. A ride is not restored after a reconnect.
- A seated player counts as held, so there is air in the plane.
- **Towing**: the other players' ropes hook the plane anywhere and hold its tail (`RopeHandle` of GrappleModule: a rope reels in to
  10 m at 8 m/s). Any number of them; they do not slow it down. A player stuck behind a rock tears the rope off
  once it stretches 25 m. Once the pilot leaves, the ropes let go and the towed fly on by
  their speed.
## What it flies into
The pilot's peer finds the hits (`PlaneVehicle.Touched`), `PlaneDamage` (on `DummyPlayer`) sorts them by `PlaneHitRule` and tells the
server. Numbers: `Damage` in the configuration (`PlaneDamageSettings`).
- **A small rock** (up to 6 m; an unbreakable rock or prop up to 3.5 m): the plane goes on through it at full speed. The rock breaks
  whole (`DiveAsteroidHealth.ServerDamage`), an unbreakable one is shoved aside. The wing on that side loses 9 of its 100 health a
  metre of the rock (`PlaneWingHealth`, server only; the share that is gone is synced in `PlaneWingLoss` and shown only as smoke: from 35 % on the wing
  smokes, thicker the more it is worn); the pieces do no more damage for 0.3 s.
- **Something big** (a bigger rock or prop, the planet's remains, a platform) flown straight into (12 m/s or more toward the surface):
  hit with the fuselage, the plane blows up and the pilot dies (`DamageType.Crash`); hit with a wing, that wing comes off at
  once. Slower than that the plane scrapes along. Players, items and other planes are only bumped into.
- **A pilot who pressed the leave key in time lives.** From the key on nobody steers the plane, but it stays a physical body
  (`EmptyPlane`, on `DummyPlayer`): the server flies it and sorts its hits by the same rules. Flown straight into something big it blows
  up, having hit nothing it blows up by itself `Fly Away Seconds` (4 s) after the key; its wings fly off. A pilot still climbing
  out then is thrown back with `Blown Off Share` of its speed and lives. The other peers fly their own planes without
  collisions; after a bump they follow the server's poses. A new call blows up the player's last plane if it still flies.
- **Without a wing** (`PlaneWingLoss`, synced for the ride) the plane rolls over to the lost side while its nose pulls up
  (`PlaneSpiral`): a corkscrew nobody steers. The view gets behind the plane and turns with it, the mouse is locked
  (`LocalPlaneView.FixTo`, `PlaneViewHold`), so on the screen the plane is still and the world goes round. The guns still work;
  the rocket went with its wing. It does not last: `Wing Loss Burst Seconds` (6 s) after the first wing came off it blows up by
  itself with three pops as a warning, and a pilot still in it dies (`PlaneWingLoss.BurstTime`, server; once the pilot has pressed the
  leave key the empty plane's own 4 s count). On the jump the plane spins on with the pilot climbing out of it, and the
  camera glides in to the left of the cabin and stays there, fixed to the plane (`PlaneExitShot`; `Exit Shot ...` numbers).
  From the push-off it flies on beside the player and comes level while the plane passes it (`PlaneJumpShot`, 1.2 s, a little
  longer than the jump); then it goes over to the player's own view.
- After an explosion the wings keep the whole speed of the plane and lose only a tenth of it a second (`Burst Speed Share`,
  `Burst Slow Down`); a wing lost in flight slows down faster and falls behind. A wing bounces off what is in its way
  (`PlaneDebrisMotion`).
- **Blowing up** (`PlaneVehicle.ShowBurst`, every peer; numbers: `Burst` in the configuration, `PlaneBurstSettings`): the fuselage comes
  apart into four pieces (`PlaneWreck`, `EmeraldZeroWreck.fbx`, cut in Blender) that fly on with the wings, and the fire (`PlaneBlast`)
  flies on slower among them, with burning shards. For the first 0.35 s all of it runs slowed down (`PlaneBurstPace`): only the
  picture, the game's time is never touched. The explosion itself (`PlaneCrashExplosion`: wave, shake, sound) has no look of its own.
  An empty plane whose time runs out gives three small pops along the fuselage first (`PlanePops`, `PlanePop.prefab`).
- **Shake:** the far view's camera has no noise, so `PlaneViewShake` shows the common screen shake there (roll and jolts, the
  player's shake setting counts). A lost wing shakes its pilot's view (`Wing Loss Shake`).
- A lost wing leaves smoke (`PlaneSmoke`, `GameResources/Prefabs/PlaneSmoke.prefab`, the explosion's blobs): out of the stub on the
  plane until it blows up; what is in the air then thins out by itself. The torn off wing itself does not smoke.
- A torn off piece (`PlaneDebris`, on the wings and on the pieces of the fuselage) is only seen, each peer has its own: it tumbles away weightless and dissolves, gone after 5 s (was 8). It has no
  collider, so it is not one of the ship's overboard items.
- The wings are pieces of their own: `GameResources/Models/EmeraldZeroParts.fbx`, cut in Blender from the pack's model 1.3 m from the
  middle along a torn line; the stubs stay on the fuselage. The torn faces are the second material, `PlaneTorn`.

## How the flight feels
- **Boost:** `Sprint` (Shift) held: 40 -> 60 m/s in 0.7 s, back in 1.1 s, turns at 80 % of the usual rate, no limit; not in
  the corkscrew. The pilot's peer flies it, every peer reads `PlaneFlightSettings.BoostShareAt` from the speed, nothing
  more is sent. The view widens by 18 degrees (was 12; `CameraFieldOfViewModel.VehicleWidening`), stands 4 m farther back and
  shakes all the while (`Boost Shake` 2.2, `PlaneViewShake.Hold`; the player's shake setting counts, the aim is not moved by it).
- **Camera with a weight** (`PlaneViewFollow`, `View Follow` numbers): left behind the plane's changes of course and speed, so
  the plane goes to the side it turns to; off while the view is fixed.
- **No steps in the view:** the flight goes in physics steps (50 a second), the picture does not. What the camera goes by takes
  `PlaneVehicle.ShownVelocity` and `Bank`, which are between the last two steps, not the body's own velocity.
- **The turn has a weight:** the nose's turn goes over to another side at `_turnChangePerSecond` (600 degrees a second per
  second), was at once; the bank starts and ends softly.
- `PlaneFlightLook` on the plane, every peer, from the plane's own rotation (`PlaneTurnRate`): **flaps** (`PlaneFlap`:
  ailerons, elevators, rudder, each on a hinge object; the ailerons are children of their wings and leave with them),
  **wing tip trails** (`PlaneTrail`) from the very tips in hard turns, rolls and a boost. Only for the pilot:
  fine dust hanging in space. **Exhaust flames** in a boost, on every peer. No streaks around the view (the user took them out).
- **Close pass** (`PlaneNearMiss`, the pilot's peer, `Near Miss` numbers): solid things within 7 m of the hull shake the
  view a little and give off dust.
- `EmeraldZeroParts.fbx` is cut from the pack's model. After another cut compare it with the pack's: faces turned inside out
  are not drawn and look like holes, and the colours and normals at the cuts have to be taken from the pack's model.

## Dissolve
The called plane appears and its torn off wings go away through `PlaneDissolve`: holes with a glowing edge (`Dissolve Lit`, `Dissolve.hlsl`,
a copy of the pipeline's Lit like `ViewFadeLit`). Numbers: `Dissolve` in the configuration. It takes 0.5 s from the call, behind
the player's back: the plane comes into their view (about 0.7 s) already whole, only the crew sees it appear. The dissolving materials (`Materials/Dissolve`) are worn only meanwhile; every material
of the plane needs its own there and in the list (`PlaneDissolveTests`): change a material, change its copy too. The colour, the size
of the holes and the width of the edge are on those copies.

## Weapons
- **Machine gun**: `PlayerPlane` gives `PlaneArms` to `WeaponHolderSync` on every peer (`Equip` / `Unequip`), which fires it like any
  weapon. Two guns on the nose shoot in turn (`PlaneGunFeel` moves the minigun's muzzle between them). Catalog entry
  `plane-machine-gun`: 20 shots/s, 15 damage, 400 m, thin tracers (0.07 m). It has no sound: the game has no machine gun event yet.
- **Rockets**: the holder keeps one weapon at a time, so they have their own commands. The pilot's peer launches a copy at once,
  the server the real one; ids have the top bit set, so they never meet `WeaponHolderSync`'s. 160 m/s (the hand launcher's: 28),
  2.5 a second while loaded ones hang there (`PlaneRocketRack.IsLoaded`).
- An explosion only throws rocks, so the server listens to `ServerExploded` for the plane's own preset and damages the rocks whose
  surface is within `Rock Radius` (9 m): the bought damage at the surface, less farther off. Its look is `PlaneRocketBlast`, a smaller copy of the large air explosion without
  the screen-wide flares and with short smoke, so the pilot sees where they fly. No other weapon may use `PlaneRocketExplosion`.
- Shots go at what the crosshair is on (`PlaneCrosshairAim`), at most 25 degrees off the nose (`PlaneAimRule`).

## Data
- `PlaneConfiguration_Default`: the vehicle, the flight, the rockets, the aim, getting in and out, the view, the network.
- `GameResources/Prefabs/EmeraldZeroPlane`: the root is scaled by 1.76, like the hero's model (16 x 21 m; was 9 x 12 until later on 2026-12-27; `ViewAnchor` is scaled back, so the view's numbers stay metres), simple colliders
  (body, stubs, each wing, tail), no LODs. It replaced the first plane (NorthMail) on 2026-12-27.
- `GameResources/Materials`: URP Lit, opaque and glass. `GameResources/Weapons`: the gun, its feel, the rocket, its blast.
- The model and textures are in `Assets/Global/Packages/PLX/EmeraldZero` (the pack's editor installer is left out).

## Tests and limits
- `PlaneFlightTests` (`Features.PlaneModule.Editor.Tests`): the turn and the bank;
  `PlaneApproachTests`: the way in;
  `PlaneDamageTests`: what a hit does, the wings' health, the corkscrew, the view going over to the plane;
  `PlaneSkillTests`: the boost, the time and the cooldown, the hints, the first levels, a place for every rocket;
  `PlaneRollTests`: the spin and the return; `PlaneViewLeanTests`: the view's lean; `PlaneArmsRuleTests`: the aim's limit and the blast's damage by distance.
- Checked in Play mode on the host only: getting in, a 90 degree turn, a crash into a rock, leaving, the gun and the rockets breaking rocks. The skill (2026-12-27, host): not callable before it is bought, buying it at the kiosk (the click sent by code), 20 s of the first level and the jump at the end, the cooldown, six rockets, the boost running down and coming back, the shop tab. Not checked with two players.
- A rejoined player can call the plane at once: the cooldown lives on the player object, not in a per-player model.
