# TelescopeModule — looking for constellations through telescopes

Players look at the sky through telescopes, one player each, and search for the crew's constellation together
(ConstellationSearchModule). The first one to line it up finds it; every used telescope then turns to it, and all the
observers watch it light up. Then comes the next one. In the game the crew loads the cards from the points of interest at
an observatory with telescopes (ContractModule, `PoiTelescope`, a variant of the prefab spawned in flight, not checked
in Play mode); the lobby's training platform was the first use. Read the
[root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in
the root file.

## Status (2026-11-30)
Installed in `GlobalSceneInstaller`; placed in `LobbyScene`, spawned at the contract's observatories in the game. The user played the search. A temporary Play mode test
on a host (removed) checked the seat, the cover and the vignette: the view switches while the screen is dark (0.24 s in,
clear at 0.65 s; the same on the way out), the capsule stays exactly on the seat point and faces along the tube, leaving
leaves the body standing, the server freeing the telescope (also while the screen goes dark) puts everything back.
After a fast turn (200 degrees in 2.5 s) the body trails the seat by up to 1.2 m and is 0.2 m from it 1.2 s later: the
ragdoll is only pulled by its soft held spring (PlayerBodyModule, `Held Spot Spring`), as at a turret. The seat names
a carrier among the seat point's parents to `SetHeld` (none at a point of interest or in the lobby); with no floor under
the observer (the telescope's collider is a trigger while taken) the ragdoll is held up at the spot's height, and the
overboard rule leaves a held observer alone (since 2026-12-04: before, the body could sink away during a hold and the
player drifted off after it). **Not checked:**
leaving to the menu or starting the game straight from a telescope (the test's "leave" step no longer finds the Leave
button, which moved into the pause menu), a real explosion, two players, a build.

## Key places
| What | Where |
|---|---|
| Use and network | `Network/Telescope` (`InteractableBase`, its own `NetworkIdentity`): E takes a free telescope. The server keeps the observer (`_observer`; one telescope per player: `TelescopeObserversModel`) and frees it when they press Q (the leave button, as at every seat), are knocked down by an explosion (`TelescopeExplosionEject`), are further than `LeaveDistance` 4 m, die or are gone. The observer's peer shows its own aim at once and sends it at most every `AimSendIntervalSeconds` 0.05 (the server takes it only from the observer); the others ease toward it (`TelescopeAimSmoothing`). A late joiner gets the observer and the aim. A use ends with the player object, so it is not kept for a rejoin |
| Seat | `Core/TelescopeSeat`: the observer stands at the mount's `SeatPoint` (1.15 m behind the pivot, inside the yaw pivot) and goes round with the tube, as a turret's gunner does: ShipModule's `ShipRideBody` takes the capsule out of the physics and `CharacterMovableBase.SetHeld` makes the ragdoll, the copies and the animation treat it as seated. Every peer does it from the synced observer and the aim it shows; nothing more is sent. The body faces along the view (`CharacterMovableBase` follows the camera while held, also with blocked controls). Meanwhile the telescope's collider is a trigger, so the body is not pushed by it. A telescope needs whole ground 1.15 m around it: the ragdoll stands on it by itself |
| Local player | `LocalTelescopeModel` (the telescope they look through) -> `Local/TelescopeObservingSystem` (`TelescopeVisitPhase`: entering, observing, leaving): the screen goes dark in `CoverSeconds` 0.25, the view opens or closes in the dark, and it clears in `UncoverSeconds` 0.4 (LoadingScreenModule's `CoverBriefly`); E is read only while observing, the chart and the finding start once the view is open. Losing the telescope closes the view at once, without a cover. Their controls are blocked (`PlayerControlBlockModel`: no walking, weapons, items or emotes), `TelescopeInput` turns the telescope with their own look settings and reads E, `ConstellationObservationModel.SetObserving(true)` gives them the search's chart and lets them find |
| View | `Local/TelescopeView`: the camera's fixed view from the telescope's `Eye`, round (`VignetteType.Telescope`, VignetteModule), with only the skybox and `VisibleLayers` (the layer `Sky`) in it, so nothing of the world is seen. On purpose: constellations lie down to 13 degrees below the horizon and the ground would hide them. The camera gets its own layers back on leaving. While the view is open the HUD windows with the crosshair are off (MvpModule's `HudVisibilityModel`), so only the round view and the search's chart are on the screen; a locked telescope's give-up hold bar is in the HUD, so it is hidden too |
| Found | `Core/TelescopeSteering`: while the search's phase is `Found`, every used telescope (the finder's already from their own find on, before the server's answer) turns to the constellation in `FoundTurnSeconds` 1.2 (eased, the short way round; shorter than the search's hold, so the chart lies over the stars before it fades); all of them ignore the mouse until the next search or the end. Each observer's peer does it from the synced search, so a player who sits down meanwhile is turned too. Unused telescopes stay as they are |
| In the lobby | `LobbyScene`: `RockIslands/Island_StarTraining` at (-3, 60, -1.5), scale 1.5 (about 18 x 21 m), with `Telescope_1` to `Telescope_4` 4.4-5 m around the cube (`ConstellationTrainingStand`), facing outward, on flat spots. The constellation figures (`ConstellationHighlight` there and on ContractModule's `ContractSync` prefab, the beckon figure included) are on the layer `Sky` (10); a new figure must be too, or no telescope shows it |
| Fixed | `Telescope._isFixed` (on PoiFakeCardsModule's riddle telescope only): the server points it (`ServerPointAt`, the observer's `CmdSetAim` is ignored) and every peer turns it to the new aim in `FoundTurnSeconds` 1.2 (`TelescopeSteering` on its own `TelescopeAim`; a joiner snaps to it); `TelescopeObservingSystem` neither turns it by the mouse nor sets `ConstellationObservationModel`, so it never takes part in the search (no chart, no find). Seat, view, cover and E are the same. `Observer` exposes the synced observer |
| Closed | `ServerSetClosed` (synced): nobody may sit down, whoever sits there stays; StarTelevisionModule closes the island's until the crew has gathered |
| Locked | only a fixed telescope (`ServerSetLocked`, synced `IsLocked`; set by PoiFakeCardsModule's riddle): the server refuses `CmdLeave` and `TelescopeExplosionEject` does not free it; the observer's `TelescopeObservingSystem` drops a short Q and counts a held Q (`TelescopeInput.IsLeaveHeld`, only a press made while the view is open; `Core/TelescopeGiveUpHold`, `GiveUpHoldSeconds` 2), shown on the HUD's hold bar (GrabModule's `HoldUseModel`, cleared only by this hold); when full it gets up through the cover and sends `CmdGiveUp`, which the server takes only from the observer and passes on as `OnServerGiveUpRequested` (if the lock is already gone, it is a plain leave). Unlocked telescopes behave as before |
| Thrown out | `LocalTelescopeModel.RequestLeave()`: somebody else ends the local player's visit, in the dark as when they leave (StarTelevisionModule after a find) |
| Limits | `Core/TelescopeAim`: yaw all the way round, pitch -16 to 27 degrees since 2026-12-29 (was -40 to 75): only where the constellations are |
| Look | `GameResources/Prefabs/Telescope.prefab`: `Legs`, `YawPivot/PitchPivot` with `Tube` and `Eye` (`Views/TelescopeMount`), a box collider on `Interactable`, outline, hint `LookThrough`. From the pack `Global/Packages/EmaceArt` (it's 80's FREE, `EAThe80_Prop_Telescope_01a`): our own readable copies of its meshes (`GameResources/Meshes`, the outline reads vertices in a build; the tube is turned so its lens looks along +Z) and our URP material `Telescope.mat` on the pack's texture (its own material is a built-in one) |
| Numbers | `TelescopeConfiguration_Default` (`GameResources/Configurations`, Addressables `Configurations`) |

## Assembly
`Features.TelescopeModule` (layer 6; references: ConstellationSearchModule and its Data, GrabModule, CameraModule,
CharacterMovableModule, FloatingControllerModule, PlayerLifeModule, ShipModule, ExplosionModule.Contracts,
LoadingScreenModule.Contracts, VignetteModule, InputModule, Mirror, Zenject). Its models are bound in `DataInstaller`, the
configuration in `ConfigurationInstaller`.

## Tests
- `Features.TelescopeModule.Editor.Tests`: `TelescopeAimTests` (wrap, limits, direction), `TelescopeSteeringTests`
  (mouse, the guided turn, release), `TelescopeAimSmoothingTests`, `TelescopeObserversModelTests` (one telescope per
  player), `TelescopeConfigurationGuardTests` (every constellation within the pitch limits, only the layer `Sky` seen,
  every constellation inside the round view), `TelescopeGiveUpHoldTests` (a short press does nothing, a full hold
  completes once, letting go starts over).
