# GrappleModule — the rope on the right mouse button

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The space-dive prototype's rope (2026-12-13). A press of the right mouse button casts a ray from the camera: a hit
hooks the rope there. **In flight the rope holds only while the button is held** (since 2026-12-22: letting go of it
lets go of the rope; before, a click hooked and the rope stayed). **Standing on a rock the button can be let go**: the
player stays and walks, and a new press hooks the next target from there. **The jump key (Space) on the rock pushes off**
along the surface's normal at `Jump Off Speed` 6 m/s and lets go (`PlayerGrapple.TryJumpOff`), also
(since 2026-12-27) while the planted rope holds the player near the standing spot without standing yet (`IsHeldAtRock`: within `Landing
Keep Distance` 2 m; was only standing, 0.6 m and 1.5 m/s: Space fired the backpack and the rope pulled the player back). A body
still coming in is stopped first (`RockPushOff`). The run log has a `rope_jump_pressed` line for every Space with a rope hooked. R no longer does anything
for the rope (2026-12-22, the user found it unintuitive; it let go since 2026-12-20, Q before that).
A shot that hooks nothing, too far or into the empty, throws the rope out and back (`GrappleMiss`). The rope's length is the distance at the
hook, so it only pulls once something moves away: the player and a loose rock are pulled toward each other, the lighter
one moves more. No reel, no sound yet.

## Status
Prototype. Checked on the host in Play mode (DiveScene): a hook on a rock, on the platform, a miss that keeps the
hook, a rock
flung away is held and comes back, a player thrown off the platform is pulled back. **Not checked with two players.**
The hook is not stored in a player model: a player who rejoins starts unhooked. The rope's feel numbers are first
guesses (the spring is underdamped: a rock bounces back on a caught rope).

## Assembly
`Features.GrappleModule` (layer 6; references Mirror, Zenject, `MvpModule`, `UnityEngine.UI`, `InputModule`, `InputModuleRalization`,
`CharacterMovableModule`, `CameraModule`, `BackpackModule`, `UpgradeModule`, `NetworkModelModule`, `WeaponModule.Contracts`, `WeaponModule`,
`EntityStatsModule`,
`ActiveRagdollModule`, `PlayerReplicaModule`, `PlayerLifeModule`, `ShipModule` (since 2026-12-21: the platform's `OverboardArea` for the vault), `DiveModule` (since 2026-12-17: `GrapplePull` stops a hooked rock's idle spin through
`DiveAsteroid.ServerHoldSpin` / `ServerReleaseSpin`)). Installed by `GrappleModuleInstaller` in `GlobalSceneInstaller`: `GrappleRope`, `GrappleDeathRelease`.
- `PlayerGrapple` (NetworkBehaviour on `DummyPlayer`; ref: the movement): the owner asks `CmdHook(target, point)` /
  `CmdRelease`; the rope hooks as far as `Reach`: the player's rope length upgrade (`Reach Upgrade`, 35 / 60 / 90 / 130 m since 2026-12-20, was any distance; a hit past it is a miss, the server allows `Reach Server Slack` 10 m more); no limit on the run's first flight (synced from the server) and in the lobby (the
  aim ray has no length and keeps up to 64 hits for the nearest; `PlayerGrappleInput` also sweeps a sphere of `Aim Assist Radius` and, nearer than the exact hit, takes what it touches closest to the crosshair, at most `Aim Assist Max Degrees` 5° off it) and the server syncs one `GrappleAnchor`
  (with `PullTime`, network time, so every peer reels the same)
  (`SyncVar`: hooked, the target's net id or none, the point in the target's local space or the world, the length), so a
  late joiner sees every rope. `Origin` = the driven body's position + `Origin Height`.
