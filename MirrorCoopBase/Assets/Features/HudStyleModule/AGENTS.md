# HudStyleModule — the shared look of the HUD

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The look (since 2026-12-27)
The HUD follows the ship's bar (`DiveShipBar` in `GameHudWindow.prefab`): white icons, Poppins captions, a thin line with a
soft glow, no frames and no cartoon borders. It was picked over a dark plate and a ring; until then the abilities and the drill were the shop
tree's bordered tiles, the air a framed bar and the crystals a green diamond.

- `HudLine`: a thin line of one colour with a share, filled from the left: a dim track, the fill and its glow. Used by the air
  (`OxygenView`), the pocket (`DiveCrystalCounterView`) and the abilities (`AbilitySlotView`); the drill has a full white
  one (`InventorySlotView.prefab`).
- Behind an icon lies a soft dark shade (`Tile_Glow` tinted dark), so that a white icon is seen on bright rocks.
- Icons on the HUD are white; the drill's is swapped for a white one in `InventorySlotView` (`White Icons`).

## Assembly
`Features.HudStyleModule` (layer 1; references UnityEngine.UI). No tests.
