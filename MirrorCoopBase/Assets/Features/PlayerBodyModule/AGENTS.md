# PlayerBodyModule — the body the player walks with

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The player's movement (`CharacterMovableBase`) pushes an `IMovableBody`. For the player's own body this module makes
it the active ragdoll ([ActiveRagdollModule](../ActiveRagdollModule/AGENTS.md)) instead of the capsule, so the same
walking, sprint, jump, stats and input drive a physical body.

## Status
Being built on `demo/active-ragdoll`. The owner's player always walks with the ragdoll, and every peer that simulates
a copy of it from its packets (PlayerReplicaModule, new sync mode) runs that copy as a ragdoll too. Known limits: a
copy's snaps and pulls are not hidden (the model no longer sits under `ReplicaVisual`); in the old sync mode copies
stay capsules; the feel numbers are not tuned. The animator and its parameters are
[PlayerAnimationModule](../PlayerAnimationModule/AGENTS.md)'s.

## Assembly
`Features.PlayerBodyModule` (layer 5; references Mirror, Zenject, `CharacterMovableModule`, `ActiveRagdollModule`,
`FloatingControllerModule`, `CameraModule`, `PlayerReplicaModule`, `PlayerAnimationModule`, `GameCoreModule.Contracts`,
`Unity.Animation.Rigging`, `AttackModule`, `AttackModule.Contracts`, `GrabModule`, `TargetModule`, `InputModule`,
`InputModuleRalization`, `ExplosionModule.Contracts`, `WeaponModule.Contracts`, `TentacleModule.Contracts`). No installer: nothing is bound. Editor code in `Features.PlayerBodyModule.Editor`; tests in
`Features.PlayerBodyModule.Editor.Tests` (`PlayerAttackPressRuleTests`: a free press counts, an item in the hand, a
seat, a control block, a free cursor or a running attack refuse it; `HitPushRuleTests`: a fast limb scaled, a slow
one raised to the minimum along its motion, a still one toward the head).
- `PlayerBodyFlash` (on `DummyPlayer`; `IBodyFlash` in CharacterMovableModule): lights the whole model up for a moment in
  an HDR colour, like an emission. The hero's skin shader has no emission colour, so each skin is drawn once more over
  itself with the additive `BodyFlash` shader; the model's materials and tints stay as they are. A hidden body does not
  flash. Used by DiveModule's crystals.
