# DiveTutorialModule — the first steps after the opening

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-19. Once the dive's opening shot hands the controls back, the player is taught to move between the rocks.
The step follows what the player does now, not a fixed order, so one who falls off or skips ahead is told what fits:

| The player | Step | Lines |
|---|---|---|
| has the crosshair on no rock | `Aim` | [MOUSE] Aim at the rock |
| aims at a rock | `Hook` | [CLICK RMB] Pull closer; [HOLD RMB] Fly there fast |
| only clicked, the rope reels | `HoldToFly` | [HOLD RMB] Fly there fast |
| hangs near a rock, aims at it | `HoldToStand` | [HOLD RMB] Stand on the rock |
| flies to its standing spot | `None` | |
| stands on a rock | `Walk` | Walk on the rock [WASD], in the corner |

The lines say what the hands do (aim, click, hold), to the right of the ring on the rock and move with it; only a step with no marked rock has its
lines in the corner.

**The steps describe the rope's and the rock walk's controls. When those change, change the steps, the rule and the lines
in the same change, or tell the user the tutorial is stale** (rule in the root file).

It ends for the run after `Walk Seconds` of walking over a rock. Out of view, the marker stops at the screen's edge with
an arrow to the side to turn to, without the lines. The ring's picture is `DiveTutorialRing`, a transparent copy of `circle_02` from `Global/Sources`.

## Key places
- `DiveTutorial` (in `DiveScene`, next to `DiveOpening`; ref: it): reads the local player's grapple and stance, waits for
  `DiveOpening.IsOver`, nothing in a run that starts at the shop (`DiveStartConfiguration`). Nothing is shown while the
  controls are blocked. `DiveTutorialStepRule` (pure) picks the step, `DiveTutorialRockFinder` the rock to
  aim at, `DiveTutorialRockAim` tells the rock the rope would hook now (by the rope's own `GrappleAim`).
- `DiveTutorialModel` (`DataInstaller`) → `DiveTutorialHintSystem` puts the corner lines into HintModule's `GuideHintModel`;
  `DiveTutorialMarkerSystem` places the marker each frame (`DiveTutorialMarkerProjection`, pure), drawn by
  `DiveTutorialMarkerView` in LobbyModule's `GameHudWindow.prefab`.
- `DiveTutorialConfiguration_Default`: a row per step (hints, marks the rock) and the numbers.

A new step: `DiveTutorialStep`, a case in `DiveTutorialStepRule`, a `HintType` with its line, a row in the configuration.

## Network
Nothing is synced: each peer teaches its own player. A player who joins or rejoins later gets the tutorial again until
it has walked over a rock; nothing is saved between runs.

## Assembly
`Features.DiveTutorialModule` (layer 7: DiveModule, GrappleModule, HintModule, CameraModule, CharacterMovableModule, Mvp).

## Status and tests
Checked on the host in Play mode, every step of the table. **Not checked with two players.**
`Features.DiveTutorialModule.Editor.Tests`: the step rule, the marker's place and arrow, a definition for every step.
