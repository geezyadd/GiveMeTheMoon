# PlayerAnimationModule — the player's animator

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The player's body is an active ragdoll ([ActiveRagdollModule](../ActiveRagdollModule/AGENTS.md),
[PlayerBodyModule](../PlayerBodyModule/AGENTS.md)) that follows an animated pose. This module owns that animation: the
animator controller and everything that sets its parameters. The ragdoll only samples the animator once a physics step
and follows the pose; how the pose is turned (the look, flying head first) stays with `PlayerRagdollBody`.

## Status
Being built on `demo/active-ragdoll`. Parameters: `MoveX`, `MoveZ`, `MoveSpeed`, `Fly`, `Slap`, `EmoteStop` and one trigger per emote of
the emote catalog ([EmoteModule](../EmoteModule/AGENTS.md)). The clips are the KevinIglesias idle, walk, run and sprint in every direction the pack has, and fall and our
own `PlayerSlap`; no jump or seated clips yet; the emotes are KevinIglesias and Mixamo dances. Every player sees every slap
and every emote: their counts ride the replica packets (AttackModule, EmoteModule).

## Assembly
`Features.PlayerAnimationModule` (layer 3; references Mirror, Zenject, `CharacterMovableModule`, `ActiveRagdollModule`, `Unity.Animation.Rigging`, `TargetModule`).
Editor code in `Features.PlayerAnimationModule.Editor` (also references `EmoteModule.Data` and the Addressables
constants, to build the Emote layer from the emote catalog).
- `PlayerAnimatorParameters`: every parameter's name (what the controller is built with) and hash (what the driver
  sets). A new parameter is a line here, a line in `PlayerAnimatorBuilder` and a line in `PlayerAnimationDriver`.
