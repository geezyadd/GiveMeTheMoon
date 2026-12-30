# NewYearModule

The New Year look: a decorated tree at the trader's in the dive and a hat in place of the player's cap. One checkbox,
"New Year" in the debug window (section Flight), turns both on and off; on from the start (2026-12-28). The host's choice
is the whole crew's.

| Class | What it does |
|---|---|
| `NewYearModel` | whether it is on, on this peer; bound in `DataInstaller` |
| `NewYearSync` | on `DummyPlayer`: carries the host's choice to the other peers, in the lobby and in a run; one who joins later has it at once |
| `NewYearLook` | shows the festive objects or the usual ones: on `DummyPlayer`, `CustomizationPreviewRig` and `NewYearTree` |
| `NewYearDebugSystem` | the checkbox (editor and development builds only; without it the look stays on) |

- **The hat** (`New Year Hat` beside `Courier Cap` under the hero) is skinned to the hero's own bones. It is also in the lists of
  `OwnBodyHider` and `PlayerBodyFlash`. Whole objects are switched, not the renderers, whose own switches belong to
  `PlayerLifeBody` and `PlayerRagdollBody`.
- **The plane's pilot** (`PlanePilotFigure`) has both and copies which one the body wears.
- **The hat's colours are its own**: the suit colour does not paint it.
- **The tree** stands in `DiveScene` at (9.2, -0.34, -1.8), between the trader's nose and the radio tower, with a capsule collider.
  `NewYearTree.shader` is the pack's shader with a DepthNormals pass added: without it the space haze makes the tree see-through.
- The other heroes (the menu's programmes, the toy televisions) keep the cap.
- The models are in `Assets/Global/Packages/PLX/ChristmasFir` and `NewYearHat` (the packs' editor installers are left out).

Tests: `NewYearLookTests` (the hat's bones, the tree's depth pass, the model). Checked in Play mode on the host only; a second player
is not checked.
