# ConstellationSearchModule — finding a constellation on the sky

The crew looks for one constellation: every player who observes the sky (through a telescope, TelescopeModule) has its
chart over the screen at the sky's scale, and the first one
to line it up with the painted stars finds it. The chart stays a moment longer, so the players see they found it, and
fades off everyone's screen; then the constellation lights up
on everyone's sky with its usual reveal (ConstellationModule) and stays lit until the next search or the end. The
search is a service anything can start: the lobby's training stand and the contract's observatories (ContractModule),
both through a course, a list of searches one after another. Read the
[root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in
the root file.

## Status (2026-11-30)
Installed in `GlobalSceneInstaller` for the whole session; the models are bound in `DataInstaller`, the window
(Addressables `Windows`, `ConstellationChartWindow`) in `WindowsModuleInstaller`. The search's bridge is in `LobbyScene`
and, for the game, beside the sky's bridge on ContractModule's `ContractSync` prefab. The course in the game is not checked in Play mode yet (one or two players).

## Assembly
- `Features.ConstellationSearchModule.Data` (layer 1; references: NetworkModel, Mirror, Zenject): the
  `ConstellationSearch` synced model (Shared, atomic: `ConstellationId`, `Phase`; definition
  `NetworkModelModule/GameResources/Definitions/ConstellationSearch.asset`) and the local models below.
- `Features.ConstellationSearchModule` (layer 4; references: its Data, ConstellationModule and its Data, GrabModule,
  AudioModule, FMODUnity, MvpModule, GameFlowStateMachineModule, CameraModule, GameCoreModule.Contracts, DebugModule.Contracts, NetworkModel,
  Mirror, Zenject, UnityEngine.UI).

## Key places
| What | Where |
|---|---|
| Search | `IConstellationSearchService` (server): `ServerBegin(id)` (the sky's constellation fades out, `Phase` = `Searching`), `ServerReportFound(id)` (ignored unless it is the one sought now, so a second player's late report changes nothing: `Phase` = `Found`, `IConstellationService.ServerShow(id, FoundRevealDelaySeconds)`: the hold plus the fade, `OnServerFound`), `ServerEnd()` (`Phase` = `None`, the sky fades out; safe once the bridges are gone), `IsReady` (both bridges bound). It knows nothing of who starts it: a starter calls `ServerBegin` and listens to `OnServerFound` |
| Network flow | `ConstellationSearchSync` (on the generated bridge) is the model's writer on the server; on a client it sends `ConstellationSearchRequests.OnFound` as a command. The server trusts the client's view, as the contract's sighting does. The wait for the chart's hold and fade is in the synced sky's reveal start, so every peer sees the reveal at the same moment |
| Shown search | `IShownConstellationSearch` / `ShownConstellationSearch` (Data, local, since 2026-12-29): the search on this player's screen, the crew's model unless somebody gives the player one of their own (StarTelevisionModule). The chart, the aim, the telescope and the music read this one |
| Who searches | `ConstellationObservationModel` (Data, local: `IsObserving`, set by whatever the player observes with, now a telescope): without it the player has no chart and their view finds nothing; the sky and the music are everyone's. A player who starts to observe during a search gets its chart |
| Late join | a joiner gets the search from the model: the chart while it is `Searching`; a found constellation comes with the sky's own state |
| Lining up | `ConstellationAimSystem` (local player, every frame of a search while they observe): once the view has stayed within `AlignAngleDegrees` 0.75 of the constellation's middle for `AlignHoldSeconds` 0.5 without a break (`ConstellationAimService`, `ConstellationAimRule`: with the sky's yaw) the find is reported, once per search; sweeping over the constellation finds nothing and shows nothing. The chart's middle is the same `ConstellationDefinition.CelestialMiddle` |
| Match sound | `ConstellationMatchSoundSystem`: `MatchSound` of `ConstellationSearchConfiguration_Default` (`event:/Gameplay/Stars/constellation_matching`, 2D) at once on the peer whose view lined up (`ConstellationSearchRequests.OnFound`); the others do not hear it |
| Chart | `ConstellationChartModel` (local: the constellation whose chart is on this player's screen; the last writer wins), written by `ConstellationSearchChartSystem` while a search runs and for `FoundHoldSeconds` 1.5 after the find (each peer counts it from when it learns of the find; a new search or the end does not wait for it); `ConstellationChartWindow` (view, presenter; open for the whole session by `ConstellationChartWindowSystem`) lays it over the screen's centre at the sky's scale and fades it in and out in `ChartFadeSeconds` 0.25 each (another constellation's chart fades in only after the old one is off; built again for a changed view angle it does not fade); its textures are destroyed after the fade-out |
| Stand in the lobby | `LobbyScene`: `RockIslands/Island_StarTraining` (a copy of `Island_HighNorth`, scale 1.5, with the four telescopes of TelescopeModule) at (-3, 60, -1.5), right above `Island_Main`; its 19 rocks are floors of the lobby's `OverboardArea`, so players drift up to it and land. On its top `ConstellationTrainingStand` (a 0.9 m cube on `Interactable`, its own `NetworkIdentity`, outline, the hint `ToggleTraining`); `ConstellationSearchSync` sits on the `ConstellationSkySync` object |
| Debug | `ConstellationChartDebugSystem` (editor / development builds, debug window section "Hint chart", lobby and game): one button per catalog constellation puts its chart on this player's screen (local only, no search), "Hide chart" takes it off |
| Course | `Scripts/Course/`: `IConstellationCourseService` (server): `ServerStart(ids)` (false when one runs, the list is empty or no search can run here), `ServerStop()`, `OnServerCompleted` (only after the last one). The next search begins `AfterRevealSeconds` 2 after the found one is fully lit (hold + fade + its own reveal's `ConstellationRevealTimeline.DurationSeconds`, 0.8-10.9 s, so no reveal is cut off); it stops by itself once the map's bridges are gone |
| Training stand | `Scripts/Training/`: `ConstellationTrainingStand` (the cube: E starts the course and E again stops it at any moment, for everyone: the chart and the lit constellation fade out, and the next start is a new course in a new order; its map's end stops the course too) -> `IConstellationTrainingService` (server): all the catalog's constellations, each once, in an order shuffled on the server at every start (`IConstellationTrainingOrder`, `RandomConstellationTrainingOrder`), run as a course; after the last one the course is over and can be started again |
| Numbers | `GameResources/Configurations/` (Addressables `Configurations`): `ConstellationSearchConfiguration_Default` (align angle and how long it is held, hold after the find, chart fade, pause after a reveal in a course); the stars' pulse (0.8 per second, from 35 %) on `ConstellationChartView` |

## Known limits
- Everyone who observes searches for the same constellation: a search for one player only has no data yet.
- The cube's hint always says "Start / stop": one that follows the course needs an `IHintStateProvider` here.

## Tests
- `Features.ConstellationSearchModule.Editor.Tests`: `ConstellationSearchServiceTests` (begin, a find lights up after
  the chart's hold and fade and is reported once, a wrong id, the next search and the end fade it out, an unknown id, no
  bridges), `ConstellationTrainingServiceTests` (following the order, a new one each start, the delay, a second start, stopping with the toggle, the end, leaving the map, a short
  list completing once, no completion when stopped),
  `RandomConstellationTrainingOrderTests` (each constellation once, orders differ, an empty catalog),
  `ConstellationSearchChartSystemTests` (the hold after the find; a new search, the end and a left map do not wait for
  it; no chart for a late joiner), `ConstellationAimRuleTests` (the turned sky), `ConstellationAimSystemTests` (one find per search, a view aside,
  only while observing).
