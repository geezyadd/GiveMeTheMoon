# MenuModule — the main menu

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The window
`MenuWindow` (prefab `GameResources/Prefabs/MenuWindow`): Host, Settings, Exit (asks through ConfirmDialogModule).
- **Host** (Steam) opens `RunSlotsWindow` (`Scripts/RunSlots`, since 2026-12-28): four slots of saved runs, each with
  Continue and New game / Overwrite (asks first); the choice starts hosting at once.
  Esc or Back closes it. The saves are [RunSaveModule](../RunSaveModule/AGENTS.md)'s.
- There is no Join: friends join by the Steam invite.
- **Debug: local network** (`MenuDebugPanel`, only in the editor and development builds) opens the address field with the
  local Host and Join. Such a run is not saved. Tests host this way (`MenuSessionViewBase.OnHostClicked`).

`SideShade`, the window's first child (since 2026-12-27): a dark fade from the left edge (`Textures/MenuSideShade`, 1200
units wide, its strength is the Image's alpha) that keeps the texts readable over the light behind the rocks.

## The view behind the menu (2026-12-27, a trial)
`GameResources/Prefabs/MenuBackdrop` in `MenuScene` is one real frame of the dive, rebuilt from its data and standing where
it stood in the dive (the same coordinates as `DiveScene`): the field of the run of 2026-12-26 23:01, second 450 (seed
1330577168, three players), without the player, the start platform and the rocks the crew had already broken.
- Plain meshes only: no network, no physics, no shadows. `Near` (within 130 m of the camera) sways a little by
  `MenuAsteroidDrift` on the root (0.15-0.5 m, no spin, so the picture stays as it is), `Far` and `Giants` (the planet's
  remains) stand still. The near props' turns are matched to the screenshot: in the dive they spin at random.
- `Camera` with `Background/MenuBackdropCamera`: holds the menu's camera on its pose with its own vertical field of view, 99.2
  degrees, through `CinematicCameraModel`; the player's setting does not change the menu's picture. It lets go when the
  menu's scene goes. To change the shot, move this object.
- `Materials/Backdrop`: the dive's rock materials with the veins and tints written in (in the dive code sets them).
- The key light of `MenuScene` is turned as in `DiveScene`, or the light and the giants would not match. The look and the
  vignette are the shared `GlobalVolumeProfile`, as on the maps.
- Things reach the sides at 32:9.
- The television that stands in front of it and is clicked is not part of the backdrop: [MenuSkitModule](../MenuSkitModule/AGENTS.md).

## The asteroids that were behind the menu (2026-12-19)
**Off in `MenuScene` since 2026-12-27**, kept until the new view is decided on.

`GameResources/Prefabs/MenuAsteroids` in `MenuScene`: 120 rocks, the dive's crystal and plain ones, as plain meshes (no
network, no physics, no shadows). `Background/MenuAsteroidDrift` on its root turns each rock around its own random axis
(4-12 degrees a second) and sways it around its spot (0.4-1.2 m in 9-18 s); the numbers are on the component.
- They were laid out for a camera at the origin looking along +Z with the player's field of view setting plus
  20 (70 to 120 degrees), so the rocks are spread for the widest view at 32:9. A narrower view shows fewer, bigger ones.
- On the left, behind the buttons, the rocks are kept small so the text stays readable.
- The scene's ambient colours are `DiveScene`'s, and so is the light behind the rocks
  (`BackdropSunRays`, since 2026-12-27; see [DiveModule](../DiveModule/AGENTS.md)).
- A new look of a dive rock does not come here by itself: the prefab holds the meshes and materials, not the dive's
  prefabs.

## Checked
In Play mode at 16:9 and 32:9.
