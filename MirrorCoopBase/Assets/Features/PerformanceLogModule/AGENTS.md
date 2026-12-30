# PerformanceLogModule — how fast the game runs and what holds it back

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-30. From the launch to the end, in every build (release too), menu and lobby included, every player's own
computer. Nothing is shown and nothing is sent anywhere. What happened in the run itself is in
[RunLogModule](../RunLogModule/AGENTS.md); both have the date and the clock.

## Where it goes
- `PerformanceLogs/performance_<date>_<time>.log` in the persistent data folder
  (`%USERPROFILE%/AppData/LocalLow/DefaultCompany/MirrorCoopBase`), a file per launch, the last 20 are kept. **This is the
  file to ask a player with a slow game for.**
- `Player.log`, every line marked `[Perf]`.

A line: `<clock> t=<seconds since the launch> <what> key=value ...`.

| Line | What |
|---|---|
| `launch`, `processor`, `video_card`, `system`, `display` | the build and the computer; `all` = every video card, a laptop may run the game on the weak one; `frame_times=False` means the times below are not measured |
| `settings`, `setting_changed` | the video settings and the graphics preset they make |
| `window`, `focus`, `scene_loaded`, `scene_unloaded`, `low_memory` | when they change |
| `frames` | every 5 s: FPS, the slowest 1 %, the worst frame, `held_by` (below), the three times, the resolution it is drawn at (dynamic resolution lowers it) |
| `work` | the same 5 s: batches, triangles, rocks that are objects and that are data, crystals, broken rocks, physics steps, memory, the processor's load by the game and by other programs, `fixed_sum_ms`, the battery |
| `hitch` | one frame over 60 ms and 2.5 times the usual: what was going on in it; at most one line a second |
| `slowdown`, `slowdown_numbers` | a stretch of frames 1.6 times longer than usual and over 20 ms: every number before -> during, the most; `cause` is a guess |
| `summary` | at the end: the menu and the lobby, the dive |

`held_by` is what the frame waited for the longest, in percent of the time: `VideoCard`, `MainThread` (scripts, physics),
`RenderThread` (many batches), `FpsLimit` (VSync or the FPS limit: nothing is slow), `Unknown` (no times yet).
`fixed_sum_ms` is the time of a sum that never changes: when it grows, the processor itself has slowed down (heat, saving
the battery), whatever the game does.

## Key places
- `PerformanceLogSystem` runs it all; `FrameNumbersReader` reads a frame's `FrameNumbers`. **A new number:** a member of
  `FrameNumber`, a line in the reader, and `FrameReport` if it belongs into `work`; `slowdown_numbers` has it by itself.
- `FrameReport`, `HitchReport`, `SlowdownReport` (`SlowdownDetector`, `SlowdownCauseRule`), `SessionSummary`,
  `ComputerReport`, `SettingsReport`, `WindowReport`; `FrameLimiterRule`; `ComputerLoad` and `VideoCardNames` ask Windows.
- `PerformanceLog` the two places it goes to.

## Limits
- `Physics` and `ShaderBuilding` are 0 in a release build: Unity does not measure them there.
- The times come from `FrameTimingManager` a few frames late, so in a `slowdown` they are not of the very same frames.
- No names of the computer, its user or the microphone are written.
- Checked in the editor on the host, with a hitch and a slowdown made on purpose; reading the numbers takes 0.013 ms a frame.
  Not checked: a build, a laptop, `SlowerProcessor` and `OtherPrograms` as a cause in real life.

## Assembly and tests
`Features.PerformanceLogModule` (layer 6: SettingsModule, DiveModule), `Features.PerformanceLogModule.Editor.Tests`: what holds
a frame back, the cause of a slowdown, the slowdown detector, the numbers of a stretch.
