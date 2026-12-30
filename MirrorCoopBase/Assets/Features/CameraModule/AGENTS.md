# CameraModule — camera and camera shake

The game camera and the camera shake. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file.

## Assembly
- `Features.CameraModule` (layer 3; references: CharacterMovable, Contracts, CameraModule.Contracts, Input, ScreenShake, SettingsModule.Data, Mvp for the free camera's HUD hiding).
- `Features.CameraModule.Contracts` (layer 1; no references): `CameraModule/Contracts/`: `ICameraShakeService`, `ICameraShakeHandle`, `CameraShakeProfile`, so the weapons and the ship shake the camera without referencing the camera module.

## Rules
- The third-person camera (`TPCamera.prefab`, `CinemachineFollow` locked to its target) sits `FollowOffset`
  (0.9, 0.35, -4.4) from the look pivot: 0.9 m to the right since 2026-12-19 (0 → 0.6 on 2026-12-17, 0.6 → 0.9), over the right
  shoulder.
- The look's pitch goes from `Min Pitch` to `Max Pitch` in `CameraCatalog_Default`: -89 / 89 since 2026-12-17 (was
  -70 / 70), almost straight down and up; 90 would lose the yaw.
- `LookInput` collects the mouse for `CameraLookDriver` (since 2026-12-26). The input system adds up the mouse's movement
  within a frame by itself: each event of a frame carries the whole movement so far, so summing the events of a frame
  turned the view too far (10 + 10 px came out as 30) and jerked it on fast turns whenever a frame got two events. The
  same mouse now turns the view less than before. Not changed yet, they still sum the events: the free camera, the
  turret, the telescope, the emote wheel, the held lever.
- The camera does not know about Grab: `IGameCameraService.LookApplied` fires in `PresentNow()` after
  `ApplyLookRig()` and before the brain update; `HeldItemFollowSystem` (Grab) listens to it. The frame order is the
  same as before.