- `PlayerRagdollBody` (on `DummyPlayer`, execution order −190: after the carriers take their step pose, before what
  reads the body): wakes the ragdoll while the player is owned here or its `BodyCopyDriver` simulates it as a copy,
  and it is not suspended; keeps it asleep otherwise (`IsAwake`, read by HandHoldModule's joint).
  - Asleep: the ragdoll's components are off, its limbs kinematic without collisions, its animator off, the model
    sits in the capsule.
  - Awake: the model leaves the capsule (a scene root, since physical limbs cannot live inside a moving rigidbody)
    with the capsule's velocity and moves to the persistent scene (`SceneNames.Global`; `DontDestroyOnLoad` if it is
    not loaded). The ragdoll hands walking, falling and jumping to the movement (`UsesPlainGravityInAir`, no
    horizontal or air drag). The capsule turns kinematic, loses its hover and every collider of its own
    (`CapsuleColliders`, kept off each step: a revive turns them on again, and a capsule following the ragdoll with
    colliders shoves it away) and follows the root limb each physics step, where the
    carrier takes the limb in that same step (the ragdoll is carried by its velocity and gets there only in the
    physics step, so a capsule put where the limb was trailed it, and the camera with it, by 31 cm at 16 m/s and
    126 cm at 64 m/s); a capsule found over 1 cm from where it
    was put was moved by someone else (a server placement or world shift through `BodyStateChannel`, a spawn), and
    the ragdoll is moved by the same offset and stopped. That check starts over when a hold ends, so a world
    shift while held or in the same frame as the release (a landing) moves the ragdoll at once
    (`BodyStateChannel.OnShifted`); without it the player stayed behind in the old place and fell.
  - Held (`CharacterMovableBase.IsHeld`: a seat or a ride places the capsule): the capsule leads. When the hold
    starts, the ragdoll is put on the capsule's spot once, horizontally, and up to it if it is below it (the seat
    places the capsule once a frame on the carrier as drawn, `ICarrier.DrawnPosition` / `DrawnRotation`, so the spot
    is read in the drawn pose and put in the step's `PoseBefore`), at rest on what the seat stands on. The seat names
    that carrier (`CharacterMovableBase.SetHeld(true, carrier)`: the ship for a ship seat, a carrier among a
    telescope's parents, none on still ground), and the ragdoll rides it for the whole hold whatever it stands on
    (`RagdollCarrierRide.HoldOn`; a copy still rides what its owner's packets name). Then it stands there, carried
    like anyone standing on the deck, at its own height (no sitting; a seated body may stand above the spot, which is
    left alone), and a soft damped spring in the carrier's plane pulls it back so it never drifts off (profile
    `Stand`: `Held Spot Spring` 4, `Held Spot Damping` 4, `Held Spot Tolerance` 0.05 m; speed relative to the
    carrier). With nothing to stand on (a seat over a gap, a telescope's trigger collider) a body sunk more than `Held
    Floor Tolerance` (0.15 m) below the spot is held up like on a floor: gravity cancelled plus `Held Floor Spring` 40
    and `Held Floor Damping` 10. Farther than `Held Spot Snap Distance` (1 m) off or below the spot it is put back at
    once. Before 2026-12-04 a seated body that was not on the deck when it sat down (back from a drift, knocked
    down) lost the ship and fell for minutes under a working helm, and the player died the moment they stood up. It
    does not walk while held, the walk animation stays idle, and no carrier turn is added to the camera (the held
    capsule already turns the view).
  - Each frame: the sampled animation is turned to the shown look and, while the player drifts overboard, smoothly
    tilted to fly head first (`AnimatedPoseSampler.Tilt`, `CharacterDriftHeadFirstTurn`), coming down on a floor turned feet
    down, over in a somersault or leaping to a near rock (`HopTurn`: chest along the way, `FloorLanding.HopDirection`, off the back leg, then feet onto the surface, the front one first), facing where it flies (the movement's `FloorLanding`); the local player's camera
    turns with the carrier the ragdoll rides (`CameraCarryTurnModel`). The animator's parameters are set by
    `PlayerAnimationDriver` (PlayerAnimationModule). While a landed body slides or runs its speed out, its limbs have no
    friction (`SlipperyLimbs`): lying on the floor they gripped it and stopped the slide at once.
    A dive off a platform (`PlatformDive`) is turned by its clip the same way; then the head first turn goes on. Through it the body faces the way it jumped, not the look (`DiveFacing`, since 2026-12-26; turned with the look, the lying body swung round), and after it turns to the look at most 200 degrees per second. So is a body whose flight pose is changing (`AnimatedPoseSampler.IsSmoothing`).
    Through a somersault the whole body is turned with its pose (`AnimatedPoseFollower.TurnsWhole`, `RagdollWholeTurn`,
    since 2026-12-26): the springs alone turn it at 17 rad/s at most, so in a short one (0.5 s) it was up to 113 degrees
    behind and landed lying flat.
  - `SetSuspended` (from `PlayerLifeBody` for a dead player): falls asleep at once and hides the model's renderers.
  - `TryGoLimp` (same caller: a fainted player, or a dead one who comes back by themselves): limp in sight; `GetUp` lets a fainted one
    come to on the spot, `GetUpAnew` puts a revived one straight on its feet by one sleep and wake.
  - A turned-off player object turns its detached ragdoll off too; destroyed while awake, it destroys it. A ragdoll
    lost under a live player hands the walking back to the capsule.
- The slap aims at a head through PlayerAnimationModule's `LimbReach` (on the ragdoll's root), whose `RightHand` chain
  is the rig `SlapRig` on the humanoid in `DummyPlayer` (a `RigBuilder`, kept off; the ragdoll's `AnimatedPoseSampler`
  builds and evaluates it right after the animator) with `SlapArmReach` (`TwoBoneIKConstraint`: right arm → forearm →
  hand, position only) and its target `SlapReachTarget` on the `DummyPlayer` root (not under the model, which the
  sampler turns while sampling).
- The slap is AttackModule's `Attacker` on `DummyPlayer` with `SlapAttack`, `TargetAttackAim` (origin
  `SlapHeadCenter`, facing the movement's `RotatablePart`, which turns to the shown look on every peer) and
  `AttackHitDetector` (the `RightHand` limb). The player is a target too: TargetModule's `Target` on `DummyPlayer`
  (`Hittable`, aim point `SlapHeadCenter`, an empty point on the head bone in the middle of the head, 0.14 local up
  from the bone: the head limb's own pivot is down at the neck, and slaps aimed there hit the neck; part: the `Head`
  limb's rigidbody; only while simulated). The player's own parts of it:
  - `PlayerAttackPresses` (`IAttackPresses`; refs: the movement, `BodyCopyDriver`, `GrabController`, the `Attacker`):
    on the owner's peer the fire button, counted only when `PlayerAttackPressRule` allows it (an empty hand: an item
    in the hand takes the fire button, a pistol fires and nothing slaps; not seated; the controls not blocked; the
    cursor not free; no attack running), so a refused press never reaches the copies; on another peer the owner's
    count in the packet the copy shows, while the copy is simulated.
  - `PlayerHitPush` (refs: its `Target`, the movement, the `Head` and `Spine2` limbs): the reaction to a hit on its
    target, on the peer where the hit landed: the head limb gets a velocity change at the aim point
    (`AddForceAtPosition`, so the head also tips away) and the chest `Chest Share` 0.6 of it (a seated player too, since
    2026-11-26; not while asleep): the head jerks, the upper body bends at the hips and the joints bring it back. The head's velocity
    change is the hitting limb's velocity x `Limb Speed Scale` 6, at least `Min Head Speed` 14 m/s, at most
    `Max Head Speed` 40 m/s (`HitPushRule.HeadVelocity`). The slapped player's owner pushes its real body and the
    others follow its packets; a peer where the hand misses shows no push.
  History (2026-11-26): `PlayerSlapAim` did the aim and the reach from `PlayerAnimationDriver.Slapped`, and the
  press count was `IMovementControls.SlapCount` from `CharacterInputBuffer`; the reach went from 0 at the start to 1
  by 0.3, held to 0.45, which pulled the arm straight to the head and lost the wind-up. Then `PlayerAttackAim` and
  `PlayerSlapHit` aimed at and hit the players' heads over `BodyStateChannelRegistry`, until the TargetModule. First
  the slapper's owner alone detected the hit and sent it by a command and a `ClientRpc` to every peer, which pushed
  the head when the message came, out of step with the slapping copy's hand there; the hit radius was 0.25, then
  0.4 m, which a colliding hand could never reach (the player is scaled 1.76: the head capsule is 0.39 m round and
  the hand 0.09 m, so a touching hand stays about 0.48 m from the centre), so no slap ever hit; the hand aimed at the
  head limb's pivot at the neck and eased to a stop there; strength went scale 1 / 2.5 / 4 -> 6, minimum none / 6 /
  9 -> 14, max 10 / 20 / 30 -> 40 m/s, head only -> head and chest (the head alone, 25 of the body's 305 kg, only
  swayed the body: its push spreads over the whole mass).
- `PlayerExplosionReaction` (on `DummyPlayer`; refs: the ragdoll, its `RagdollKnockdown`, the movement): an
  ExplosionModule receiver (parts: every limb and the capsule). On every peer that simulates this ragdoll it gives every
  limb the wave's velocity change at the limb (away from the centre, tipped up) and, when the hit knocks down, calls
  `RagdollKnockdown.KnockDown`; while knocked down the movement is `SetKnockedDown` and neither walks nor jumps. A hit on
  a held (seated) player waits up to `Held Wait Seconds` (1 s) for the seat to let go (ShipModule's
  `ShipRiderExplosionEject` stands them up on the server). A sleeping ragdoll is not thrown. The baker adds
  `RagdollKnockdown` to the ragdoll and wires this component.
- Standing on a rock's side (2026-12-17, CharacterMovable's `SurfaceStance`, set by GrappleModule's `GrapplePlantTilt`):
  the pose shows the stance's tilt instead of the head-first turn (`CharacterDriftHeadFirstTurn.Hold`, so flying on
  starts from it), and `RagdollEyeSteadier` turns the eye's rest place with the tilt round the hips (round the capsule
  it ended up a metre past the head) and does not steady it.
- `EyeGlide` (used by `RagdollEyeSteadier`: `GlideOn`, `ShiftGlide`, `StopGlide`): the eye flies on at a given speed and eases
  onto its place, for a body that wakes from a standstill (the jump out of the plane, PlaneModule).
- `RagdollEyeSteadier` (on `DummyPlayer`; refs: the camera eye, `PlayerRagdollBody`, the ragdoll, its ground sensor,
  the movement): keeps the camera eye steady while the ragdoll leads. The capsule follows the root limb, which sways
  and bounces when the limbs move hard (a hammer blow sent the hips 13 cm and 2.5 m/s, the view with them). The eye's
  level place is the limbs' drawn centre of mass plus its slowly followed offset from it (kept in the frame of the
  shown look since 2026-12-19, was the hips' heading: flat in a head-first flight the hips look down and that heading
  flipped with every roll, so the view hopped sideways on a strafe; not checked in Play mode yet); its height is smoothed while
  the body stands and follows the body in the air and for a moment after landing (the landing sag stays); heights are
  kept in the frame of the carrier stood on. Held, knocked down or asleep: no correction (blended out). Measured
  2026-12-14 on a hammer blow: view 13 cm / 2.5 m/s → 5 cm / 0.6 m/s; a jump and a sideways push followed without lag.
  Walking, steps and the ship deck not checked in Play mode yet. Numbers are serialized fields on the component.
  A weightless body (drifting, since 2026-12-19) carries its eye `Flight Eye Height` 0.6 m over the limbs' drawn centre
  of mass, followed on a leash (`EyeLeash`, pure: `Flight Follow Per Second` 5, `Flight Leash` 0.1 m), blended in and
  out over the blend time; it does not look at the capsule, which trails the body by a physics step, nor at how the
  body lies. It stays through a knockdown of the weightless body (before, the eye hopped to the capsule when the
  body went limp and glided back when it woke).
- `CapsuleColliders`: the capsule's colliders (not the ragdoll's), turned off, kept off and restored.
- `RagdollMovableBody`: `IMovableBody` over `RagdollBody` + `RagdollGroundSensor` + `RagdollCarrierRide` (root limb
  position, mass-weighted velocity, total mass, acceleration and velocity change on every limb, `PauseSupport` = the
  sensor's stand pause after a jump, `MoveBy` shifts every limb, `SetVelocity` shifts every limb's velocity by the same
  amount, the ride as `Rider`).
- `StandingBodyTurn` (made by `PlayerRagdollBody`, since 2026-12-26, was: the body turned with the look at once): a
  standing body comes round after the look softly (`BodyTurn`, pure: about 0.2 s, at most 220 degrees per second, never
  more than 70 degrees behind; numbers `BodyTurn` in `PlayerAnimationConfiguration_Default`), and its feet step round
  (PlayerAnimationModule's `TurnStepPose`). Not in the owner's own first person (the hand and what it holds hang on the
  shoulders and would fall behind the aim), in a seat, walking, in the air or on a rock's side: there the body faces the
  look as before. The look itself, the aim and what goes over the network do not change.
- `OwnBodyHider` (on `DummyPlayer`): on the local player, while the active camera is the first-person one
  (`IGameCameraService.ActiveId == FPCamera`), the renderers of the model (Hero's `Body`, `HeadMesh`, `Legs`
  and `Courier Cap` meshes) only cast shadows, and `Hands` too while the player can only move (`PlayerActionLockModel`:
  a mini-game's level); in the third-person view and for other players the whole body is drawn.
- `RagdollBodyParts`: the ragdoll components switched together, the hand-over of locomotion, the pose reset.
- Editor: `PlayerRagdollBaker` (Tools > Ragdoll > Bake Ragdoll Into Player): on the humanoid in `DummyPlayer` adds
  the ragdoll components, fills `GameResources/PlayerRagdollProfile` from the avatar, bakes the limbs, puts every limb
  collider's object on the `PlayerRagdoll` layer (not in the interaction aim's blocker mask, so aiming and grabbing
  pass through the player's own body), leaves it asleep, gives the animator the player's controller (`PlayerAnimatorBuilder.LoadOrBuild`) and wires `PlayerRagdollBody` (with the player's `BodyCopyDriver` and `CharacterDrift`) and `PlayerAnimationDriver`. It also points every component's `_bodyRenderer` field (the nameplate) at the model's skinned mesh, sets the
  animator to always animate (the pose is needed while the owner's model is not drawn) and wires
  `OwnBodyHider` with every renderer of the model. Running it again rebuilds it. It does not rewire the references
  other components hold to the limbs it rebuilds: after a bake set `Target._parts` (the `Head` rigidbody),
  `AttackHitDetector._limb` (`RightHand`) and `PlayerHitPush._head` / `_chest` (`Head` / `Spine2`) again by hand.
  A re-bake also gives every limb collider its auto size again and loses the sizes tuned by hand on `DummyPlayer`
  after the first bake; set these back after a bake (local units, the model is scaled 1.76; all capsules along Y):
  `Head` radius 0.22, height 0.19656, centre (0, 0.14, -0.00507) (auto 0.098 / centre y 0.075: the head is a ball
  0.39 m round that slaps aim at); `LeftArm` / `RightArm` radius 0.06 (auto 0.045); `LeftForeArm` / `RightForeArm`
  radius 0.08 (auto 0.040); `LeftHand` radius 0.07, `RightHand` radius 0.05, both height 0.3272 and centre
  (-0.0059, 0.1633, -0.0046) (auto 0.036, height 0.18-0.19, centre y 0.09: covers the fingers). With the auto sizes
  the hands and arms were thin enough to pass through the legs (lost in the Hero re-bake, restored 2026-12-04). The
  rigidbodies, joints, layers and limb fields come out of a re-bake the same; the dummy's face spheres (off) and the
  eye bones get no colliders.
- The player's model (since 2026-12-04): `Hero_v1` in `PlayerModule/GameResources/Models/Hero/` (the artist's
  character on the old `humanoid demo` rig: same bones and proportions, plus eye bones), a nested prefab named `Hero`
  under `DummyPlayer`'s `Visual`. Humanoid avatar created from the model, import settings copied from the old dummy;
  its 14 material slots are remapped to the URP Lit materials in `Materials/` (`Hero_FORM` and `Hero_SKIN` use the
  gradient atlas). Its head mesh is named `Head` like the head bone, which breaks the avatar, so the editor's
  `HeroModelPostprocessor` renames it to `HeadMesh` on import.
- Suit and body colours (since 2026-12-04): `Hero_Gradient_Atlas_v04_1024` is a grayscale atlas of value ramps; the
  artist put the UVs on the ramps for the light and shadow halftones, and the colour is the material's `_BaseColor`
  (URP Lit: colour = `_BaseColor` x atlas grey). `Hero_FORM` is the suit (overalls: `Body` slot 0, `Legs` slot 0),
  `Hero_SKIN` the body (`Hands` slot 0, `HeadMesh` slot 0, `Legs` slot 3); both keep the fbx's 0.8 linear
  (0.906 sRGB) grey. `PlayerBodyColors` (on `DummyPlayer`; refs: the five model renderers, `Hero_FORM`, `Hero_SKIN`;
  `Suit Color`, `Body Color`, default 0.906 grey = the authored look) tints them through `BodyColorPainter`: a
  `MaterialPropertyBlock` per renderer and material slot (`Renderer.SetPropertyBlock(block, index)` on every slot
  whose shared material is the suit or body one), so no material is instanced and the `.mat` assets stay as they
  are. It paints in `Awake`, on `SetSuitColor` / `SetBodyColor` and, in Play mode, when the inspector changes a colour
  (`OnValidate`). The same renderers serve the ragdoll, and `OwnBodyHider`'s shadow-only switch is untouched by the
  blocks. Driven by [CustomizationModule](../CustomizationModule/AGENTS.md)'s `PlayerAppearance` (the player's pick, synced and saved). Tests:
  `BodyColorPainterTests` (the suit and body slots get their colours, another slot and the shared materials stay
  untouched).

## Shots
`PlayerWeaponImpactReaction` (on `DummyPlayer`, next to `PlayerExplosionReaction`, same ragdoll / knockdown / movable
references) is the player's `IWeaponImpactReceiver` (WeaponModule): parts = the ragdoll limbs, then the capsule body;
on every peer a shot pushes the struck limb by the weapon's push speed at the struck point, every limb by a share
(`Body Share` 0.25, `Knockdown Body Share` 0.6 for a shot that knocks down) and a knockdown shot makes the ragdoll limp
for its time (`RagdollKnockdown`; `PlayerExplosionReaction` keeps the walk off meanwhile). A shot on the capsule pushes
the nearest limb. A seated player and a sleeping ragdoll are left alone.

## Tentacle grabs
`PlayerTentacleCatch` (on `DummyPlayer`, next to `PlayerExplosionReaction`, same references) is the player's
`ITentacleCatchable` (TentacleModule.Contracts): parts = the ragdoll limbs, grip point = the root limb. Caught by a
grabber, on the peer that simulates the real body (the owner; not a copy, not a sleeping ragdoll) the ragdoll stays limp
(`Held Limp Seconds` 0.5, renewed every step) and only its root limb is pulled onto the grabber's carry point
(`HoldAt`) and carried at its velocity (`Hold Pull` 50 per metre, at most `Max Hold Pull Speed` 80 m/s on top); the other
limbs just hang on it, so the body stays a ragdoll. `GripVelocity` (the root limb's velocity) lets the tentacle's tip
lead onto the player; thrown, every limb gets the throw
velocity, dropped, nothing; either way it stays limp `Released Limp Seconds` (1.2). A seated player is not caught.
Caught, the server's copy drops everything the player carries (`Grab`: the player's `GrabController`,
`ServerDropEverything`, as on death).
