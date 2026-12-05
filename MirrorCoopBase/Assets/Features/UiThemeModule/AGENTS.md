# UiThemeModule — the menus' look

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## Status (2026-12-05)
The main menu, pause, settings (with its elements), the confirm popup, the shop and the voice volume rows use the
purple theme: dark panels with the pack's thin frame and accent corner details, hollow framed buttons whose highlight
sweep lights up on hover / selection, Poppins texts (TextMeshPro). Sprites and fonts are in
`Assets/Global/Packages/SlimUI/ModernMenu` (trimmed). The pack's SDF fonts are ASCII only: `LiberationSans SDF -
Fallback` is their fallback for other letters (Cyrillic).

## Assembly
- `Features.UiThemeModule` (layer 1; references: UnityEngine.UI, Unity.TextMeshPro):
  - `UiTheme` (ScriptableObject, `GameResources/UiTheme_Purple.asset`): the colours by `UiThemeRole`, the fonts, the
    button and tab colour blocks (a tab's disabled colour is its highlighted one: the open settings tab is
    non-interactable and still looks selected);
  - `ThemedGraphic`: on a prefab piece, says which role it has (`_role`, `_isBold`, `_keepColor` for a colour code
    sets, e.g. the shop price); `Apply(theme)` sets its colour / font / button colours. One role per object: a button's
    frame is its "Frame" child.
- `Features.UiThemeModule.Editor` (editor only):
  - `UiThemeApplier`: Tools/UI/Apply UI theme recolours every prefab under `Assets/Features` that has `ThemedGraphic`
    marks; change the theme asset, then run it;
  - `UiThemeKit`: building blocks for editor scripts that make or restyle a window: `NewText`, `ConvertText` (legacy
    `Text` → TMP), `StyleButton` / `NewButton`, `StylePanel`, `Underline`, `StyleSlider`, `StyleToggle`.

## Notes
- Poppins has a tall line: a TMP text with Ellipsis / Truncate and a rect lower than the line shows nothing. The kit
  uses Overflow; give a title enough height.
- The frame sprites have a filled centre: frames use `fillCenter = false`.
