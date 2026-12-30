# ActiveRagdollModule — physical bodies that follow an animation

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
A body made of physical bones that keeps chasing a normal animation. The module knows nothing about the player:
any creature gets a ragdoll from its own body profile, and whoever owns the body (player input, AI, a network copy)
drives it through the module's API.

## Status
Being built in steps on `demo/active-ragdoll`, on a separate test scene first. Done: step 1, the body itself — a
profile describes the bones as data, an editor button puts rigidbodies, capsules and joints on them. The body falls
as a passive ragdoll. Step 2, the pose from the animator: the animator runs by hand once per physics step, every limb
keeps its target, the bones go back to physics; a gizmo shows the targets. Step 3, following the pose: joint drive,
torque toward the animated axes and a spring force from the physical root; checked with the root pinned in the air.
Step 4, standing: ground from the shared support probe and limb contacts, hover on the trunk, own air gravity, drag.
Step 5: the player's movement can drive the ragdoll (see PlayerBodyModule). Knockdown (2026-11-26, `demo/explosion`): `RagdollKnockdown` makes
the body limp for a while and gives the control back. Not done yet: a get-up animation, network copies.

## Assembly
`Features.ActiveRagdollModule` (layer 2, references `FloatingControllerModule` for `SupportProbe` and `ICarrier`, and
`Unity.Animation.Rigging` for the sampler's optional rig). Editor code in `Features.ActiveRagdollModule.Editor`.
- `Profile/RagdollBodyProfile` (ScriptableObject, Create > Ragdoll > Body Profile): the limbs and the numbers shared by
  all of them (mass multiplier, capsule radius multiplier, damper to spring ratio, joint angular limit, angular damping, max angular velocity,
  ignoring collisions between nearby limbs), pose force, damping and torque, and `Stand` settings. The first limb is the root
  and gets no joint.
- `Profile/RagdollStandSettings`: ground (mask, max stand slope 50°, min support mass 500, probe radius and extra
  length), hover (stand force 100, smoothing 0.25 m), air gravity (ramp curve and speed, max −500, Unity gravity below
  control 0.9) and drag (velocity kept per 1/60 s, 0.85, turned into the physics rate).
- `Profile/RagdollLimbProfile`: one limb — bone path from the body root, end bone path for the capsule (or a fallback
  length along the parent limb), mass, joint drive spring, capsule radius, `Hovered` (held up by the hover),
  `HeightReference` (kept at its animated height above the ground; one per body), `Limits`.
- `Profile/RagdollJointLimits`: how far a limb's joint may turn from the bind pose (added 2026-11-26: a limp body
  twisted its bones freely within the ±177° `Angular Limit`): the bend axis in the body root's space (positive bend =
  flexion; zero = no anatomical limits, the old ±177° on every axis), min / max bend, twist about the bone, swing
  across. Humanoid defaults (`HumanoidProfileFiller`, a person facing +Z in a T-pose): spine −20..30 / 15 / 15, chest
  −15..25 / 15 / 10, head −40..50 / 50 / 25, thigh −100..25 / 25 / 40, shin −2..140 / 5 / 5, foot −30..45 / 10 / 20,
  upper arm −60..120 / 80 / 85, forearm −2..145 / 70 / 5, hand −70..70 / 20 / 30 (bend / twist / swing, degrees).
- `Body/RagdollBody` (on the creature's root, execution order 100): the limb list and `ControlFactor` (0 limp ..
  1 follows the animation; 1 unless a knockdown runs; `SetControlFactor` also scales the joint drives); on `Awake` applies max angular velocity, takes each limb's bind
  pose, ignores nearby limb collisions and sets the joint drives; on each physics step, after every other ragdoll
  component, hands each limb's summed force to its rigidbody in one call. `ApplyDriveScale`, `StopAllMotion`,
  `SetKinematic`, `SetCollisions` (on again re-ignores nearby limbs), `IgnoreCollisionsWith`, `TotalMass`,
  `AverageVelocity` (mass-weighted), `AddAccelerationToAll`, `AddVelocityChangeToAll`, `MoveAllBy` (moves each
  limb's transform and rigidbody together: the sampler writes the transforms each step, and a moved transform is
  copied onto its rigidbody before the simulation, so moving only the rigidbody is undone), `ShiftVelocities`.
