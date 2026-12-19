# MenuModule — the main menu

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The window
`MenuWindow` (prefab `GameResources/Prefabs/MenuWindow`): the address field, Host / Join (local and Steam), Settings,
Exit (asks through ConfirmDialogModule).

## The asteroids behind the menu (2026-12-19)
`GameResources/Prefabs/MenuAsteroids` in `MenuScene`: 120 rocks, the dive's crystal and plain ones, as plain meshes (no
network, no physics, no shadows). `Background/MenuAsteroidDrift` on its root turns each rock around its own random axis
(4-12 degrees a second) and sways it around its spot (0.4-1.2 m in 9-18 s); the numbers are on the component.
- The menu's camera stands at the origin looking along +Z, and its vertical field of view is the player's setting plus
  20 (70 to 120 degrees), so the rocks are spread for the widest view at 32:9. A narrower view shows fewer, bigger ones.
- On the left, behind the buttons, the rocks are kept small so the text stays readable.
- The scene's two directional lights and its ambient colours are `DiveScene`'s.
- A new look of a dive rock does not come here by itself: the prefab holds the meshes and materials, not the dive's
  prefabs.

## Checked
In Play mode at 16:9 and 32:9.