- `PlayerAnimationDriver` (on `DummyPlayer`, references the movement and the ragdoll): every frame, on every peer that
  simulates the body (the owner and the copies of the others, nothing extra over the network), while the ragdoll is
  awake (its animator is on):
  - `MoveX` / `MoveZ` (floats, meters per second since 2026-12-25, were -1..1): the speed the keys ask for, seen from the
    body's facing (the shown look yaw; x right, z forward): the walk input of the active controls times the movement's
    `GroundSpeed` (walk 5, sprint 8), not the measured speed (on a moving carrier the body always
    drifts a little); under `ForwardIdleCutoff` it is 0, 0; damped by `ForwardDampingSeconds`; 0 while held (a seat).
    `LocomotionDirection` (pure) turns the world input into it.
  - `MoveSpeed` (float): the locomotion state's speed, 1 unless the body is faster than the fastest clip that way
    (`StrideSpeeds.PlaybackSpeed`: 1.07 for a sprint forward, 1.4 backward, where the pack has no sprint); damped by
    `PlaybackSpeedDampingSeconds` 0.15.
  - **Steps of a turn on the spot** (since 2026-12-26): a body that stands and turns with the camera keeps each foot on its
    place on the ground and steps it round to the side, one foot at a time, the foot of the side it turns to first.
    `TurnSteps` (pure) holds how far each foot is turned from the pose; `TurnStepPose` puts it over every sampled pose
    (`AnimatedPoseSampler.PoseSampled`) and `LegPose` bends the leg to it. The faster the turn, the quicker the steps; a
    short while after it ends a foot further than `RestDegrees` from its place comes back under the body (15 since
    2026-12-26, was 4: the feet shuffled after every turn), a short step rises less. None while walking, in the air, in a seat, landing or on a
    rock's side; a turning carrier is no turn. Numbers: `TurnSteps` in the configuration (`TurnStepSettings`). Nothing goes
    over the network. The pack's `Turn01` clips are not used: they only lift the feet and look like a step at exactly
    90 degrees per second, at any other speed the leg just twitches.
    The body itself comes round after the camera, not with it (`BodyTurn` in the configuration, `BodyTurnSettings`; used by
    PlayerBodyModule's `StandingBodyTurn`), so the steps have time to show.
  - **The head looks where the player looks** (since 2026-12-26): `HeadLookPose` turns the neck and the head over every
    sampled pose toward the shown look, to the side and up and down. `HeadLook` (pure) keeps it within the limits (45 to
    the side, 35 up, 40 down: under the head joint's own) and eases it over 0.06 s, faster than the body comes round, so on
    a turn the head goes first. **Adrift in open space too** (since 2026-12-29, `CharacterMovableBase.IsAdrift`; before, the head
    stood still there): the body may lie any way round, so `WeightlessLook` takes the look against the body itself, the physical
    one, which comes round behind its pose; so the head goes first and the body's own turn is as it was.
    Up and down it is slower there: `Weightless Up Down Seconds` 0.25 (0.06 like the turn was too sharp). Off, faded over 0.2 s, while
    the body flies on the rope, dives or lands, and during an emote. Numbers: `HeadLook` in the configuration (`HeadLookSettings`). The look's pitch goes to the other players in the
    state packet (`BodyStatePacket.LookPitch`, `CharacterMovableBase.ShownLookPitch`).
  - **The feet must not slide**: `StrideSpeeds` (in the configuration) is how fast the clips' feet go over the ground on the
    hero, measured: walk 2.8, run 4.7 (backward 5.65), sprint 7.45 m/s. The blend tree puts every clip at its speed, so the
    legs step as fast as the body moves. Until 2026-12-25 only the walk clips were used, at 5 m/s and, 1.6 times faster, at
    8 m/s: the pose slid by 2.3 and 3.7 m/s, now by 1 at most. The physical legs come about 80 ms late, so at a sprint some
    sliding is left; damping them round the animated speed instead of the body's was tried and gave no clear gain.
    Another hero size or clip: measure again, then Build Player Animator.
  - `Fly` (bool): the ragdoll's ground sensor has seen no ground for `FlyDelaySeconds` (`AirborneDelay`), so a step or
    a bump does not turn it on (no delay in a flight known to be long, see the flight dance); off at once on the ground; never while held.
  - An action's trigger (`Slap`) fires through `Play(triggerHash)`, called by AttackModule's `Attacker` when an
    attack starts; `CanPlay` says whether the animator runs (the ragdoll is awake), and nothing fires while it does
    not. The presses, who may attack and when are AttackModule's. An emote's trigger (EmoteModule's `EmotePlayer`) goes
    the same way; `ResetTrigger(triggerHash)` takes back a trigger not taken yet (an emote stopped in the frame it
    started, a stale `EmoteStop`).
  - `IsWalking` (the walk input was above `ForwardIdleCutoff` at the last update) and `IsFlying` (`Fly` was on): what
    the last update saw, false while the animator does not run; an emote stops on them.
- `AirborneDelay`: the delay itself, pure.
- On a rock's surface (`SurfaceStance.IsStanding`, GrappleModule, since 2026-12-19) the body stands and walks instead of
  flying: `Fly` is off and the walk comes from `SurfaceStance.Walk`, not from the controls.
- The flight dance (since 2026-12-18; from the flight's start since 2026-12-20, was after 0.3 s in the air and 0.4 s at
  speed): whoever makes the player fly sets `FlightSecondsLeft` (GrappleModule's `GrappleFlightDance`: the rope is hooked
  to a rock; let go of it and it is 0, the body flies on in the usual pose). With at least `LongFlyMinSeconds` 0.45 s to go (was 1 until
  2026-12-20: a better rope flies faster, so a second was 25 m on the first rope and 72 m on the last, and the poses hardly ever showed)
  (`LongFlight`, pure) `Fly` skips its delay and the dance starts as soon as the body is off the ground, with no speed
  needed yet; a rock in the way does not stop it (a sphere cast
  along the way did until 2026-12-20: it saw the rock the body was just leaving, and the dance flickered). A body slower than `LongFlyMinSpeed` 6 m/s for longer than
  `LongFlyLaunchSeconds` 0.4 is stuck: no dance until it speeds up. `LongFlightPose` fades in the `LongFly` layer, a random flight pose over the fall
  (`LongFlyBlendInSeconds` 0.12, was 0.25), whatever is in the hand; it fades out over `LongFlyBlendOutSeconds` 0.15 (was 0.2) when `LongFlyLandingSeconds` 0.2 (was 0.45) are left,
  so the body lands in its usual pose. How the body is turned is not changed by it. Each
  peer works it out for every body it simulates. `AnimatorLayerFade` fades both flight layers.
- Not every flight shows a pose: `FlightPoseChance` 0.8 of them do (`FlightPosePick.IsShown`, by the same seed as the pose,
  so all peers agree), the others keep the usual flight pose.
- The flight poses (since 2026-12-20, was only the breakdance): `PlayerAnimationConfiguration.FlightPoses`, now the
  breakdance emote's clip and six Mixamo ones (`Global/Packages/Mixamo/Flight/`, Humanoid without the jaw and the eyes, which
  the importer mixes up on the hero's rig). `FlightPosePick` (pure) picks one per flight by `FlightSeed`, never the last one
  again; the rope sets the seed from its hook's `PullTime`, so every peer picks the same with nothing sent. Another hook in
  the middle of a flight blends over to another pose. A flying body is turned with its up along its
  speed, so a pose must have its head up: each pose has a `Turn` (degrees) that turns the whole clip, e.g. Mixamo's
  `Flying` lies face down and is turned up by 90. `FlightClipBaker` makes the turned copies on every build
  (`GameResources/Animations/PlayerFlightPose0.anim`, ...; never edit them by hand). A new pose or turn: the list, then
  Build Player Animator.
- The jump start (since 2026-12-20): when the rope carries the body off a floor (the movement's `IsLaunched` turns on,
  on every peer), `JumpStartPose` plays the pack's `HumanM@Jump01 - Begin` once on the `JumpStart` layer over both flight
  layers: in over `JumpStartBlendInSeconds` 0.05, shown for `JumpStartSeconds` 0.45, out over `JumpStartBlendOutSeconds`
  0.2 into the flight pose under it. An ordinary jump does not show it. A hop between near rocks (`SurfaceStance.IsHopping`, 2026-12-28) shows a jump instead: `Rock Hop Clips` one after another (Mixamo Running Jump from `Global/Packages/Mixamo/Hops`, only the part in the air, being judged; PlayerBodyModule's `HopTurn` turns the body with it; an empty list: our own tuck; `LandingPose.ShowHop`), eased in over `HopSmoothSeconds` 0.06.
- Going over between poses (since 2026-12-26): into a jump start, a flight dance and a dive, out of a dive (also when the
  rope takes the body in the middle of one), `FlightSmoothSeconds` 0.4; into a landing or a somersault,
  `LandingSmoothSeconds` 0.3. The layers switch at once (their blends in are 0: were 0.05 jump start, 0.12 flight dance,
  0.1 landing) and `AnimatedPoseSampler.SmoothOver` eases the whole pose over (`PoseTransition`, ActiveRagdollModule).
  Dives and landings are moved on in `FixedUpdate`, as the pose is sampled: by frames the turning body shook. The blends out:
  jump start 0.3 (was 0.2), flight dance 0.2 (was 0.15), begun 0.25 s before the landing (was 0.2).
- A somersault clip is shown only when there is time for it (since 2026-12-26, was: squeezed into any time, up to 2.6 times
  faster): `SomersaultChoice` lets it go at most its own `ClipPart.MaxSpeed` times faster (FrontFlip 1.25, FrontTwistFlip 1.15,
  BackFlip 1.4); close to the floor, so in most jumps onto a platform after the rope (0.5 s), it is our tuck. The clip
  starts where it turns the body the way it already is (`BodyTurn` from its bones against `ClipPart.Turns`, written by
  `SomersaultTurnsWriter` when the animator is built; no nearer than `FlipJoinDegrees` 75: another clip or the tuck). So that
  the clips have time, a flight's somersault begins 0.65 s before the floor (was 0.5) and lasts up to 0.95 s (was 0.85). The jump
  itself is never made longer for a clip: tried and taken back, the inertia was gone. Tests: `SomersaultChoiceTests`.
- The dive off a platform (since 2026-12-26, numbers and clips in `Dive` of the configuration): a body that runs or jumps
  off an edge by itself at `MinSpeed` 6 m/s or faster (a sprint is 8) shows a random clip (Butterfly Twirl, Stylish Flip)
  on the `Dive` layer over the jump start. `DiveStart` says when: within `MaxAirSeconds` 1 of leaving the floor, no floor
  within `FloorDepth` 5 m under the next `FloorAheadSeconds` 0.6 of the way, not on the rope, a rock, or in a knockdown;
  one dive per time in the air. `DivePose` stretches the clip to `Seconds` 0.95; it comes and goes at once, the pose smoothing below goes over (out of the dive in `OutSmoothSeconds` 0.8, was 0.4).
  `ClipPartBaker` turns a dive's clip on its way so that its head ends up forward. The clip turns the body, so
  `PlatformDive` (CharacterMovableModule) tells PlayerBodyModule to keep its own head first tilt off until its end.
  The backpack's burst shows the same dives and, besides, the somersaults of `Throw Clips` (Front Flip, Front Twist Flip; `PlayDive`).
  Nothing is sent: every peer starts it from the body's own flight, so two peers may show different clips. Tests:
  `DiveStartTests`.
- The landing on a floor after a flight (since 2026-12-20, the movement's `FloorLanding`): `LandingPose` on the `Landing`
  layer over the jump start shows the somersault's tuck (`PlayerLandingFlip.anim`, as far as the somersault is; made once
  by `FlipClipDraft`, then edited by hand; it holds no turn, PlayerBodyModule turns the body), then the pack's
  `HumanM@Jump01 - Land` once, begun just before the touchdown.
  Since 2026-12-26 the somersault is a random one: our tuck or one of `LandingFlips` in the configuration (front flip,
  front twist flip, back "stylish" flip; sources in `Global/Packages/Mixamo/Flips`). `ClipPart` says which part of the
  clip is used (no run, push off or landing); `ClipPartBaker` bakes that part with the body kept on one place, its turn
  left in, when the animator is built. These clips turn the body themselves (`FloorLanding.IsTurnedByClip`), so
  `FloorFlipTurn` only takes off the flight's tilt; they are stretched to the game's somersault and blend into the landing
  over `FlipToLandingSeconds` 0.15. `LandingFlipPick` picks by the flight's seed, the same on every peer, never one twice
  in a row. A new somersault: import it as a humanoid (this rig needs the jaw taken out of the avatar: it lands on the left
  eye), add it to the list, run Tools > Animation > Build Player Animator.
  What comes after the touchdown goes by the speed (`FloorLandingEnd`, since 2026-12-26). Standing: the landing clip as
  before. Running out: no landing clip, the legs run at the body's own speed (`FloorLanding.IsRunningOut`, `SetWalk`). A
  slide: `Slide` (its last frame held as long as the body slides), then `SlideUp` for `SlideUpSeconds` 0.3 (was 0.4), fading out
  into the run; both are parts of `Global/Packages/Mixamo/Slide/RunningSlide.fbx`, baked with their height kept.
- `Reach/LimbReach` (on the ragdoll's root, next to its `AnimatedPoseSampler`; refs: the sampler and its chains): lets
  any system point a limb at something over the animation (a slap's hand at a head; later a hand on an item, a hand
  dragged by something, the head looking at a thing), on any humanoid ragdoll that has the chains. A system takes a
  `LimbReachRequest` (`Request(LimbId, priority)`), sets its `Weight` (0..1) and goal (`SetGoal`: a transform with a
  local offset, a world point, or a world point with a rotation for the limb's end) every physics step and calls `Release` when done. On every sample
  (`AnimatedPoseSampler.RigEvaluating`) each chain follows its winner (`LimbReachRule.PickWinner`: the highest priority
  among the requests for that limb with a weight above 0 and a goal, the latest on a tie; a waiting request at weight 0
  does not take the limb), its shown weight eased (`Blend Seconds` 0.08 for the whole 0 → 1) and its goal smoothed
  (`Goal Smoothing Seconds` 0.03; snapped when the weight was 0), the goal moved by the offset between the real and the
  animated root limb. A goal with a rotation also turns a two bone IK's hand to it (the constraint's target rotation
  weight eased like the weight, the rotation smoothed like the goal; 0 for a goal without one). A release eases the limb back to the animation, keeping its last goal. One step after a request
  changes, unless its owner runs before the sampler (−95).
  - `Reach/LimbId`: `RightHand`, `LeftHand`, `Head`. A body reaches only with the limbs it has a chain for (a request
    for another is logged as an error and never shown); `DummyPlayer` has only `RightHand` so far.
  - `Reach/LimbReachChain` (serialized in `LimbReach`): a limb, its rig constraint (any `IRigConstraint`: a
    `TwoBoneIKConstraint` for a hand, a `MultiAimConstraint` for the head) and the constraint's target (not under the
    animated model). Only `LimbReach` moves the target and sets the weight.
  - `Reach/LimbReachRule`: the pure winner pick, weight blend and goal and goal rotation smoothing.
  - Physically holding a limb (something dragging a player by the hand) is not here: it will be a joint on the ragdoll
    (ActiveRagdollModule), with a reach request so the pose matches.
- `Eyes/EyeLook` (on `DummyPlayer`; refs: the eye bones `LeftEye` / `RightEye`, the facing = the humanoid's root,
  its own `Target`; injected with TargetModule's `TargetRegistry`): late in each frame (execution order 100, after the
  animation and the ragdoll placed the head) turns the eyes toward the nearest available `LookAt` target in front of the
  head (`TargetRegistry.PickNearest`: within `Max Distance` 8 m and `Notice Angle` 75 degrees, never its own); with
  none, back to rest. Each eye aims on its own (they converge on a near point), held within `Max Yaw` 45, `Max Pitch Up` 5 and
  `Max Pitch Down` 30 degrees (up is small: the top lids cover half the eye at rest, so pupils turned up hid under them
  and the eyes looked shut), eased by `Smoothing Seconds` 0.08. The rest turns and the rest look (the facing's forward and up in the
  head's space) are taken in `Awake` from the saved pose, and each frame the eye is set from its rest turn, so what the
  animation left on the bone is replaced. Only the look: nothing over the network, every peer turns the eyes of every
  body it shows. `LookedAt` is the target the eyes are on. `Eyes/EyeAimRule` (pure): the clamped yaw and pitch toward a
  direction, the turn without roll, the easing.
- `Eyes/EyelidExpressions` (on `DummyPlayer`; refs: the top and bottom lid bones, the facing = the humanoid's root):
  late in each frame the lids hold a pose (`EyelidPose`: top lid turn, + closes; bottom lid turn, + raises) for `Min/Max Hold Seconds` 3–7, then ease to another (`EyelidRule.PickNext`, never the
  same) in `Change Seconds` 0.25. Poses: wide open, squint, top lids to the pupil, bottom lids up (an angry pose was tried and removed). The top lids
  blink every `Min/Max Blink Interval` 2–6 s (shut in 0.06, held 0.04, open in 0.1; `Shut Top` 50 degrees). Turns are
  about the facing's right in the head's space, set from the saved rest turn each frame.
  **Hero's lid bones are named the other way round**: `*LowerEyelid` moves the lid over the top of the eye, and
  `*UpperEyelid` the one under it. Only the look, picked by every peer on its own (not synced).
- `PlayerAnimationConfiguration` (Addressables `PlayerAnimationConfiguration_Default`, bound in
  `ConfigurationInstaller`): `ForwardDampingSeconds` 0.125, `ForwardIdleCutoff` 0.125, `StrideSpeeds`, `PlaybackSpeedDampingSeconds` 0.15, `FlyDelaySeconds` 0.3.
- `GameResources/PlayerAnimator.controller`: built from code, never edited by hand. Layers (the last, `RightFist`, below): `Base Layer` with
  `Locomotion` (2D freeform directional blend by `MoveX` / `MoveZ`: idle at 0, 0 and the pack's `Walk01_*`, `Run01_*` and `Sprint01_*` clips,
  each at its direction times its speed in `StrideSpeeds`; state speed = `MoveSpeed`), and `Fly` (override, weight 0 by default) with only `Fall`; `LongFly` over it, the same with a state per flight pose (`FlightPose0`, `FlightPose1`, ... in the list's order), and `JumpStart` over that, with only the jump start.
  `PlayerAnimationDriver` fades the `Fly` layer's weight to 1 while `Fly` is on (`FlyBlendInSeconds` 0.15) and back to 0
  when it is off (`FlyBlendOutSeconds` 0.2). No empty state: an empty state in an override layer freezes the layer's
  last pose (and with written defaults pulls the body to its rest pose). `Emote` (override, no mask, weight 1):
  `Empty` (default, a blend tree with no motions, as in `Slap`) and one state per emote of the emote catalog, named by
  its trigger, playing the catalog entry's clip (the idle without one); Any State goes to an emote on its trigger (no
  exit time, can go to itself), a one-shot emote goes back to `Empty` at its exit time, a
  looping one (a dance) plays on, both go back on `EmoteStop` (no exit time); an emote with an intro clip goes
  through a `<Trigger>Intro` state first, which goes on to the emote at its end with no blend; the
  contract and where the real clips go are in [EmoteModule](../EmoteModule/AGENTS.md). Whole body because an emote
  stops as soon as the player walks, jumps or is in the air, and the `Slap` layer above it still shows a slap on the
  upper body. `Slap` (override, mask
  `GameResources/PlayerUpperBody.mask`: trunk, head, arms, fingers, hand IK; not the root and the legs, so the legs
  keep walking or falling; weight 1): `Empty` (default, a blend tree with no motions) and `Slap` (`PlayerSlap`);
  `Empty` goes to `Slap` on the `Slap` trigger (no exit time), `Slap` goes back to `Empty` at its exit time; both
  transitions keep the editor's default exit time and duration.
- `GameResources/Animations/PlayerSlap.anim`: the slap, a right hand, 0.9 s, not looping, humanoid muscle curves only.
  Created once by `SlapClipDraft` (the idle's first 0.9 s; the right shoulder, arm, forearm, hand and the chest and
  spine twist keyed: wind-up at 0.22 s, hit at 0.36 s, follow-through at 0.5 s, back to the idle at 0.9 s); after that it
  is edited by hand in the Animation window (muscles, not bone rotations) and the builder never touches it.
- **Right fist** (2026-12-13): a fifth layer `RightFist` (override, last, masked to the right fingers by
  `GameResources/PlayerRightFingers.mask`, default weight 0) plays only `Fist`: `GameResources/Animations/PlayerRightFist.anim`,
  the right hand's 20 finger muscles held still, looping. Created once by `FistClipDraft` from the pack clip
  `HumanM@Jump01 - Begin` at 0.2 s (the pack frame with the hardest clenched right hand), then never touched by the
  builder. `RightFistLayer` (on `DummyPlayer`; ref: the ragdoll) fades the layer's weight to 1 while `IsClenched` and
  back to 0 (`PlayerAnimationConfiguration.FistBlendSeconds` 0.12), on every peer that simulates the body; HandWeaponModule's
  `HandWeaponGrip` clenches it while any hand weapon is held. Measured: the right fingers bend 20° on average open and
  92° clenched.
- Editor: `PlayerAnimatorBuilder` (Tools > Animation > Build Player Animator): rebuilds the controller in place (the
  asset keeps its GUID) and puts it on the humanoid in `DummyPlayer`; before that it builds the upper body and right fingers masks and creates the slap and fist clips if they are missing (created once, then changed in place). The Emote layer comes from the emote catalog (`EmoteCatalog_Default`, read at its address with `AddressableConfigurationLoader`); an emote without a trigger name, or with one that is taken, is logged and left out. The ragdoll baker (PlayerBodyModule) takes the
  controller from here too.

## Tests
- `Features.PlayerAnimationModule.Editor.Tests`: `AirborneDelayTests` (on the ground, a short lift, a long enough one,
  landing ends it at once, short lifts do not add up, zero delay).
  `LimbReachRuleTests` (no weight, another limb, no goal, priority, a waiting higher request, the latest on a tie, a
  released request, the weight blend, the goal smoothing, the goal rotation smoothing, a plain goal dropping the rotation).
  `EyeAimRuleTests` (straight ahead and no direction at rest, right and up positive, the limits, own up and down limits, the turn points the
  rest look at the aim in any basis, the easing).
  `LocomotionDirectionTests` (along the facing, a turned facing, weak input, partial input keeps its length).
  `StrideSpeedsTests` (the clips' own speed while one is fast enough, faster past the fastest one).
  `FlightPosePickTests` (no poses, one pose, the same seed picks the same, every pose is shown and none twice in a row; the share of flights with a pose follows the chance).
  `HeadLookTests` (aside, up and down, the limits, the short way round, off while the animation owns the head).
  `EyelidRuleTests` (one pose, the first pick, the next never the current, the blink shut-hold-open, its end).
