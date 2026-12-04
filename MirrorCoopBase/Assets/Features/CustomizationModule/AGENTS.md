# CustomizationModule — the hero's skin and suit colours

A player picks the hero's skin and suit colours at the mirror in the lobby; everyone sees them, a rejoin keeps them
and the next launch starts with the last pick. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules,
module map). Change this module's description here, not in the root file.

## Assemblies
- `Features.CustomizationModule.Data` (layer 1; NetworkModel, Mirror, Zenject): the generated per-player
  `PlayerAppearance` model (definition `NetworkModelModule/GameResources/Definitions/PlayerAppearance.asset`, atomic,
  `Scope = PerPlayer`; fields `SkinColor`, `SuitColor`, `IsChosen`), installed by `DataInstaller`.
- `Features.CustomizationModule` (layer 6; Data, NetworkModel, Mirror, Zenject, PlayerBodyModule, GrabModule,
  MvpModule, SettingsModule (window navigation), SavingSystemModule.Contracts, UniTask, InputModuleRalization,
  InputModule, Unity.InputSystem, CameraModule, GameFlowStateMachineModule, UnityEngine.UI, Steamworks.NET,
  Game.Connection (the Steam id in a player key)). Installer
  `CustomizationModuleInstaller` (GlobalScene); the local models are bound in `DataInstaller`, the palette in
  `ConfigurationInstaller`, the window in `WindowsModuleInstaller`.
- Tests: `Features.CustomizationModule.Editor.Tests`.

## How it works
- **Palette** (`CustomizationPaletteConfiguration_Default`, Addressables `Configurations`): skin and suit swatch lists,
  the default colours (the hero's authored 0.906 grey, also the first swatch of each list), the swatch match tolerance
  and the send interval of a dragged slider (0.1 s). `CustomizationPaletteConfigurationValidator` fails the startup on
  an empty list or a see-through colour.
- **Local pick** (`LocalAppearanceModel`): this peer's own colours. `AppearanceSaveSystem` fills it at startup from
  the save (`AppearanceSaveService`: id `customization.appearance` in `customization.sav`, read from the save service's
  memory; `SettingsSaveSystem` runs `LoadFiles` earlier in GlobalScene) or, for a fresh profile, from the palette
  defaults, and saves it when the window closes with a change (and at shutdown).
- **Network** (`PlayerAppearance` on `DummyPlayer`, the bridge of the `PlayerAppearance` model, ref `PlayerBodyColors`):
  the owner wears its local pick at once and sends it with `CmdChangeColors` on joining (`OnStartLocalPlayer`) and on
  every change, at most once per send interval while a slider is dragged; the server's `PlayerAppearanceService`
  makes the colours valid (`AppearanceColorRule`: 0..1, opaque, a NaN / infinite colour becomes the palette default)
  and writes them with `ServerSetState` (`IsChosen = true`). Every other peer paints that player from the synced model
  (on spawn, on change, on late join: `OnStartClient` paints the snapshot). The model is keyed by the player key, so a
  rejoin gets the colours the server kept until the client sends its own again. A model never chosen
  (`IsChosen == false`) leaves the authored look. The owner never paints from the synced model, so a server echo of an
  older drag step cannot pull its preview back.
- **Steam avatar on the chest** (`PlayerSteamPortrait` on `DummyPlayer`, called by `PlayerAppearance` on client start /
  stop): every peer reads the player's Steam id from the synced player key (`ConnectionPlayerIdentityService
  .TryGetSteamId`: `steam:<id>`, also with a duplicate suffix) and loads the large avatar from its own Steam client
  (`SteamAvatarService`, GlobalScene: cache per Steam id, `AvatarImageLoaded_t` for one not downloaded yet). Nothing
  is sent over the network. The avatar replaces `Hero_PICTURE`'s base map on the `Body` slot through a property
  block, stretched over the plate's UV rect (0.008, 0.069, 0.985 × 0.87). Without Steam on this peer, or for a
  direct-IP key (`client:`), the authored picture stays. `ChestPicturePainter` does the swap for both the player and
  the window's preview: `CustomizationPresenter` requests this peer's own avatar (`TryGetLocalSteamId`) and the view
  puts it on the preview hero's chest.
- **Mirror** (`GameResources/Prefabs/CustomizationMirror`, placeholder frame + glass, `Interactable` layer, outline,
  `Tooltip_CustomizationMirror`; one in `LobbyScene` on the main island at (1.5, -0.04, 5.2), facing the spawn):
  `CustomizationMirror` opens `CustomizationWindowModel` in `OwnerUse` (nothing is sent to the server) and closes it
  when the mirror goes (`OnStopClient`).
- **Window** (`CustomizationWindow`, prefab `GameResources/Prefabs/CustomizationWindow`, Addressables `Windows`):
  `CustomizationWindowSystem` opens it while the model is open, with the movement map off and a free cursor; Esc
  (`CloseWindow`), the close button and the end of the session close it (`PauseMenuEscapeSystem` lets Esc close it
  first). `CustomizationPresenter` shows both palettes (`ColorPickerSection` spawns a `ColorSwatchButton` per colour),
  marks the current swatch (`PaletteSwatchService`; none for a custom colour) and turns swatch clicks and the hue /
  saturation / value sliders into `LocalAppearanceModel` changes.
- **Hero preview** (`GameResources/Prefabs/CustomizationPreviewRig`, `CustomizationPreview`): a bare `Hero_v1` (no
  ragdoll, network or physics; `PlayerAnimator` idle), its own camera (solid transparent clear, far clip 10 m, no
  post-processing) and point light. `CustomizationView` spawns it at (0, -5000, 0) when the window is shown and
  destroys it when hidden; the rig makes a 512×768 render texture in `Awake` and releases it on destroy. The window's
  `HeroPreview` RawImage (between the two sections) shows it; the view paints it with `BodyColorPainter` from the shown
  skin / suit choice, and a horizontal drag on the image (`PreviewDragArea`) turns the hero. The rig stays on the
  Default layer: nothing else is within 10 m of it. The sliders and the close button carry
  `SelectableFocusableElement` (the skin hue slider is the default one); the spawned swatches keep uGUI's automatic
  navigation.

## Tests (`Features.CustomizationModule.Editor.Tests`)
- `AppearanceColorRuleTests`: clamp, opaque, NaN / infinite to the fallback.
- `PlayerAppearanceServiceTests`: valid colours written as chosen, out-of-range clamped, broken ones become the
  defaults.
- `PaletteSwatchServiceTests`, `LocalAppearanceModelTests`.
- `AppearanceSaveServiceTests`: a round trip through the real save service (temporary folder), no save.
- `AppearanceSaveSystemTests`: fresh profile = defaults, a saved pick comes back, saved on close only after a change.
- `CustomizationPaletteGuardTests`: the palette at its address passes the validator, the defaults are swatches, an
  empty palette fails.

## Known limits
- The hue slider has a plain track (no colour gradient).
- The preview's renderer list is set by hand from `Hero_v1`; refill it if the model gets new meshes.
- Checked in Play mode on a host only (window, palette, custom colour, Esc, save and restore after a restart); the
  remote paint path (another peer, late join, rejoin) is covered by code review and the existing two-player test's
  join / rejoin, not by a colour check in it.
