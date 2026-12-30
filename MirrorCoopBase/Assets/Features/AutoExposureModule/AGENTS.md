# AutoExposureModule — the view gets used to the light

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## How it works (since 2026-12-25)
- The picture is darkened when it is brighter than usual (looking into the light) and lightened when it is darker, slowly, like an eye.
- **Off by default** while it is judged in the game: checkbox "Auto exposure" in the debug window's Flight section, for this peer only
  (`AutoExposureModel`, bound in `DataInstaller`; nothing is synced or saved).
- `AutoExposureSystem` asks for it for the main camera only; a camera that draws into a texture is left alone. A new view
  (turned on, another camera) is exposed at once.
- `AutoExposureRenderPass`, before the post-processing, three steps of `AutoExposure.shader`: the brightness into a 32x18 texture (the middle of the view counts most),
  the exposure moved toward what it asks for (one pixel kept from frame to frame), the picture multiplied by it. Nothing is read
  back from the graphics card.
- Tuning, `AutoExposureConfiguration_Default`: `Usual Stops` (the brightness left as it is), `Strength`, `Most Darkened` /
  `Most Lightened` (the limits, in stops), `Counted Range` (how much a very bright or dark point weighs, so a laser does not pull
  the picture), `Darken Speed` / `Lighten Speed`.

## Assembly
`Features.AutoExposureModule` (layer 2; DebugModule.Contracts, Zenject, URP); `AutoExposureModuleInstaller` is called from
`GlobalSceneInstaller`.

## Known limits
- The effect is weak in the dive: with the background light on most views measure -3.1..-3.9 stops, so the picture changes by about
  0.3 stops at most (host's Play, 2026-12-25). With the background light off the views measure -4.4..-5.1 and are lightened to the limit.
- Not judged by eye in motion yet; the laser and explosions were not measured.

## Cost
About 0.1 ms a frame at 1920x1080 in the editor (3.33 -> 3.40 ms for the whole picture, 2026-12-25).

## Tests
- `Features.AutoExposureModule.Editor.Tests` (`AutoExposureConfigurationGuardTests`: off at the start, the shader has its three
  steps, the limits stay gentle).
