# DioramaModule — a television with a toy world inside

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Prototype since 2026-12-25: only the camera and the way in, to judge the feel. The plan is a puzzle inside (turning a box
with a toy or a crewmate in it); nothing of it is built.

## How it works
- `DioramaTelevision` (an interactable, hint `LookThrough`, "Look [E]"): the use stays on the player's own peer
  (`OwnerUse` sends nothing), everybody looks on their own. It is closed until the cutscene in `Open After` is over.
- `DioramaVisit`: the camera flies from the player's own view to the `Viewpoint` (`Enter Seconds` 1.3) through CutsceneModule's
  `CutsceneStage` (no controls, no HUD, quiet music) and back on the interact button (`Leave Seconds` 0.9), also half way in.
  The player gets back the view they had.
- `DioramaMiniature`: the toy look (tilt-shift). One global volume on the prefab, off outside a visit, priority 120: URP's
  Bokeh depth of field, very shallow, sharp at the `Focus` point, plus saturation and contrast. It grows with the flight.
  Tuning: `DioramaMiniature.asset`; a stronger blur = a longer `Focal Length` (105) or a smaller `Aperture` (4).
- `DioramaTurntable` turns the little ship round. The scene is real geometry in the box, so it is seen from outside too.
- `DioramaTelevision.prefab` stands in `DiveScene` on the trader's platform, left of the shop. It is made of primitives,
  the artist's props and the hero with a dance clip: placeholder art.

## Assembly
`Features.DioramaModule` (layer 5: CameraModule, CutsceneModule, GrabModule, InputModule, Mirror, Zenject, URP). No installer: what it
needs is injected into the scene's components.

## Known limits
- Esc opens the pause menu over the scene; only the interact button leaves.
- The player stands outside meanwhile, and a drifting or dying player is not taken out of the view.
- Not checked with two players.

## Tests
`Features.DioramaModule.Editor.Tests`: the glide in and back, the prefab (the toy look is off, it can be aimed at).
