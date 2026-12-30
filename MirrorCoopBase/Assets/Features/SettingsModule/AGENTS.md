# SettingsModule

The player's settings of this machine (local, not networked): video, controls, gameplay. Built 2026-11-27.

## Assemblies
- `Features.SettingsModule.Data` (layer 1, no module references): definitions, catalog, model, keys.
- `Features.SettingsModule` (layer 2; Zenject, URP, Mvp, UI, Input, UniTask, SettingsModule.Data,
  SavingSystemModule.Contracts): the video appliers, the
  settings window and its service (`SettingsModuleInstaller`, called from `GlobalSceneInstaller`; the window is
  registered in `WindowsModuleInstaller`).

## Data
- A setting is one `SettingDefinition` asset (key, label, default) of one kind:
  - `ToggleSettingDefinition`: on / off;
  - `SliderSettingDefinition`: minimum, maximum, step, value text format; the value is in the units the player sees
    (50 for 50 %), the module that applies it converts; `Normalize` clamps and snaps to the step;
  - `ChoiceSettingDefinition`: a fixed list of `SettingChoiceOption` (id + label), the value is the option id;
  - `ResolutionSettingDefinition`: a choice whose options are the display's resolutions, built at runtime; the id is
    `<width>x<height>`, empty (the default) keeps the resolution the game started with.
  - A module may add its own kind by subclassing `ChoiceSettingDefinitionBase` when its options come from that module
    (VoiceModule's `MicrophoneSettingDefinition`: the recording devices).
- `SettingsCatalog` (`SettingsCatalog_Default`, Configurations group, bound in `ConfigurationInstaller`) lists every
  setting; the assets are in `GameResources/Configurations/Definitions/`.
- `SettingsModel` (plain class, bound in `DataInstaller`) holds the current value of every setting, starting from the
  defaults: `GetToggle / GetSlider / GetChoice`, `SetToggle / SetSlider / SetChoice` (a slider value is normalized, an
  unknown choice option throws), `ResetToDefault`, `OnValueChanged(key)` only on a real change.
- `SettingKeys` holds the keys the modules that apply settings read by.
- **Saves** (`Scripts/Saving`, through SavingSystemModule's `ISaveService`): `SettingsSaveSystem` runs first among
  GlobalScene's initializables (execution order -100 in `SettingsModuleInstaller`): it calls `LoadFiles` (it is the
  save service's first caller; move that to a shared startup step when a second module saves) and
  `SettingsSaveStore.Load` writes the saved values into the live model before the appliers apply them. One ID
  `settings` in the file `settings.sav` (`SettingsSaveData`: toggles, sliders, choices by key). A value that no
  longer fits (removed key, other kind, gone option) keeps its default; an unreadable save keeps every default. The
  settings window saves after Apply and again when a display change is kept or reverted.

## Settings now
| Key | Kind | Default |
|---|---|---|
| `video.window_mode` | choice: `fullscreen_window` / `exclusive_fullscreen` / `windowed` | `fullscreen_window` |
| `video.resolution` | resolution | empty (as started) |
| `video.vsync` | toggle | on |
| `video.fps_limit` | choice: `30` / `60` / `120` / `144` / `unlimited` | `unlimited` |
| `video.shadow_quality` | choice: `off` / `low` / `medium` / `high` | `medium` |
| `video.anti_aliasing` | choice: `off` / `2x` / `4x` / `8x` | `4x` |
| `video.render_scale` | slider 50–100 %, step 5 | 100 |
| `video.ambient_occlusion` | choice: `off` / `fast` / `full` | `fast` |
| `video.dynamic_resolution` | toggle | on |
| `video.model_detail` | choice: `low` / `medium` / `high` | `high` |
| `video.texture_quality` | choice: `half` / `full` | `full` |
| `video.field_of_view` | slider 50–100, step 1 | 60 |
| `controls.mouse_sensitivity` | slider 0.05–0.5, step 0.01 | 0.18 |
| `controls.invert_y` | toggle | off |
| `gameplay.screen_shake` | slider 0–100 %, step 5 | 50 (today's strength) |
| `gameplay.nameplates` | toggle | on |
| `audio.master_volume` | slider 0–100 %, step 5, applies instantly | 100 |
| `audio.music_volume` | slider 0–100 %, step 5, applies instantly | 100 |
| `audio.sfx_volume` | slider 0–100 %, step 5, applies instantly | 100 |
| `audio.microphone` | microphone (VoiceModule): "System default" + the connected recording devices, applies instantly | empty (system default) |
| `audio.microphone_threshold` | slider -70–-20 dB, step 1, applies instantly; the row also shows the microphone's level (VoiceModule) | -45 |

The defaults are what the game had before the settings, so with the defaults it looks and plays the same,
but for the two savings of 2026-12-30: ambient occlusion was `full`, dynamic resolution did not exist.

### Graphics presets (since 2026-12-30)
Potato / Low / Medium / High / Ultra, the first row of the Graphics tab: `GraphicsPreset` entries in
`VideoSettingsConfiguration_Default`, each the values of shadow quality, MSAA, ambient occlusion, model detail, textures
and render scale. A preset is not a setting and is not saved: the row (`GraphicsPresetPresenter`) writes its values into the
draft and shows the preset the draft matches, "Custom" when none. High = the defaults (a test keeps the defaults a preset).
A new setting that trades looks for speed goes into `GraphicsPreset` (`WriteTo`, `Matches`).

Measured on the host in the editor (RTX 4060, 2560x1248, by the shop):
| Preset | Ambient occlusion | GPU ms | Main thread ms | Batches |
|---|---|---|---|---|
| Potato | off | 2.9 | 11.2 | 541 |
| Low | off | 4.9 | 12.3 | 745 |
| Medium | fast | 5.3 | 12.0 | 979 |
| High | fast | about 5.4-6.4 | about 12-13 | about 1 010 |
| Ultra | full | 6.2 | 12.8 | 1 576 |

(One later run than the first numbers, everything in it about 0.5 ms slower; with `full` High had 1 522 batches.)

Ambient occlusion `full` has the whole scene drawn once more for the normals; `fast` makes them from the finished frame's
depth at half size and is laid over the frame: a third fewer batches (1 520 -> 1 010). On an RTX 4060 the GPU time differs by
less than the measurements do (5.8-5.9 against 5.4-6.4 ms), the gain is meant for weak cards and processors. By the shop the
three options look nearly the same (mean brightness within 1.5 of 255).

### Dynamic resolution (since 2026-12-30)
Not part of a preset. `RenderScaleSettingsApplier` reads the video card's frame time (`FrameTimingManager`; a release build has it
only with the Player setting `Frame Timing Stats`, on now) and `DynamicResolution` lowers the render scale by steps of 5 % to 60 % while
the card is over the time of 60 FPS (or of a lower FPS limit of the player's), then raises it step by step to the player's own.
A processor that is late does not lower it. Numbers: `Dynamic Resolution` in `VideoSettingsConfiguration_Default`. Checked in
the editor by asking for 300 FPS: 100 -> 60 %, GPU 5.9 -> 4.4 ms, back at 100 % afterwards; at 60 FPS an RTX 4060 stays at 100 %.

Not checked: a weak computer, a build. The first launch starts at High on any computer.

## Appliers
Each applier only subscribes to `SettingsModel` and changes its own thing, applies the current value at startup
(GlobalScene, before the menu) and on every change; none knows the window or another applier. They live in the
module they change:
| Settings | Applier | Where |
|---|---|---|
| window mode, resolution | `DisplayModeSettingsApplier`: `Screen.SetResolution`; an empty or unsupported resolution keeps the startup one | SettingsModule (`Scripts/Video`) |
| VSync, FPS limit | `FrameRateSettingsApplier`: `QualitySettings.vSyncCount`, `Application.targetFrameRate` (ignored by the engine while VSync is on); the startup values come back on dispose | SettingsModule |
| shadows, MSAA | `RenderPipelineSettingsApplier`: on a runtime copy of the URP asset set as the quality level's pipeline (changing `PC_RPAsset` itself in the editor would write the asset file); the project's asset comes back on dispose. Shadows "off" = shadow distance 0 (`supportsMainLightShadows` has no public setter). `PC_RPAsset` itself keeps `Normal Bias` 0 and `Depth Bias` 0.5 since 2026-12-20 (was 0.5 and 0.1): the normal bias pulls every face inward, so models with hard edges, the hero first of all, cast shadows full of holes | SettingsModule |
| ambient occlusion | `AmbientOcclusionSettingApplier`: every game camera draws with the option's renderer in the URP asset's list: full `PC_Renderer` (0), off `PC_Renderer_NoAmbientOcclusion` (1), fast `PC_Renderer_FastAmbientOcclusion` (2) in `Assets/Settings`. The last two are copies of the first that differ only in the feature: change all three. Renderers of their own so that a build keeps the shaders of all | SettingsModule |
| render scale, dynamic resolution | `RenderScaleSettingsApplier` on the copy of the URP asset that `RenderPipelineSettingsApplier` makes (`IRuntimeRenderPipelineAsset`) | SettingsModule |
| model detail, textures | `DetailSettingsApplier`: `QualitySettings.lodBias` (1 / 1.5 / 2) and `globalTextureMipmapLimit`; the startup values come back on dispose. Low detail also hides small far rocks twice as near | SettingsModule |
| field of view, mouse sensitivity, invert Y, camera shake | `CameraFieldOfViewSettingApplier`, `CameraLookSettingsApplier`, `CameraShakeStrengthSettingApplier` | CameraModule (see its file) |
| screen shake (explosions) | `ScreenShakeStrengthSettingApplier` | ScreenShakeModule |
| player names | `NameplateSettingApplier` | PlayerProfileModule |
| volumes | `AudioVolumeSettingsApplier`: each slider is the volume of an FMOD bus | AudioModule (see its file) |
| microphone | `MicrophoneSettingApplier`: `DissonanceComms.MicrophoneName` | VoiceModule (see its file) |

`VideoSettingsConfiguration` (`VideoSettingsConfiguration_Default`, bound in `ConfigurationInstaller`) says what the
video options mean: window modes, MSAA samples, shadow levels (off: distance 0; low: 1024, 30 m, 2 cascades; medium =
the project's 2048, 50 m, 4 cascades; high: 4096, 80 m, 4 cascades), LOD biases, texture sizes, the graphics presets, the "unlimited" FPS option.

The screen shake slider is a multiple of its default: `SliderSettingDefinition.ScaleToDefault` / 
`SettingsModel.GetSliderScaleToDefault` (50 % = 1x, 100 % = 2x, 0 = off).

## Settings window (`Scripts/UI`)
- `SettingsWindow` (prefab `GameResources/Prefabs/SettingsWindow`, Windows group) is opened through
  `ISettingsWindowService` by the main menu (`MenuSettingsView` button in `MenuWindow`) and the pause menu
  (LobbyModule). Esc asks it to close (`SettingsWindowEscapeSystem`).
- The window edits a draft: `SettingsDraftModel` (bound in `DataInstaller`) is a second `SettingsModel`; it takes the
  live values when the window opens. Apply copies the draft into the live model (the appliers react), Cancel takes
  the live values back, Reset tab writes the open tab's defaults into the draft. Apply is clickable only while the
  draft differs.
- A definition with `AppliesInstantly` (the volumes) skips Apply: every change of its draft value goes straight into
  the live model and the save, so it never counts as an unapplied change.
- Back / Esc with unapplied changes shows the "unapplied changes" popup: Save applies and closes, Cancel drops the
  changes and closes, Esc goes back to the window.
- A window mode or resolution change asks "Keep these display settings?" (`DisplaySettingsConfirmation`): without
  Keep within `SettingsWindowConfiguration.DisplayConfirmSeconds` (15) the old values come back into the live model
  and the draft.
- Rows: base prefabs in `Prefabs/Elements` (`SettingToggle`, `SettingSlider` with its value text, `SettingChoice` with
  < value >, `SettingHeader`, `SettingsTabButton`); each setting is a prefab variant in `Prefabs/Settings` that only
  sets its definition, dropped into its tab's container in the window. A row's presenter shows the draft value and
  writes the player's change into the draft. The window finds a tab's settings (for Reset tab) from the rows under
  the tab's container. The Video tab has the window, the frame rate and the field of view, the Graphics tab the presets and
  what they set. The Audio tab has the three volume rows, the microphone row and its threshold.
- New setting in the window: a variant of the base row with the definition, dropped into the tab's container.

## Keyboard / gamepad navigation (`Scripts/UI/Focus`)
Built on `FocusablesService` / `WindowFocusSystem` (MvpModule), which had no elements before:
`SelectableFocusableElement` (on every button, toggle and slider of the settings and pause windows) is a window's
`IFocusableElement`. While its window is not the focused one, uGUI navigation does not reach it (navigation mode
None; the mouse still works); when the window gets the focus, `DefaultElementSelection` selects the element marked
default (the first Video row, Continue) in the UI event system. Arrows / WASD / the gamepad stick and d-pad move
between controls, Enter / the gamepad's south button press them, left / right move a selected slider (the default
actions of `InputSystemUIInputModule`). Checked in the editor only through selection; a real gamepad was not tried.
Known limits: a popup's buttons are not selected when it shows; Esc is the keyboard only (`UiMap.CloseWindow` has no
gamepad binding), so a gamepad cannot open the pause menu.

## New setting
A definition asset in `Definitions/`, an entry in `SettingsCatalog_Default`, a key in `SettingKeys` if a module reads
it.

## Tests (`Features.SettingsModule.Editor.Tests`)
- `SettingsModelTests`: defaults, change events only on a real change, slider clamp and step, choice options, reset of
  one setting, wrong kind / unknown key / duplicate key.
- `SettingsModelTests` also: scale to default, `ResolutionOptionId`, copying the values of another model.
- `VideoSettingsGuardTests`: every window mode, MSAA, shadow and FPS option of the definitions means something in
  `VideoSettingsConfiguration`.
- `VideoSettingsGuardTests` also: every preset can be written and matches only itself, the defaults are a preset.
- `DynamicResolutionTests`: a late card lowers the scale, it comes back, keeps to its limits and does not swing.
- `SettingsSaveStoreTests`: a save round trip through the real save service (temporary folder), no save, values
  that no longer fit, a corrupt file.
- `SettingsCatalogGuardTests`: the catalog asset at its address has no empty entries, unique keys, labels, a
  definition for every `SettingKeys` key, slider defaults in range and on a step, choice defaults among the options.
