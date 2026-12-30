# StarTelevisionModule — the constellations and the television on the cartridge's island

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-29. The yellow plane's note (PlaneModule) shows the crew the way to the island; the cartridge is locked away there until the crew has found
its constellations through the telescopes. Then it comes out of the television's screen.

## The whole crew has to be there (since 2026-12-30)
`StarIslandGathering` (server, on `CartridgeIsland` in `DiveScene`, the bridge of the shared model `IslandGathering`, which lies in DiveTutorialModule with the
counter that shows it): while a cartridge is locked on the island, everybody alive has to stand on it together for 1 s, by the rule of the first platform
(`DiveGatheringRule`, `DiveCrewPresence`). Until then there is nothing to find, the television is dark and the telescopes are closed (`Telescope.ServerSetClosed`). The
count ("2/3") is on everybody's HUD from when the first player is within 60 m. Once gathered it holds until the cartridge is out, whoever leaves or joins; the next cartridge
needs a new gathering. Dead players are not waited for.

## The search (`Scripts/Search`)
- **As many constellations as players**, everybody at a telescope looks for their own one; one player may also find them all, one after the other. The rule is `StarSearchRule`: once
  somebody has begun the number does not grow, whoever leaves takes one that is not found with them; at most four. What is found stays found.
- `StarSearch` (server, on `StarTelevision`) deals them out while a cartridge is locked on the island (`DioramaCartridge.IsLocked`); the entries are synced.
- `StarSearchLocalPlayer` puts the local player's own search on their screen through `ShownConstellationSearch` (ConstellationSearchModule.Data): the chart, the aim,
  the music and the telescope read that one, not the crew's model. Found and looked at, the telescope lets the player go (`LocalTelescopeModel.RequestLeave`).
- `StarSkyFigure`: a found constellation on everybody's sky, four of them (`Figure1` to `Figure4`).

## The television (`Scripts/Television`)
- A star on the screen for every constellation to find, the found ones lit (`StarTelevisionStars`). The picture is filmed in a studio 900 m below
  (`StarTelevisionScreen`), only while a player is within 45 m.
- All found: the picture changes to the cartridge, and 1.2 s after the last finder has left the telescope it comes out by itself, edge first, and falls on the floor
  (`StarTelevisionCartridge`, `StarCartridgeMotion`; about 4 s). Nothing is pressed. The view of the last finder is held on the television meanwhile
  (`StarTelevisionLook`, CameraModule's `CameraLookTarget`). Then the cartridge is unlocked and is taken like any other (DioramaModule).
- A cartridge flies to a player within 8 m, so to one beside the television as soon as it has fallen: left so on purpose.

## The place
- `StarCamp.prefab` (only looks and colliders): a round deck with a map of the 17 constellations, a garland, a dish, two armchairs, a small television. The four telescopes and
  `StarTelevision` are objects of `DiveScene` of their own (network objects). The art is a stand-in until the artists redraw it.
- The whole island is hidden until the yellow plane first comes with its note (`YellowPlaneIsland`, PlaneModule).

## Assembly and tests
- `Features.StarTelevisionModule` (layer 8; it needs TelescopeModule, DioramaModule and DiveTutorialModule).
- `Features.StarTelevisionModule.Editor.Tests`: how many to find and who gets which, the cartridge's way out.

## Not checked
Two players, a build.
