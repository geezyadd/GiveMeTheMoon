# DiveTutorialModule — the first steps after the opening

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-19. Once the dive's opening shot hands the controls back, the player is taught to move between the rocks.
The step follows what the player does now, not a fixed order, so one who falls off or skips ahead is told what fits:

| The player | Step | Lines |
|---|---|---|
| has the crosshair on no rock | `Aim` | [MOUSE] Aim at the rock |
| aims at a rock | `Hook` | [HOLD RMB] Fly there fast |
| hooked, before the plant | `HoldToFly` | [HOLD RMB] Fly there fast |
| hangs near a rock, aims at it | `HoldToStand` | [HOLD RMB] Stand on the rock |
| flies to its standing spot | `None` | |
| stands on a rock | `Walk` | Walk on the rock [WASD]; Jump off [Space], in the corner |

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
  aim at, `DiveTutorialRockAim` tells whether the rope would hook that very rock now (by the rope's own `GrappleAim`; another rock under
  the crosshair, such as one far off in the field, does not move the marker).
- `DiveTutorialModel` (`DataInstaller`) → `DiveTutorialHintSystem` puts the corner lines into HintModule's `GuideHintModel`;
  `DiveTutorialMarkerSystem` places every marker (rock, platform, place of death) on `IGameCameraService.CameraMoved`, never in a
  `LateTick`: the camera moves after it and the marker would shake a frame behind (`DiveTutorialMarkerProjection`, pure, no jump at the
  screen's edge). One no longer needed fades for `Marker Fade Seconds` 0.4 (`DiveTutorialMarkerFade`, pure). Drawn by
  `DiveTutorialMarkerView` in LobbyModule's `GameHudWindow.prefab`.
- `DiveTutorialConfiguration_Default`: a row per step (hints, marks the rock) and the numbers.

A new step: `DiveTutorialStep`, a case in `DiveTutorialStepRule`, a `HintType` with its line, a row in the configuration.

## Network
Nothing is synced: each peer teaches its own player. A player who joins or rejoins later gets the tutorial again until
it has walked over a rock; nothing is saved between runs.

## Gathering on the platform (2026-12-20)
Once the first player alive is within `Gathering Start Distance` (300 m) of `DivePlatform`, the whole crew is called onto
it and waits for everyone. `Scripts/Gathering`:
- `DiveGathering` (on `DiveAsteroidField` in `DiveScene`, the bridge of the shared synced model `DiveGathering`: phase,
  on the platform, crew): the server counts its living bodies there (`DivePlatformPresence`: in the platform's
  `OverboardArea` and not drifting). All of them there together for `Gathering Together Seconds` (1 s) = `Gathered`, for
  the rest of the run (`DiveGatheringRule`). It starts only after the opening; not in a run that starts at the shop. Dead
  players are not waited for. `Gathered` lets go of every rope and starts DiveModule's `DiveShopArrival`: the shop flies in.
- `DiveGatheringGuide` (next to it): each peer marks the platform ("Get to the platform", the same ring and edge arrow)
  for its own player only once it has flown within the start distance (the user's pick: far away nothing points there),
  until the crew has gathered, again after every jump off. It goes before the tutorial's rock. Getting onto the platform ends that player's
  tutorial.
- `UI/DiveAirCall*` (`DiveAirCall` in `GameHudWindow.prefab`; its line `DiveAirCallLine` is a child of the air bar's content, so it
  shows only together with the bar: once the player has left the start platform): "Reach the platform before your air runs
  out", from the end of the opening until the player first stands on the platform (`DiveGatheringMarkModel.IsFirstFlight`).
  The air for that flight is OxygenModule's `First Flight Seconds`, 150 (was 240). Measured 2026-12-20 with a scripted
  player on the first 900 m: 3 s a flight of 110-150 m, about 13 flights; about 85 s with short stops, about 230 s with long
  fumbling at every rock. 150 s is about 11 s a rock. **No real new player has been timed yet.**
- `UI/DiveGatheringCounter*` (`DiveGatheringCounter` in `GameHudWindow.prefab`, top right under the crystals): how many of
  the crew are there ("2/4"), for everyone; green at the full count, then gone after `Gathered Shown Seconds` (2 s).
- The same counter shows the gathering on the cartridge's island (since 2026-12-30): the shared model `IslandGathering`, written by StarTelevisionModule's
  `StarIslandGathering`; `DiveCrewPresence` counts for both, `Island Gathering Start Distance` 60 m.
- A late joiner gets the model: in a gathering it is counted and called, after it nothing shows.

Checked on the host alone (called, on, jumped off, back, gathered); **not with two players**.

## The place of death (2026-12-21)
`Scripts/Death`: each peer remembers where its own player died (`DiveDeathMarkSystem`, only while a dive run is on) and, once the
player is back, marks it with a skull (`DiveTutorialMarkerIcon.Skull`, `Sprites/DiveDeathSkull.png`, the `Skull` image next to the ring in
`GameHudWindow.prefab`) and the edge arrow, without lines. Only while crystals hang within `Death Mark Drop Distance` 8 m of it
(`DiveCrystalDropsModel` in DiveModule, the synced drops): a death with an empty pocket is not marked, and the mark goes when anyone
takes them. It also goes once the player is within `Death Mark Arrived Distance` 12 m, or has not flown toward it for `Death Mark
Idle Seconds` 60 (`DiveDeathMarkPatience`: faster than 1.5 m/s within `Death Mark Heading Degrees` 40 of the way starts the time over; it stands
while a window such as the shop is open). A new death replaces the place; the end of the run forgets it, a rejoin too. The call to
the platform goes first, the tutorial's rock last. Not shown while dead or while the controls are blocked.

## Assembly
`Features.DiveTutorialModule` (layer 7: UpgradeModule, DiveModule, GrappleModule, HintModule, CameraModule, CharacterMovableModule, Mvp).

## Status and tests
Checked on the host in Play mode, every step of the table. **Not checked with two players.**
## A fainted crewmate (2026-12-21, `Scripts/Crewmates`)
`DiveFaintedCrewmateFinder`: the nearest crewmate who fainted (OxygenModule) is marked with the ring, before any other marker,
while the local player has the controls.

## A thing to go and get (2026-12-27)
`DiveWantedItemModel` (DiveModule, local, `DataInstaller`): whoever owns the thing sets its place, null when there is nothing to
mark. The same ring and edge arrow, without lines, after every other marker. Used by the cartridge (DioramaModule).

## The cartridge's island (2026-12-30)
`DiveIslandMarkModel` (DiveModule, local, `DataInstaller`), set by PlaneModule's `YellowPlaneIslandMark` once the crew has the plane's note: the same ring and arrow in orange
(`Island Color` of the view), before a thing to go and get.

`Features.DiveTutorialModule.Editor.Tests`: the step rule, the marker's place and arrow, a definition for every step.