- **Speed widening** (since 2026-12-17): `CameraSpeedWidening` (every frame) widens the view as the local player's
  body moves fast (its own speed, a carrier's carry taken off): from `Speed Widening Start Speed` 8 m/s to `Full Speed`
  30 m/s by up to `Speed Widening Degrees` 18 (10 at first; smoothstep), widening over `Rise Seconds` 0.2 and narrowing back over
  `Fall Seconds` 0.5 (`CameraCatalog`). It goes into `CameraFieldOfViewModel.SpeedWidening`, which
  `CameraFieldOfViewSystem` adds to every camera's field of view; only the player's own view. `VehicleWidening` adds up with it: set by what the player flies in (PlaneModule).
- **Speed lines** (since 2026-12-17): `CameraSpeedLines` (`Scripts/SpeedLines`, every frame) emits thin streaks while
  the local body moves fast (a carrier's carry taken off): born 6-22 m ahead along the flight and 2.5-7 m off its line
  (the middle of the view stays clear), flying back at 0.6 of the body's speed, more and brighter from 10 m/s up to
  30 m/s (90 a second, opacity 0.35 at full). One world-space particle system made from the `SpeedLines` prefab
  (stretched billboards, the additive `SpeedLine` material, faded in and out over each streak's 0.45 s life); numbers
  in `SpeedLinesConfiguration` (Addressables `SpeedLinesConfiguration_Default`). Only the player's own view.
- **View kicks** (since 2026-12-17): `ICameraKickService.AddKick(eulerDegrees, seconds)` (Contracts) is a one-way
  jolt of the view (pitch, yaw, roll; positive pitch looks down): it reaches its full turn in the first 15 % of its
  time and eases back (`CameraKick`). `CameraKickSystem` adds all kicks to the look pivot in `LookApplied`, scaled by
  the player's camera shake setting; kicks end with the gameplay and on a scene load. Used by a dive rock's break.
- **Camera shake goes only through `ICameraShakeService`** (`Features.CameraModule.Contracts`): `AddShake(profile,
  strength)` for a one-shot shake, `BeginShake(profile)` for a continuous one (the handle sets the intensity and
  stops it). `CameraShakeSystem` (CameraModule) applies the sum of all shakes to the look pivot once per frame in
  `LookApplied`, so a seated station's view (the turret's camera point, `BeginFixedView`) shakes too; nothing else
  turns or moves the camera for a shake. The one exception (2026-11-27, on the user's request): the explosions' screen
  shake is ScreenShakeModule's, through the Cinemachine noise of the FP / TP cameras (`CameraShaker`, bound by
  `GameCameraService` when it spawns a camera).

- **Ship view:** `IGameCameraService.BeginShipView(anchor)` / `EndShipView()` (`IsShipView`; an overload takes its own eye offset and
  start pitch and lets the mouse turn it all the way over the top, `OverTheTopLook`, for PlaneModule's plane; `RollShipView` leans it): the pilot's far view of the
  whole ship (`ShipHelmStation` asks for it on the seated owner's peer, around the ship's level `ShipViewAnchor`).
  `ShipCamera` stands on `ShipViewEye`, `CameraCatalog.ShipViewDistance` (35 m) behind a pivot of its own, so the
  player's look stays as it was (in a view that goes over the top it follows the view, `PlayerLookToward`, so the way back is a
  pure move; the camera blends with `IgnoreTarget`); the view cuts in and out (no blend: the long blend jerked), and the helm hides the cut
  behind `ILoadingScreenService.CoverBriefly`; the mouse turns the pivot, which starts behind the
  ship looking `ShipViewStartPitch` (20) down. A follow offset did not turn with the pitch, hence the eye. The shake
  moves the eye, the FP / TP key does nothing, and `LocalPlayerInteraction` aims at nothing (the pilot stands up with
  the jump). A camera chosen meanwhile (a dead player's) is left alone at the end.

- **First-person lock:** `IGameCameraService.SetFirstPersonLock(bool)` (since 2026-12-25, a mini-game's level): the view is FP,
  the FP / TP key does nothing and the third-person lock waits; unlocked, the view from before comes back.
- **Third-person lock:** `IGameCameraService.SetThirdPersonLock(bool)`: while locked the view is TP and the FP / TP key
  does nothing; a FP view it left comes back on unlock (not after a retarget, e.g. a dead player's spectator view). A
  station's view and the ship view are left alone. `ThirdPersonLock` (PlayerBodyModule, on the player prefab) locks it
  on the local player while the body is knocked down (and getting up), emoting or drifting weightless (a jump
  or a fall under gravity does not lock it).

- **Look target (since 2026-12-29):** `CameraLookTarget.Begin(owner, point)` turns the player's look to a point of the world softly and holds it there, the mouse does nothing until `End(owner)`
  (StarTelevisionModule).
- **Look lock:** while any owner holds `CameraLookLockModel` (bound in `CameraModuleInstaller`) the mouse does not turn
  the view (`CameraLookDriver` drops the look input; the cursor stays locked). The Grab module takes it while a held
  control (the throttle lever) is moved by the mouse.

- **First-person view motion:** `CameraViewMotion` (`Scripts/ViewMotion/`) works out a small pose each frame from four
  layers, each its own class: `StrafeTilt` (roll toward a sideways step, walk left → lean left), `IdleBreathing` (a slow
  rise and nod on two periods; it fades as the bob grows), `HeadBob` (a rise and sink per step and a sway per two steps;
  the step phase moves with the distance walked, only on the ground; longer steps and a larger bob toward the run speed)
  and `LookInertia` (the view catches up with a sharp mouse turn, with a lag limit, and rolls into a sideways turn). There is no other place that moves
  the camera for it: `GameCameraService.ApplyLookRig` asks for the pose and `CameraLookRig.Apply(pose)` composes it on
  top of the look (turn after the look's, offset in the look's level frame), so the yaw / pitch, the body and the
  network never see it; the shake still goes on top. It is on only in the local player's own FP view (not TP, a
  station's fixed view, the ship view or the free camera) and fades in and out with it. The numbers are in
  `FirstPersonViewMotionConfiguration` (`FirstPersonViewMotionConfiguration_Default`); no crouch yet, so no crouch bob.

- **Free camera (filming):** while the debug window's View → "Free camera: off / on" (`FreeCameraDebugSystem` in
  DebugModule, so editor / development builds only; off on every launch) sets `FreeCameraModel.IsEnabled` (bound in
  `DataInstaller`) and a local player exists, `FreeCameraSystem` flies the output camera on its own, local only: it
  starts where the view was, WASD along the view, E (Grab) up, Q (Release) down, Shift faster, the wheel changes the
  speed, the mouse turns it (the player's sensitivity and invert Y); moving and turning are smoothed (`CameraCatalog`
  free camera fields). Meanwhile it holds `PlayerControlBlockModel`, `CameraLookLockModel` and hides the HUD
  (`HudVisibilityModel`); `GameCameraService.PresentNow` puts the output camera on the model's pose after the brain
  update; `OwnBodyHider` draws the own body. A free cursor (the debug panel, a window, Tab) stops it.

- **Scripted shot (2026-12-19):** while `CinematicCameraModel.IsActive` (bound in `DataInstaller`; written by DiveModule's
  opening shot) `GameCameraService.PresentNow` lays its pose and field of view over the brain's by `Weight` (1 the shot,
  0 the player's own view, so a shot glides into play without a cut), with the explosions' screen shake still on top;
  `CameraLookDriver` holds the look at `LookYaw` / `LookPitch` (local to the body) and `OwnBodyHider` draws the own body.
  The free camera wins over it. Controls and HUD are the writer's to block.

## Key places
| What | Where |
|---|---|
| Camera objects | all from prefabs in `CameraCatalog` (nothing is added in code): `GameCameraRoot` (the root kept across scenes, with `GameCameraOutput`: the main camera, its audio listener and the Cinemachine brain in manual update with blends in LateUpdate), `CameraLookPivot` (the look pivot with `CameraLookRig`; a new one is made when the old one went down with a player), and the FP / TP / ship camera prefabs. A missing prefab is an error in the console |
| Turning with a carrier | `CameraCarryTurnModel` (bound in `DataInstaller`): the local player's `CarrierRider` adds the yaw its carrier (a moving platform) turned each frame, as drawn; `CameraLookDriver.Tick` adds it to the rig's yaw on every look path, so the view turns with what the player stands on (the player body itself never turns) |
| Turning with a stance (2026-12-17) | `CameraTiltModel` (bound in `DataInstaller`): a world rotation laid over the local player's view, set by GrappleModule's `GrapplePlantTilt` while the player stands on a rock's side; `CameraLookDriver` hands it to the rig (`CameraLookRig.Tilt`), which turns the look's level frame with it, so the rock stays under the feet on screen |
| Fading what is in the way (2026-12-21) | surfaces with the shader `GiveMeTheMoon/View Fade Lit` (the pipeline's Lit with `ViewFade.hlsl`, same properties) break into dots in the third-person view: close to the camera, and in a cone between the camera and the player's body. The rest of the object and its shadow stay whole. `CameraViewFade` (`Scripts/ViewFade`) sends the camera and the body to the shaders as global values after every camera move; off in first person, the free camera and cutscenes. Numbers in `ViewFadeConfiguration_Default`. Nothing pushes the camera (the pull out of a rock of 2026-12-19 was removed): it goes into rocks and the shop freely. **To fade another object** give its material this shader; a shader of its own must call `ApplyViewFade` first in its forward, depth and depth-normals fragments. On it now: the dive's rocks (`DiveRock.mat`, our copy of the pack's material), their crystals, the dive's props (`Global/Packages/PLX/Props01` and `Props02`), the platforms' `FieldRock_*` and the shop's van (`GiveMeTheMoon/Shop Van` in DiveModule, the look of the van's own shader with the fade). GPU time with and without it: the same (8.8 ms, 387 renderers) |
| Camera shake | **only through `ICameraShakeService`** (contracts in `CameraModule/Contracts/`, assembly `Features.CameraModule.Contracts`; core in `CameraModule/Scripts/Shake/`). A shake is one `CameraShakeProfile` asset (degrees, roll share, metres, seconds, frequency, fade power, length scaled by strength); a new source brings its own profile asset, no code in the camera. One-shot: `AddShake(profile, strength)`, one entry per profile in `CameraShakeModel` (bound in `DataInstaller`): a stronger shake of that profile restarts it, a weaker one is ignored while the current one is still stronger, different profiles add up; it fades as (1 - age / length) ^ power and stays in the model at zero (no allocation per hit). Continuous: `BeginShake(profile)` returns an `ICameraShakeHandle` (`SetIntensity` eases over the profile's seconds, `Stop` removes it). `CameraShakeSampler` (pure, tested in `CameraShakeTests`) moves every shake on and sums them (Perlin noise per axis); `CameraShakeSystem` applies the sum to the look pivot in `LookApplied` and clears the model on `CleanupGameplay` / `RestartGameplay` and every scene load. Sources: rock impacts (`ShipImpactCameraShakeSystem`), the minigun (`MinigunFeel`) |

## Player settings
The camera reads the player's settings only through its own models; the appliers in `Scripts/Settings/` are the only
code that reads `SettingsModel` (`Features.SettingsModule.Data`):
- `CameraLookSettingsModel` (bound in `DataInstaller`): mouse sensitivity and invert Y, read by `CameraLookDriver`
  (they were `CameraCatalog` fields before 2026-11-27); `CameraLookSettingsApplier`.
- `CameraFieldOfViewModel` (bound in `DataInstaller`): the first-person field of view; `CameraFieldOfViewSystem` sets it
  on the FP camera and adds `CameraCatalog.ThirdPersonFieldOfViewOffset` (20) for the TP and the ship camera, on a change and on
  every camera that registers (`GameCameraModel.OnCameraRegistered`); `CameraFieldOfViewSettingApplier`. Defaults
  60 / 80 as the prefabs had.
- `CameraShakeModel.StrengthScale`: `CameraShakeSystem` multiplies the summed pose by it (0 = no shake);
  `CameraShakeStrengthSettingApplier` sets it from the screen shake setting (default 50 % = 1x). The turret keeps its
  own look sensitivity (`ShipTurretDefinition`).

## Tests
- `Features.CameraModule.Editor.Tests` (`CameraShakeTests`: a weaker shake of one profile never cuts a stronger one, a stronger one restarts it, two profiles add up, a continuous + a one-shot shake sum, a one-shot fades to zero, a length scaled by strength, the continuous intensity eases over the profile's seconds, stop and clear)
