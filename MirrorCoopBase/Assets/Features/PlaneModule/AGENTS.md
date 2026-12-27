# PlaneModule

The player's plane, a prototype since 2026-12-27: **C** (`Ability3`, which no bought ability takes yet) puts the player
straight into a plane, **C** or **Q** (`Release`) lets them out; in it the **left mouse button** (`Fire`) is the machine gun and
the **right one** (`HandHold`), held, the rockets. No approach or boarding animation, price, cooldown, HUD
tile, hint or tutorial step yet.

## How it works
| Part | What it does |
|---|---|
| `LocalPlaneInput` | the keys; ignored while the controls or actions are blocked, seated or knocked down |
| `PlayerPlane` | the network path, on `DummyPlayer`: `CmdBoard` / `CmdLeave`, the synced `PlaneRide`, the pose stream |
| `PlaneSeat` | holds the body at the plane's seat and hides it, so the cabin is seen empty |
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
- Called on a floor, the plane appears `Lift From Floor` higher. On leaving, the player keeps `Exit Speed Share` of its speed.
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
- `GameResources/Prefabs/EmeraldZeroPlane`: the model at its own size (9 x 12 m, its cabin fits the hero), simple colliders
  (body, wing, tail), no LODs. It replaced the first plane (NorthMail) on 2026-12-27.
- `GameResources/Materials`: URP Lit, opaque and glass. `GameResources/Weapons`: the gun, its feel, the rocket, its blast.
- The model and textures are in `Assets/Global/Packages/PLX/EmeraldZero` (the pack's editor installer is left out).

## Tests and limits
- `PlaneFlightTests` (`Features.PlaneModule.Editor.Tests`): the turn and the bank;
  `PlaneRollTests`: the spin and the return; `PlaneViewLeanTests`: the view's lean; `PlaneArmsRuleTests`: the aim's limit and the blast's damage by distance.
- Checked in Play mode on the host only: getting in, a 90 degree turn, a crash into a rock, leaving, the gun and the rockets breaking rocks. Not checked with two players.
