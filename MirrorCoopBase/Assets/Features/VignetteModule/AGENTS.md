# VignetteModule — the screen's vignette

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## How it works
- `IVignetteService.Show(VignetteType)` (local to each player): `Default` is the scene's own vignette (the `Vignette` in
  GameCore's `GlobalVolumeProfile`; tune it there), every other type has a URP volume profile with a `Vignette` override
  only. `VignetteService` shows it with one global volume above the scenes' (`VignetteVolume.prefab`, priority 100,
  made on first use, kept across the maps) and turns that volume off for `Default`, so the rest of the scene's look
  (bloom, grading) never changes.
- The change is at once. Cover the screen when it must not be seen (`ILoadingScreenService.CoverBriefly`).
- A new vignette: a value at the end of `VignetteType`, a profile in `GameResources/Profiles` and a preset in
  `VignetteConfiguration_Default` (Addressables `Configurations`, bound in `ConfigurationInstaller`).
- `Telescope`: a round hole with black around it (`rounded`, smoothness 0.03 = a sharp edge, intensity 0.709). URP is
  fully dark where the distance from the centre, in screen heights, times 3 times the intensity is 1, so the hole's
  radius is `1 / (3 * intensity)` = 0.47 of the screen's height. At the default 60 degree view the widest constellation
  (Cetus) reaches 0.43; a guard test in TelescopeModule keeps every one inside.

## Assembly
`Features.VignetteModule` (layer 1; references: Zenject, Unity.RenderPipelines.Core.Runtime); `VignetteModuleInstaller`
is called from `GlobalSceneInstaller`.

## Known limits
- A narrower field of view than the default makes the constellations larger than the hole.

## Tests
- `Features.VignetteModule.Editor.Tests` (`VignetteConfigurationGuardTests`: one preset per type, only the default is the
  scene's own, the others change the vignette only, the volume is global and above the scenes').
