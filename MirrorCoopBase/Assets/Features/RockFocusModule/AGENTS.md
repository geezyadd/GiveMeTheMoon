# RockFocusModule — the view focuses on the rock the player drills

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## How it works (since 2026-12-25)
- While the local player drills the rock it stands on (`PlayerGrapple.IsStandingOnRock` and a drill bite not longer than
  `Keep Seconds` ago, `DrillingWatch` over `LocalDrillBiteModel`), what is behind the rock is blurred. After the drilling the blur
  goes away smoothly in `Release Seconds`.
- **Off by default** while it is judged in the game: checkbox "Rock focus" in the debug window's Flight section, for this peer only
  (`RockFocusModel`, bound in `DataInstaller`; nothing is synced or saved).
- The blur is URP's own `DepthOfField` in the Gaussian mode: `RockFocusVolume` shows one global volume (`RockFocusVolume.prefab`,
  priority 110), made on first use. It starts at `Nearest Start`, or behind the far side of a rock that reaches farther
  (`FocusedRock`, `RockFocusDistance`), and comes and goes by its far end moving in from far away.
- Tuning: `RockFocusConfiguration_Default`; how strong the blur is: `Max Radius` in `RockFocusProfile` (0.5). At 1.5 stars and small
  crystals turned into squares; a blur of our own before the transparent things was tried and refused: far lights stayed sharp.

## Assembly
`Features.RockFocusModule` (layer 7: GrappleModule, CharacterMovableModule, CameraModule, WeaponModule.Contracts,
DebugModule.Contracts, Mirror, URP); `RockFocusModuleInstaller` is called from `GlobalSceneInstaller`.

## Known limits
- The blur goes by depth only: another rock as near as the drilled one stays sharp, and sparks and fire, which have no depth of
  their own, are blurred where the background behind them is.
- A `DepthOfField` in the scene's own profile (`GlobalVolumeProfile`) shows whenever this volume is off.

## Cost
About 0.3 ms a frame at 1920x1080 in the editor (4.13 -> 4.41 ms, 2026-12-25, measured at Max Radius 1.5), only while it is seen.

## Tests
- `Features.RockFocusModule.Editor.Tests`: `RockFocusDistanceTests` (the depths), `RockFocusConfigurationGuardTests` (off at the
  start, the volume changes the depth of field only, the numbers are positive).
