# CutsceneModule — cutscenes

Read the [root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here, not in the root file.

What every cutscene needs, so a new one is only its own picture.
- `CutsceneStage` (`DataInstaller`): this peer's screen while a cutscene is on: the camera
  (CameraModule's `CinematicCameraModel`), no controls, no HUD, the
  session's music quiet (`MusicMuteModel.HoldQuiet`, back with a fade after `End`), the player turned where the cutscene says. `Begin`, then
  `Show` a `CutsceneFrame` every frame, then `End`. One cutscene at a time; a second `Begin` throws.
  A frame made without a yaw and a pitch keeps the player's own look, so the camera leaves from it and comes back to it.
- `NetworkCutscene` (abstract `NetworkBehaviour`): the whole crew sees it at once. The server calls `ServerPlay` (or
  `ServerSkip`: straight to the end); every peer runs it from the same moment. A peer takes the network time only to
  start and then counts its own frames, so clock corrections do not shake the picture. Who joins in the middle sees the
  rest, who joins later finds it over (`OnOver` is called there too). The child gives `Duration`, `FrameAt(seconds)` and
  what moves in it, `OnPlayed(seconds)`.
  It starts through a black screen (`ILoadingScreenService.CoverBriefly`): 0.5 s to dark over the player's own view,
  0.5 s dark, 1 s back on the cutscene (on the component). Seconds are counted from the dark; `OnServerDark` is where
  the server moves the crew, so nobody sees it.
- `CutsceneCameraMove` (pure, serialized): the camera from one place to another, looking from one point to another.
- `CutsceneHandOver` (pure): the glide from the shot to the player's own view at the end.

Used by DiveModule: `DiveShopArrival` (a `NetworkCutscene`) and `DiveOpeningShot` (only the stage: it waits for the
planet's blast and has its own clock).

## Assembly
`Features.CutsceneModule` (layer 4: AudioModule, CameraModule, CharacterMovableModule, LoadingScreenModule.Contracts, MvpModule, Mirror, Zenject). Tests:
`Features.CutsceneModule.Editor.Tests`.

## Known limits
No skip. Not checked with two players.
