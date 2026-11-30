# DangerModule — how dangerous it is near the player

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## Status (2026-11-30)
`DangerModel` (local: `Danger` 0 (none) to 1 (the most), clamped; `SetDanger`, `OnChanged`) is always 0: nothing in the
game raises it yet. AmbienceModule's music reads it.

## Assembly
- `Features.DangerModule.Data` (layer 1; no references): `DangerModel`, bound in `DataInstaller`.
- `Features.DangerModule` (layer 2; references: its Data, DebugModule.Contracts, Zenject): `DangerDebugSystem` (editor /
  development builds: the debug window's "Danger" slider, 0 to 1, local), `DangerModuleInstaller` (called from
  `GlobalSceneInstaller`).

## Tests
- `Features.DangerModule.Editor.Tests` (`DangerModelTests`: starts at zero, the range, a change is told once).
