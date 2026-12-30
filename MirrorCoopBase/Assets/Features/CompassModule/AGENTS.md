# CompassModule — the compass line at the top of the screen

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## What it shows (since 2026-12-30)
A line of ticks at the top middle of the HUD, under the experience bar, that slides as the player turns, with an icon and the metres for each target. No north: in space
it says nothing. All platforms share one up, so the line shows the turn around it, and an arrow tells a target well above or below.
- **Targets (`CompassTargetFinder`):** the shop (lime; the air bubble marked `Is Shop`, hidden inside it), the living crewmates (white), the far
  island (orange) while `DiveIslandMarkModel` has it. Only in a scene with a shop: the dive, not the lobby. Not for the dead, nor in a mini-game's level
  (`PlayerActionLockModel`).
- **Where they stand (`CompassRule`, pure):** the line reaches `Half Span Degrees` 90 to each side; what is farther waits dimmed at the end that is the
  shorter way to turn. Steeper than `Height Arrow Degrees` 15: the up or down arrow. Right overhead or underfoot (`Overhead Degrees` 70 to 85) there is no side
  to turn to, so the mark slides to the middle. The metres count the height too.
- Looking straight up or down the heading is read from the view's right side, so the line does not spin.
- Local to each player, nothing is synced; a joined player sees it at once.
- `CompassPresenter` refreshes on `IGameCameraService.CameraMoved`; `CompassView` is the `Compass` object in `GameHudWindow.prefab` (icons and
  colours per kind there), the ticks are one mesh (`CompassTicksGraphic`). Numbers: `CompassConfiguration_Default`.
- A new kind of target: a value in `CompassMarkKind`, a place in the finder, a look in the view.

## Assembly
`Features.CompassModule` (layer 7; references CameraModule, CharacterMovableModule, DiveModule, MvpModule, OxygenModule, PlayerLifeModule).

## Known limits
- Crewmates look alike: no names. Marks close together overlap.
- Two players not checked.

## Tests
`Features.CompassModule.Editor.Tests` (`CompassRuleTests`): the place on the line, its ends, the height arrow, overhead, the heading while looking up or down.