- `Body/RagdollLimb` (on each physical bone): its rigidbody, joint (none on the root), colliders, parent limb and drive
  spring / damper; the bind rotation relative to the parent limb (taken on `Awake`) and the current
  `LimbPoseTarget` (rotation relative to the parent limb, world forward / up, world offset from the root limb,
  height above the animator's origin). Reports its contacts through `Touching`. Limbs are listed parents first.
- `Body/RagdollKnockdown` (execution order −100, before every other ragdoll component): `KnockDown(seconds)` drops the
  control factor to 0 at once (no pose forces, no hover, no own gravity, no drag, joint drives off: Unity gravity takes
  over), keeps it there for the seconds (a new knockdown keeps the longer time), then raises it back to 1 over the
  profile's `Knockdown Recover Seconds` (0.6 s), so the pose forces stand the body up by themselves. While the
  control is below 1 nothing pulls the limbs toward the animation (the drive spring is the control factor times the
  limb's spring, so it grows back only while the body gets up), the drives keep the profile's `Knockdown Joint Damper
  Share` (0.5) of their damper, so the limbs turn heavily instead of flopping, and the joint limits are narrowed to
  `Knockdown Joint Limit Share` (0.6) of the baked ones, widening back with the control (`RagdollBody.ApplyLimpJoints`,
  `RagdollLimb.ScaleLimits` from the limits read on `Awake`); both read every step. History (2026-11-26): first the
  drives kept a share of their spring (0.3, then 0.2), which pulled the lying body toward the animation playing (the
  jump's), so it was replaced. `IsKnockedDown`
  while limp or recovering. Turned off, it gives the control back at once.
- `Body/PoseTransition` (since 2026-12-26, begun by the sampler's `SmoothOver(seconds)`): one pose goes over into another with
  no jump: for 3 steps the limbs turn on as they did, then what is left fades like a damped spring. Tests: `PoseTransitionTests`.
- `Body/AnimatedPoseSampler` (on the body root, execution order −95, before any force; `PoseSampled` lets others move the
  bones over the animation before the limbs take the pose): takes the animator's graph
  off Unity's update (`Stop` + `DirectorUpdateMode.Manual`), and on each physics step but the first evaluates it by
  `fixedDeltaTime` (turned to `FacingYaw` if the owner sets one, at most at profile `Max Facing Turn Degrees Per
  Second` (0: at once; 540 in `PlayerRagdollProfile` since 2026-11-26, so a fast spin of the look does not whirl the
  body and fling its legs out); the graph is taken again each time the animator is turned on), with the optional rig in it (`Rig`: an Animation Rigging `RigBuilder` on the animator's object, kept off, built into the animator's own graph each time the graph is taken, so one evaluation runs the animation and then the constraints; a rig graph of its own evaluated apart starts from the avatar's default pose with the hips at the origin and the body sinks to sit; before each evaluation `RigEvaluating` passes the previous sample's offset from the root limb's rigidbody to the animated root limb, for world targets, then the rig's weights are synced); the rig's nodes and outputs are taken out of the animator's graph again (everything it added after the animator's own outputs) before the rig is rebuilt, when the sampler is turned off (the body falls asleep) and when it is destroyed, and the graph is taken anew when the animator dropped it: `RigBuilder.Clear` frees its jobs but leaves its nodes in a graph it did not create, and evaluating or rebinding that graph crashed the player (2026-11-26, build `2026-11-26-slap`), captures every limb's target, then puts every limb back on its rigidbody. Root motion is off and the animator always animates (no culling: the pose is the body's target, needed off screen
  too).
  Animator parameters are set by the body's owner in `Update`; they apply at the next evaluation.
- `Joint Follows Bone` (limb and its profile; since 2026-12-27 on the player's head, off elsewhere): the animation turns a bone
  between the limb and its parent limb (the neck). The joint used to hold the head at one point of the chest while the neck turned
  under it, so the head sat 3-15 cm off the neck. Now each sample moves the joint's connected anchor to where the neck leaves the
  head, and the neck turns after the head when the joint gives under load (`RagdollLimb.PointBoneAtLimb`).
  The arms on the shoulder bones have the same gap (2-8 cm, up to 20 for a moment); they are not changed.
- `Body/AnimatedPoseFollower` (execution order −90, after the sampler): per limb, the joint drive target (target
  rotation relative to the parent limb, turned into the joint's space against the bind rotation), a torque toward
  the animated forward / up (the root too: this keeps the body upright) and, except the root, a spring force toward
  physical root + animated offset, damped by the limb's speed relative to the root, with half of it back on the
  parent and half on the root (so the damping calms the sway without slowing the whole body). Profile `Pose Force`,
  `Pose Damping` (12 since 2026-11-26, was none: the pelvis sway dies out sooner) and `Pose Torque`, all times the
  control factor. `Root Swing Damping` slows only the root limb's (the hips') spin against the spin of its animated
  target (from the target's turn since the last step; a turn over 45° in a step counts as a jump, not a spin), so the
  hips stop swinging like a pendulum (left / right and tilting) sooner while turning toward the look keeps its speed
  (0 by default, 100 in `PlayerRagdollProfile` since 2026-11-26). A limb sums forces with `AddForce` /
  `AddAcceleration`.
- `Ground/RagdollGroundSensor` (−85): each step takes the highest standable sample (slope, support body still,
  kinematic or heavy, not its own) from the `SupportProbe` cast down from the root limb (animated root height + extra)
  and from the limbs' contacts of the last simulation; with none, contacts whose normals point up on average count
  (wedged). `IsGrounded`, `GroundPoint`, `GroundNormal`, `Carrier`, `SecondsSinceGrounded`; `PauseStanding`
  (profile `Stand Pause After Jump`, 0.3 s) turns standing off for a while so a jump is not held down. The ground the
  legs (`RagdollLegs`: limbs neither hovered nor the root) last touched stays the ground on steps with no leg touch
  while their lowest collider point is no higher than `Foot Ground Hold Height` (0.1 m) above it, for at most `Foot
  Ground Hold Seconds` (0.3 s), kept in the touched collider's frame (`FootGroundHold`, since 2026-12-19). Before,
  feet on two rocks lost touch by a few centimetres, the probe found the gap 14.5 cm lower, and the ground's jump
  down and back bounced the standing body every 0.33 s (measured in the lobby). A jump and a flight let it go, and so
  does a step with no leg over the held point (seen from above, `RagdollLegs.IsOver`): a body stepping off a ledge
  goes down at once instead of hanging. Not
  covered: a hand on a high surface (the helm console) taken as the ground.
  A contact with a gap wider than 1 cm (`MaxTouchGap`) is no touch (since 2026-12-26): with speculative collision
  detection the physics reports a contact ahead of time for a fast limb, its point up at the limb, so a foot lifted in a
  run or a turn step was taken for the floor and the body hopped (the ground's height jumped by 0.1 to 0.5 m on a flat
  floor; now it stays within 1 cm).
- `Ground/RagdollHover` (−80): while grounded, pushes the hovered limbs up / down toward the height limb's animated
  height above the ground point. On the step it lands, `Ground/LandingSag` lowers that height for a moment by the
  landing speed times `Landing Sag Per Speed` (0.03 m per m/s, at most `Max Landing Sag` 0.3 m): the trunk sinks over
  the first `Landing Sag Sink Share` (0.3) of `Landing Sag Seconds` (0.35 s) and comes back up over the rest (profile
  `Stand`, read every step; added 2026-11-26 so a landing sags as the capsule's hover spring did). When the legs (the
  limbs that are not hovered) hang higher over the floor than the animation has them (the lowest leg limb more than `Leg
  Reach Tolerance` over its animated height, 0.05 m, the player 0.12 m, e.g. flung out by a spin; against the pose since
  2026-12-26, before against the floor, which pulled the body down in the flight of every running step), the held height drops by that gap over `Leg Reach
  Smoothing` (0.1 s), at most `Max Leg Reach Drop` (0.6 m), and rises back at `Leg Reach Rise Speed` (0.5 m/s) once a
  leg reaches the floor, so the body sits onto its legs instead of floating.
  The ground's height is eased (`GroundHeightEase`, since 2026-12-26; `Ground Ease Seconds` 0.12, never more than `Max
  Ground Ease` 0.25 m behind; heights against the carrier, so a rising deck is no jump), so feet on uneven stones do not
  shake the body. Tests: `Features.ActiveRagdollModule.Editor.Tests`.
- `Ground/RagdollGravity` (−80): Unity gravity only below the limp threshold; in the air its own gravity ramps up by
  time since the ground, or plain world gravity with `UsesPlainGravityInAir` (an owner with its own jump rules);
  none while grounded.
- `Ground/RagdollDrag` (−75): scales every limb's velocity each step by the kept share, lerped by the control factor;
  an owner that sets the walking speed itself turns off `DampsHorizontal` and `DampsInAir` (the spin and, on the
  ground, the vertical stay damped). On the axes left to the owner each limb still loses its speed against the whole
  body (the mass-weighted average), `Stand` `Relative Velocity Kept Per 60th` 0.85 (since 2026-12-19, was none: in
  flight and in a walk nothing but `Pose Damping` calmed the limbs against each other); the body's own speed is not
  changed by it. Since 2026-12-20 that is only on the ground (the sensor's, or `IsHeldStanding` set by the owner: a seat, a
  rock's side); in the air the share is `Air Relative Velocity Kept Per 60th` 1, no such drag, because it made a flying
  body look stuck in syrup.
- `Ground/RagdollCarrierRide` (−150) + `Ground/RagdollCarrierRideStepEnd` (1000): riding a moving `ICarrier`
  (platform, deck), the capsule's `CarrierRider` scheme per limb: boards what the ground sensor stands on and keeps
  it in the air while the carrier `Holds` the root limb; at the step end each limb's velocity gets the carrier's move
  of its point over the step and is turned with the carrier, at the next step start that is taken off, so between
  them velocities are relative to the carrier; boarding takes the carrier's point speed off, leaving gives it back;
  a carry over 5 m in one step moves the limbs at once. `Carrier`. It is an `ICarrierRider`: a network copy
  (`RideAsCopy`) rides the carrier its owner's state names (`SetCopyCarrier`) instead of what it stands on.
- `Testing/RagdollRootPin`: test helper, makes the root limb kinematic so the body hangs in the air (off by default).
- `Body/RagdollPoseGizmo`: white = the animated skeleton hung on the physical root limb, red = physical limb to its
  target.
- Editor: `RagdollBodyInspector` (buttons "Fill profile from Humanoid avatar", "Fill Humanoid joint limits" (only the
  limits, then applies them), "Apply joint limits", "Bake limbs", "Remove limbs"), `RagdollJointLimitsBaker` (the
  joint's axis is the negated bend axis, its secondary axis the bone's direction, X limit = [min, max] bend, Y = twist,
  Z = swing; PhysX counts the angle about a joint's axis against Unity's rotation sense, so the negated axis keeps the
  angles in Unity's sense; checked in a test scene: a knee joint bends back to 140° and not forward; bake applies it
  too),
  `RagdollBodyBaker` (a limb's colliders are its capsule plus solid colliders the model already has on the bone, short
  of the next limb; removing takes off only the capsule; a limb's rigidbody uses speculative continuous collisions
  since 2026-12-17, was discrete, so a fast-flung body hits a moving rock instead of passing through it; the player's
  capsule too, was continuous, which caught only static colliders), `LimbCapsuleShaper`, `HumanoidProfileFiller` (15 limbs for a Humanoid avatar: hips, spine,
  chest, head, thigh / shin / foot, upper arm / forearm / hand; the trunk is hovered, the head is the height limb; radii and lengths scale with the hips-to-head
  distance), `LobbyTestDummyPlacer` (Tools > Ragdoll > Place Test Dummy In Lobby: a baked humanoid
  `RagdollTestDummy` 2 m in front of the lobby spawn, as large as the humanoid in `DummyPlayer`, profile
  `GameResources/HumanoidRagdollProfile`, with the pose sampler, the pose follower, the ground sensor, hover,
  gravity, drag, the gizmo, the root pin and a throwaway animator from
  `TestDummyAnimatorBuilder`: `GameResources/RagdollTestDummy.controller`, float `Forward` blends idle (0) to walking
  forward (1), clips from `Global/Packages/KevinIglesias/HumanAnimations`; running it again replaces the dummy).
  A test helper; the dummy itself was taken out of the lobby again once the ragdoll moved into the player.

## Setting up a body
1. Put the model under a root object, add `RagdollBody`, create a body profile and assign it.
2. For a Humanoid avatar press "Fill profile from Humanoid avatar"; for another creature fill the limbs by hand.
3. Press "Bake limbs". Baking again replaces what the last bake added.
