# PlaneModule

The player's plane, a prototype since 2026-12-27: **C** (`Ability3`, which no bought ability takes yet) calls a plane
that flies up from behind and pulls the player in by a rope, **C** or **Q** (`Release`) lets them jump out; in it the **left mouse button** (`Fire`) is the machine gun and
the **right one** (`HandHold`), held, the rockets. No price, cooldown, HUD
tile, hint or tutorial step yet.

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
  floating player; with a floor under them it climbs out ahead, at the nearest free place. The player keeps their pose and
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
  loses its speed over 0.8 s. Something in the way ends the jump early, but only then: before that the plane and the player go
  through things. The body wakes in the figure's last pose (`AnimatedPoseSampler.TakeOver`), but from a standstill: for 0.3 s the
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
- A plane that hits a rock stops against it and flies on once turned away; there is no damage.

## Weapons
- **Machine gun**: `PlayerPlane` gives `PlaneArms` to `WeaponHolderSync` on every peer (`Equip` / `Unequip`), which fires it like any
  weapon. Two guns on the nose shoot in turn (`PlaneGunFeel` moves the minigun's muzzle between them). Catalog entry
  `plane-machine-gun`: 20 shots/s, 15 damage, 400 m, thin tracers (0.07 m). It has no sound: the game has no machine gun event yet.
- **Rockets**: the holder keeps one weapon at a time, so they have their own commands. The pilot's peer launches a copy at once,
  the server the real one; ids have the top bit set, so they never meet `WeaponHolderSync`'s. 160 m/s (the hand launcher's: 28),
  2.5 a second.
- An explosion only throws rocks, so the server listens to `ServerExploded` for the plane's own preset and damages the rocks whose
  surface is within `Rock Radius` (9 m): 600 at the surface, less farther off. Its look is `PlaneRocketBlast`, a smaller copy of the large air explosion without
  the screen-wide flares and with short smoke, so the pilot sees where they fly. No other weapon may use `PlaneRocketExplosion`.
- Shots go at what the crosshair is on (`PlaneCrosshairAim`), at most 25 degrees off the nose (`PlaneAimRule`).

## Data
- `PlaneConfiguration_Default`: the vehicle, the flight, the rockets, the aim, getting in and out, the view, the network.
- `GameResources/Prefabs/EmeraldZeroPlane`: the root is scaled by 1.76, like the hero's model (16 x 21 m; was 9 x 12 until later on 2026-12-27; `ViewAnchor` is scaled back, so the view's numbers stay metres), simple colliders
  (body, wing, tail), no LODs. It replaced the first plane (NorthMail) on 2026-12-27.
- `GameResources/Materials`: URP Lit, opaque and glass. `GameResources/Weapons`: the gun, its feel, the rocket, its blast.
- The model and textures are in `Assets/Global/Packages/PLX/EmeraldZero` (the pack's editor installer is left out).

## Tests and limits
- `PlaneFlightTests` (`Features.PlaneModule.Editor.Tests`): the turn and the bank;
  `PlaneApproachTests`: the way in;
  `PlaneRollTests`: the spin and the return; `PlaneViewLeanTests`: the view's lean; `PlaneArmsRuleTests`: the aim's limit and the blast's damage by distance.
- Checked in Play mode on the host only: getting in, a 90 degree turn, a crash into a rock, leaving, the gun and the rockets breaking rocks. Not checked with two players.