- `PlayerGrappleInput` (on `DummyPlayer`; owner only; it leaves presses alone while something else holds `GrappleButtonClaim`: an aimed ability is called off with this button): listens to the `HandHold` input action (the right mouse button;
  the generated input is not renamed) and the `Jump` action (Space: on a rock, `TryJumpOff`; elsewhere it is the
  movement's and the backpack's); a press is refused while the controls are blocked or the cursor is free. **Every hook takes a
  press of its own** (since 2026-12-20: a held button used to hook whatever the crosshair found once the rock broke, and
  to hop to another rock while drilling; players were carried off to rocks they did not choose). Letting go of the button
  lets go of the rope (`PlayerGrapple.LetGo`, at once on the owner's peer), also of a hook the server has not confirmed
  yet: its release reaches the server after the hook; not while the player stands on the rock it planted on
  (`PlayerGrapple.IsStandingOnRock`), unless this very press hooked something new.
- **The mark on the crosshair (since 2026-12-30, the user's pick of several looks)**: `PlayerGrappleInput` asks `GrappleReachCheck`
  every frame whether a press now would hook something (the rope's own aim, assist and `IsInReach`) and puts it in the local
  `GrappleReachModel`; `UI/GrappleReachMarkView` (`RopeReachMark` in `GameHudWindow`) shows four blue arcs around the
  tool's ring at once (`GrappleReachArcsGraphic`, a mesh); showing and hiding has no animation and the ring stays as it is
  (the user's word, after trying arcs that open and shut); they stay `Arcs Hold Seconds` 0.15 longer, so they do not flicker
  at the rope's end. Only a press that hooks makes them flash bright and jump out 6 px (`GrappleReachModel.OnHooked`); they
  stay until the flash is over. On also while a rope flies them, for the next target. Off: for the rock or crewmate the rope
  is on already, over a floor they stand on (rocks and crewmates still count), and while the drill's weak spot mark is lit.
- `GrappleMiss` (NetworkBehaviour on `DummyPlayer`, its line is the child `GrappleMissLine`; since 2026-12-20): the rope
  flies out to its `Reach` (at most `Miss Max Length` 130 m), hangs, and is sucked back, 0.18 + 0.12 + 0.25 s
  (`GrappleMissMotion`, pure); no new shot meanwhile. The owner sees it at once, the others by an RPC. A rope already
  hooked stays hooked. The ray skips the
  player's own object; its ragdoll limbs (root `Hero`, not under the player object) are kept off by `Aim Mask`
  (everything but `PlayerRagdoll`, `Sky`, `Ignore Raycast`).
- **Hooking a crewmate (since 2026-12-22)**: to reach a player who fainted without air. The awake ragdoll's capsule has
  no colliders, so a player could not be hooked at all. `GrappleCrewmateAim` (owner's peer) sweeps the
  `Crewmate Aim Mask` (the `PlayerRagdoll` layer) along the aim line with the rocks' assist (radius and degrees), nearer
  than the rope's own hit; a limb belongs to the player whose visible body is nearest to it (within `Crewmate Limb Reach`
  2 m), the player's own limbs are skipped. Any living player can be hooked (the user's pick, not only one in trouble).
  The hook is the player itself: on every peer the rope holds that player's `Origin` (the visible body's chest), not the
  player object, which trails a flying body and lies apart from a limp one (`PlayerGrapple.PointOn`); the server checks
  the reach the same way. The rope pulls only the hooking player (another player is a fixed point for `GrapplePull`). The
  server refuses a dead player as a target, and `GrappleDeathRelease` lets go of a rope whose player target died
  (`target_died` in the run log): it would drag its owner to the platform after the body.
- **What a player rides (`RopeHandle`, since 2026-12-27; PlaneModule's plane)**: it is no network object, so a rope that hits it is
  hooked to its rider, and while they ride (`PlayerGrapple.Handle`, set on every peer) it holds the handle's point and reels in
  to its `Tow Length` at its `Reel Speed`. Only the hooking player is pulled. When the ride ends the rope lets go
  (`handle_gone`), or it would jump to the rider's body. Stretched `Tear Stretch` (25 m) past its
  length the rope tears: a player stuck behind a rock was shot out at 100 m/s. Something nobody rides (PlaneModule's yellow plane until 2026-12-30)
  has the handle on its own network object and is its own `Rider` while it can be held (since 2026-12-28); it has a `RopeTop`, so it does not tow (below). The server allows its `Reach Slack` more: it is large and fast.
- `GrapplePull` (on `DummyPlayer`, every physics step on every peer): `GrappleRope.Tension` on the pair's reduced mass,
  times the player's backpack; the rope upgrade no longer pulls harder (since 2026-12-20)
  and the puller's backpack `PullMultiplier` (since 2026-12-15, [BackpackModule](../BackpackModule/AGENTS.md), not sold now);
  the owner's peer pushes the player's driven body (`IMovableBody.AddAcceleration`), the server pushes a loose rigidbody
  target with the whole pull but only `Target Turn Share` (0.8 since 2026-12-17, was 1: a hooked rock spun up) of the
  turn it would get at the hook point, and while hooked the server keeps the rock's spin under (its rigidbody's `maxAngularVelocity`, put back after; a clamp before the step let a body pressed on it spin it at 8°/s) `Target Max Turn
  Degrees Per Second` (2 since 2026-12-17, was 10; bumping into it on arrival still spun it at 20-50°/s) (not a player: its owner simulates it). Anything without a rigidbody is a fixed point. The
  server lets go when the target is gone, when it puts the player somewhere else (a run's start, a respawn: the body's
  `BodyStateChannel.OnPlaced`) and while the player is dead (`GrappleDeathRelease`), since 2026-12-21: a rope kept from
  before dragged the player back.
- `GrappleLine` (on the child `GrappleLine` with a `LineRenderer`, material `GrappleModule/.../GrappleRope`: URP
  Unlit, a blue neon HDR colour (0.2, 1.4, 6) the bloom makes glow, since 2026-12-17 (was the hand hold's yellow);
  refs: the grapple, the drawn chest `Spine2`): the line from the origin to the hook on every peer; its start is
  the drawn (interpolated) chest bone, inside the body however it turns, not the rope's physics origin, whose step-to-step jumps made the
  line shake against the body (2 cm a frame against 0.05, 2026-12-15). The aimed rope no longer turns red-orange
  (removed 2026-12-17 with `Aimed Line Color`).
- **Standing on the rock (since 2026-12-17)**: the right mouse button still held once it hooked a rock (a
  `DiveAsteroid`, after `Plant Hold Seconds`: 0 since 2026-12-22, was 0.2) plants the feet at the hook, however far it
  is: a press flies the player straight there. Letting go of the button before landing lets go of the rope, unless the
  feet are about to land (`PlayerGrapple.IsLandingOnRock`: within `Landing Keep Seconds` 0.3 at the body's speed or
  `Landing Keep Distance` 2 m of the standing spot); then the player lands and stands as if it were held. `PlayerGrappleInput` asks `PlayerGrapple.RequestPlant` with the point and normal in the rock's local
  space; the server puts it in the synced `GrappleAnchor` (`IsPlanted`, `PlantPoint`, `PlantNormal`), so a late joiner
  sees it. The plant's hold flings the body there, faster than the rope's reel; letting go of the button on the
  way lets go of the rope and the plant, once standing it does not (Space jumps off). Hooking anew ends the plant. While planted the rope
  does not pull (`GrapplePull`); `GrapplePlantHold` (owner, each physics step) holds the body at the planted point plus
  `Plant Stand Height` along the normal with a damped spring riding the rock (`GrapplePlantSpring`); `GrapplePlantTilt`
  (every peer, each frame) turns the body's up to the normal by the least turn and back upright after
  (`GrapplePlantTurn`, `Plant Turn Seconds`) into CharacterMovable's `SurfaceStance`, which the ragdoll's pose, the eye
  (`RagdollEyeSteadier`) and the look's facing read, and for the local player into CameraModule's `CameraTiltModel`
  (the look rig turns its level frame with it). The rock is not pushed by the hold.
  `GrapplePlantCollision` (every peer, each frame; since 2026-12-17; refs: the grapple, the ragdoll `RagdollBody`):
  while planted, the player's own colliders and the ragdoll's limbs ignore the rock's colliders (put back after): the
  limbs the hold pressed on the rock kept spinning it at about 9°/s past the 2°/s cap. Since 2026-12-17 the rock turns
  non-solid only once the body is within `Plant Collision Off Distance` (0.6 m) of its standing spot, and stays so
  for the rest of the plant: a plant made from afar used to let the hold pull the body through the rock with no hit.
- **Head first to the rock (since 2026-12-20)**: a planted body used to turn its feet to the rock at once and flew there
  feet first in whatever flight pose it had. Now the pose flies head first like on a click and flips its feet to the rock
  `Plant Landing Turn Seconds` 0.3 before it (`PlayerGrapple.FlightSecondsLeft`); both turns take `Plant Pose Turn Seconds`
  0.1 (the time constant). Only the pose: `GrapplePlantTilt` says it through `SurfaceStance.IsFlyingIn`, the tilt the eye and
  the look read turns to the rock at once as before; `PlayerRagdollBody` shows it.
- **A pose or a somersault on the way to a rock (since 2026-12-26)**: `RockFlightPlan` decides once per hook, from its pull
  time, so every peer decides the same and nothing is sent: either a flight pose and a plain landing (about 40% of the
  flights: `FlightPoseChance` 0.8 times `Pose Instead Of Rock Flip Chance` 0.5) or a somersault at the end (all the others).
  Never both in one flight: tried, they mixed or the somersault had no time left. A flight with less than
  `Rock Flip Min Seconds` 0.5 to go at the hook (about 19 m) has no somersault. It is a hop (since 2026-12-28, was: a flat hit in
  the flight pose; about 40% of the hooks in the run logs): from its start the body tucks in (our own tuck clip, as far as the hop is:
  `FloorLanding.Hop`, `FlipShare`), turns its feet to the rock only while it is tucked (`HopTurn` in PlayerBodyModule; the stance itself
  turns by `Rock Hop Turn Seconds` 0.08), opens up, then the landing clip `Rock Hop Settle Seconds` 0.06 before the touch
  (`RockFlightPlan.HasHop`, `SurfaceStance.IsHopping`); under `Rock Hop Min Seconds` 0.15 nothing plays. Tests: `RockHopTests`. The pose ends
  `Pose End Before Feet Seconds` 0.1 before the feet turn to the rock.
  `RockSomersault` (stepped by `GrapplePlantTilt.FixedUpdate`) starts it `Rock Flip Seconds` 0.9 before the rock and has it
  upright just before the touch, then the landing pose for `Rock Land Seconds` 0.5 or until the first step. It drives
  `SurfaceStance.Landing`, a `FloorLanding` of its own seen in the surface's frame; the movement's `FloorLanding` must not be
  used here, it lets go of the rope. Only the pose, never the flight. `PlayerRagdollBody` turns the body (`FloorFlipTurn`:
  with less than `Rock Flip Min Degrees` 200 to upright it goes over once more, but not faster than
  `Rock Flip Max Degrees Per Second` 660; both in `FloorLandingConfiguration`).
- The time left to a planted rock is worked out from the hold's push (`GrappleRope.FlungSeconds`), since 2026-12-26; it was
  the distance at the reel's speed, which was too short at the start, while the body is still slow. It leaves out the
  braking at the end, so the real time is longer.
- **Walking on the rock (since 2026-12-19)**: once landed (`SurfaceStance.IsStanding`, from `GrapplePlantCollision`) the
  walk keys move the planted point over the rock like over a small planet. `GrappleRockWalk` (on `DummyPlayer`; refs: the
  grapple, the movement, the `PlayerStatEntity`), owner's physics step: the keys' direction along the surface as seen on
  the screen (`RockWalkDirection`, pure), the walk / sprint speed, acceleration and deceleration of the player stats, and
  one step of `RockWalkSurface`: the body's centre slides at `Plant Stand Height` over the rock's convex colliders and the
  feet are the nearest point under it, so round an edge the normal turns smoothly. `GrapplePlantHold` brings the body
  along. The hook moves to the feet once it trails `Walk Rope Step` 1.5 m behind (the line is thrown anew). The owner's
  peer uses its own place at once (`PlayerGrapple.Anchor` gives its walked copy of the anchor), the server gets it every
  `Walk Send Seconds` 0.1 s (`CmdWalk`, the owner's word) and syncs it. Every peer puts the walk into
  `SurfaceStance.Walk` for the animation (a copy measures how the point moves). The view stays
  level (`Walk Turns View` off since 2026-12-19: turning with the player made the user dizzy; on, it turns from the first
  step over `Plant View Turn Seconds`). So a held key keeps going round the rock (`RockWalkFrame`, pure): each key takes its
  direction from the screen as it goes down, then every step follows the surface and the view's turns and is drawn back to
  the screen's direction (`Walk Screen Follow Seconds` 0.15, since 2026-12-28; before, it was read once until all the keys
  were up, and a long walk gathered an error). Only read from the screen every step, W got stuck where the view looks away
  from the surface: there it is not drawn, and past it W keeps going, now against the screen's forward, until pressed anew. The camera goes through
  the rock freely; the rock breaks into dots there (CameraModule's view fade, 2026-12-21). No jump on the rock; the craters in a rock's mesh are not in its convex
  collider, so the feet hang over them.
- **The planet's remains are rocks to stand on too (since 2026-12-26)**: the huge still rocks of `DivePlanetRemains` have no network
  identity, so a rope on one has no target and its anchor's points are in world space; a plant there is the same anchor with
  `IsPlanted`. `RockGround` is what the feet stand on, a rock of the field or a still one, and turns places into its space;
  `StillRockFinder` looks up on every peer, once a hook, which still rock is at the point (`PlayerGrapple.TryGetRock`), so nothing
  more is sent. Flying there, the somersault, the hop off a floor, walking and jumping off are the rocks'. Their colliders are not
  convex, so `RockWalkSurface` takes the nearest place on the triangles (`RockWalkMesh`; the mesh must be readable). They are solid
  only once they have come to rest after the blast. Their shader has no view fade.
- **On top of something that flies (`RopeTop`, since 2026-12-28; it was for the yellow plane, nothing uses it since 2026-12-30)**: a `RopeHandle` with a `Top` does not tow, it is
  a third kind of `RockGround`: wherever it is hit, the rope plants the feet on its top (`PlayerGrappleInput.ShootAtTop`,
  `RopeTop.LandingFor`: from below on the wing, clear of the body; from above where it was hit), always with the somersault. From
  below the flight goes round the wing's nearer edge and comes down on it (`RopeTop.AimAt`), not through it. The walk is the
  rocks', the rope is hooked anew behind the player too, but only over the top's strips (rectangles with a height at their back and front):
  an edge stops the step, the normal is always the top's up, so nobody goes round or falls off. Space jumps off. Places are in the
  top's space (`RockGround.FrameOf`), the network object itself stays put. It is fast, so the body rides its carrier from the
  hook on (`SurfaceStance.Carrier`, set by `GrapplePlantHold`, held by `PlayerRagdollBody`) and speeds are against it; the
  copies follow by the carrier in the packets. Tests: `RopeTopTests`.
- `GrappleAim` is the crosshair's ray (the exact line, or with the aim assist). It refuses whatever stands under a `RopeProof`: a place about jumping (the television's moat).
- **Landing that breaks the rock (since 2026-12-19)**: `GrappleLandingBreak` (NetworkBehaviour on `DummyPlayer`; refs: the
  grapple, the `WeaponHolderSync`): with a weapon whose `Landing Break Speed` is above 0 in the hand (the drill with its impact upgrade),
  the owner's peer watches the flight in to a planted spot; once the body came in at least that fast and is within
  `Landing Touch Distance` 1 m of its spot, or within `Landing Near Distance` 3 m and stopped by the rock
  (`GrappleLandingImpact`, pure), and the trigger is held (the drill is boring; landing without it only lands, and pressing it afterwards only bores), it
  asks the server, which checks the plant, the weapon, the trigger and the distance (`Landing
  Server Distance` 8 m) and breaks the rock (`DiveAsteroidHealth.ServerBreakByLanding`; a rock with veins only opens the nearest one). The speed is the owner's word.
- **Hop off a floor (since 2026-12-20)**: a player standing on a floor (a platform, the planet; not a rock the feet are
  planted on) whose rope is hooked to a rock farther than `Launch Min Distance` 5 m used to be dragged over the floor by
  the rope: gravity, the walk's brake and the hover held the body down. Now `GrappleLaunch` (on `DummyPlayer`, the owner's
  peer, each physics step) hops it off (`GrappleHop`, pure: `Launch Hop Height` 2.4 m, braked by `Launch Hop Braking`
  16 m/s², so 0.55 s to the top; the rope reels and pulls, and a plant flings, only from `Launch Pull Lead Seconds` 0.15
  before it: the anchor's `PullTime`) and keeps it launched (`CharacterMovableBase.IsLaunched`: weightless, no walk, no brake, no support) until the
  drift takes it, the rope lets go or the rock is nearer than that distance. Copies get it as `BodyStateFlags.Launched`.
- **Hop off a rock (2026-12-28, feel not judged)**: a player standing on a rock who hooks another one farther than `Launch Min Distance`
  hops off along the surface's normal first (`RockHopOff`, `Rock Hop Off Height`, now 0 = off while it is judged; at 2.4 m the rope pulls 0.4 s after the hook,
  `GrappleHopKind.Rock`), with the jump start and the rock's tilt kept meanwhile (`SurfaceStance.IsPushingOff`, every peer from the anchor).
  Not over the same rock and not off a flying top.
- **Slower hop to a near rock (2026-12-28, feel not judged)**: a flight planned as a hop (`PlayerGrapple.IsHopping`) goes at an even speed
  over `Rock Hop Seconds` 0.5 (0.65 was too slow; before, the fling, 0.15-0.5 s; `RockHopFlight`), a body already faster keeps its speed; letting go of the
  button on the way keeps the rope. On the landing (of every flight to a rock, not on a flying top; a flight
  with a pose has the landing clip too since then) the hips go down with the knees and up again (`RockLandingDip`, `Rock Land Dip` 0.5 m,
  `Rock Land Dip Seconds` 0.55): the hold kept them at one height, so the clip's crouch only lifted the feet.
- `GrappleFloorLanding` (on `DummyPlayer`, since 2026-12-20): a player flying in to a platform used to be dragged over its
  floor by the rope, which stayed hooked. Now a rope on still ground lets go on the owner's peer as soon as the movement's
  `FloorLanding` starts (`PlayerGrapple.LetGo`: at once, without waiting for the server), and while the player flies to a
  hook on a floor the rope pulls to a standing height over it. A rope on something that moves (a rock, a player) turns the
  floor landing off.
- **Vault onto a platform from below (since 2026-12-21, `Scripts/Vault`)**: a player under or beside a platform who hooks
  it anywhere, or with no rope pushes against it with the move keys (`VaultPush`, within `Vault Push Distance` 1.5 m), used
  to be pressed into its rocks. Now `GrappleVault` (on `DummyPlayer`, works on the owner's peer; the others follow its
  packets) looks ten times a second, not only at the hook, so a player who gets under the platform later is caught too:
  adrift, not over the floor, hips no higher than `Vault Max Start Height` 4 m over it, the platform an `OverboardArea`.
  `VaultEdgeFinder` looks in 24 directions for the edge that is reached soonest and has free floor behind it (at least 3 m,
  more is better: the shop's side loses), `VaultPath` (pure) is the way: straight out from under the platform if needed,
  up `Vault Edge Clearance` 2.2 m outside the edge, over the crest, down to the floor, and the speed each place of it
  allows (`Vault Turn Acceleration` in the turns, `Vault Braking` down to `Vault Crest Speed` 13 m/s). It is not flown to the
  crest: as soon as a jump from the body's own speed clears the edge and hits nothing (`VaultThrow`: only from outside the edge, never from under the platform), the body is let go
  into it (`FloorLanding.Throw`, a `FloorThrow` arc with an even acceleration) and the somersault takes the whole arc, to
  a touch at about `Vault Landing Speed` 9 m/s: braking to the crest first and turning over there looked like hanging. Own speed: the reel's, or `Vault Push Speed` 16 m/s with the keys.
  `GrapplePull` and `GrappleLaunch` keep out meanwhile. Until the jump `FloorLanding.IsClimbing` keeps the floor landing
  off, then the landing takes the body and the rope lets go as after any flight in. Stuck for 0.7 s, it ends and the next
  look may find another way. Letting go of the button lets go halfway. Behind the shop there is little floor: the landed body bumps into the van.
- `GrappleFlightDance` (on `DummyPlayer`, every peer): while the rope is hooked to a rock, tells PlayerAnimationModule how
  long the flight to it still takes (`GrappleRope.FlightSeconds`: the distance at the reel's speed, or at the body's own
  when that is higher), so a long flight shows a flight pose from its start, and sets `FlightSeed` from the hook's
  `PullTime`, which picks the random pose; 0 seconds with no rock hooked.
- **Reel-in (since 2026-12-16)**: a rope hooked within `Reeled Length` keeps the hook distance as its length (pulls only
  once something moves away, as before); one hooked farther reels in at `Reel Speed` down to `Reeled Length`
  (`GrappleRope.LengthAfter`). A longer rope is a faster one (since 2026-12-20): it reels in its whole `Reach` within
  `Longest Reel Seconds` 1.8 (25 / 33 / 50 / 72 m/s), and a flight in to a planted spot brakes later and harder by as
  much (`GrapplePlantHold.FlightPace`), landing at the same speed. The stretched rope pulls both ends by the pair's reduced mass as before: the player flies
  to a heavy rock, a light rock flies to the player. The rope's damping reads how fast it stretches from the hook
  point's own move against the whole body's speed along the rope (since 2026-12-19; before, from the change of the
  distance to the rope's origin on the hips, whose sway with every limb shook the damping).
- `GrappleConfiguration` (Addressables `GrappleConfiguration_Default`, bound in `ConfigurationInstaller`): `Plant Stand Height` 1.2 m (0.8 → 1.2 on 2026-12-19: a standing player shows the standing pose, not the flying one, and its straight legs sank 0.3 m into the rock), `Plant Stiffness` 80, `Plant Damping` 14, `Plant Max
  Acceleration` 150, `Plant Turn Seconds` 0.25, `Plant Turns View` off (since 2026-12-17: the view stays level, only the body turns; on, it turns with the body), `Plant View Turn Seconds` 0.6 (the view's own eased turn, `GrapplePlantTurn.EasedStep`, since 2026-12-17: the body's 0.25 s turn on the view sickened), `Reeled
  Length` 3 m, `Reel Speed` 25 m/s (10 → 25 on 2026-12-16), `Plant Approach Braking` 20 m/s², `Plant Approach End
  Speed` 30 m/s (the slowest the brake lets the approach get; set by the user, was 1), `Plant Max Brake` 400 m/s² (since 2026-12-17: a body flying in to its standing spot, a drill plant made
  from afar while the reel flings it, comes in no faster than `GrapplePlantSpring.StopSpeed` and stops at the spot
  instead of passing through the rock; `GrapplePlantSpring.Brake` on top of the hold in `GrapplePlantHold`). While
  the body still flies in (until it stops closing in or is within 0.1 m of its spot) the hold damps only its sideways
  speed (`GrapplePlantSpring.Landing`): the full damping slowed every drill plant to a soft touch whatever the end
  speed. The rock stays solid until the body is within `Plant Collision Off Distance` and moves slower than `Plant
  Collision Off Speed` 1.5 m/s against it, so the ragdoll hits the rock first (since 2026-12-17), `Aim Mask`, `Aim Assist Radius` 0.8 m (since 2026-12-17: the hook also takes something nearer just off the aim line, a sphere sweep, so small rocks are easier to hook), `Origin Height` 0.3 m, `Min Length` 1.5 m, `Stiffness` 40, `Damping` 8,
  `Max Acceleration` 150 (60 → 150 on 2026-12-16: a far hook pulls harder; a close one is far below the cap) (all on the reduced mass).

`GrappleRockBreakReaction` (on `DummyPlayer`, owner's peer; since 2026-12-17; refs: the grapple, the
`PlayerAnimationDriver`): a dive rock bursting within `Break Reach Per Meter` × its size pushes the body away from it
(`Break Recoil Speed`, a velocity change on all limbs), kicks the view away from it (`ICameraKickService`: up when it is
in front, away from its side, a little roll) and, when the player's own drill bit near it in the last 0.3 s, holds the
body's pose for `Break Hit Stop Seconds` (`PlayerAnimationDriver.HoldPose`). All of it fades with the distance
(smoothstep) and scales with the rock's size over `Break Reference Size` (0.5 to 2 times). Checked on the host: a
Medium rock 1.5 m off its surface pushed the body to about 4.4 m/s away, then the drift's damping slowed it.

The drawn rope (`GrappleLine`, since 2026-12-17; each peer on its own, nothing synced): `Line Points` 16 points,
bent by `GrappleLineShape` (a parabola sag plus a sine shake). `GrappleLineMotion` flies the rope out to a new hook
over `Line Fly Seconds` 0.18 (was 0.12), loose (a sag of `Line Throw Sag Share` 0.15 of the gap, at most `Line Throw Max Sag`
4 m, that pulls taut over `Line Throw Settle Seconds` 0.5 after the hook), and shakes it once the hook bites (`Line
Hook Wave` 0.25 m); with the feet planted the rope is drawn taut; while the rope is longer
than the gap it sags like a hanging rope (`Line Sag Share` 1, at most `Line Max Sag` 3 m, swaying `Line Sway Degrees`
15° at `Line Sway Speed` 0.6), and a sag of at least `Line Snap Min Sag` 0.2 m that pulls taut shakes it
(`Line Snap Wave Per Sag` 0.5, at most 0.5 m; shakes die over `Line Wave Seconds` 0.3 at `Line Wave Frequency` 9 with
`Line Wave Bends` 3) and kicks the owner's view (`Line Snap Kick Degrees` 0.8 over 0.2 s).

The hand-hold prototype's input (`PlayerHandHoldInput`) is disabled on `DummyPlayer` since then: the button is the rope's.

## Known problem: the body passes through rocks (open, 2026-12-17)
Flung fast at a rock (on the reel, or a plant made from afar), the player's body sometimes passes into or through it
with no hit, which loses the funny bump. Tried, not enough on its own:
- the player's capsule and all 16 ragdoll limbs switched to `ContinuousSpeculative` collisions (were `Continuous`,
  which catches only static colliders, and `Discrete`; rocks are dynamic, `ContinuousDynamic`, convex mesh colliders);
  `RagdollBodyBaker` bakes limbs that way too;
- the planted rock turns non-solid only within `Plant Collision Off Distance` of the standing spot (see
  `GrapplePlantCollision` above).

What a temporary probe logged (every physics step, each limb's path against rock colliders):
- a limb ending a step inside a rock it was not ignoring: a forearm at 10 m/s in a Medium rock moving 4.3 m/s, so
  speculative contacts alone do not stop fast limbs against moving rocks;
- a leg crossing a planted rock's surface at 20 m/s with the ignore already on: the body was still flying when it got
  near the standing spot;
- a foot inside the hooked rock with the ignore still on after the plant had ended (`planted False, pairIgnore True`):
  the ignore may outlive the plant in some path.
Next ideas: a smaller physics step or more solver iterations in the dive, a speed cap near rocks, a sweep test of the
body on the reel, and checking how the ignore is put back when the plant ends.

## Tests
`Features.GrappleModule.Editor.Tests`: `VaultPathTests` (over the crest to the end, never back, its speed can always be braked), `GrappleLineMotionTests` (the first throw's points are finite: they were NaN until 2026-12-19, which logged bursts of "Invalid AABB" / `IsFinite` errors), `GrappleMissMotionTests` (out, hangs, back), `GrappleRopeTests` (slack rope, the stretch pull, no push while shortening, the
cap, a close hook keeps its length, a far one reels in at the speed and stops at the reeled length, the minimum length,
`RockWalkTests` (the keys on a floor, a wall and under a rock, a direction wherever the view looks, all the way round a
cube with no jump of the normal, a held key going round under a level view, turning with the view, and staying on the screen's direction on a long walk; a key pressed while another is held), `GrapplePlantTests` (the hold's spring, damping on the rock's speed and cap; the turn to a side and an under normal and back), reduced mass of a fixed point and of equal masses).
