# RunLogModule — the diary of a run

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-20. The server (the host) writes down everything about the progression of a dive run, so runs of different
builds and different numbers can be compared. Nothing is synced and nothing is shown to players.
**Every player writes a file** (since 2026-12-21): a client's has the problems, the errors and where everyone is as that
client sees them; the progression is only in the host's. `server_time` in `run_started` puts the files on one clock.

## Where it goes
- `Player.log`, every line marked `[Run]`.
- A file per run: `RunLogs/run_<date>_<time>_host.log` or `_client.log` in the persistent data folder
  (`%USERPROFILE%/AppData/LocalLow/DefaultCompany/MirrorCoopBase`). `Player.log` is overwritten after two launches, these
  are not.
- `LaunchLogs/launch_<date>_<time>.log` in the same folder (since 2026-12-27, builds only): at its start the game copies
  the log of the launch before it there, named by when that launch ended (for a crash, its moment); the last 10 are kept.
  After a crash ask the player for this folder; the crashed launch gets there at the next start. `LaunchLogKeeper`,
  `LaunchLogArchive`.

A line: `t=<seconds since the run's start> <what> player="<name>" key=value ...`.

| Line | When |
|---|---|
| `run_started`, `config_*` | the build (its folder's name) and the numbers of the run: upgrades, tools, rocks, field, air |
| `joined`, `left` | a player's body; leaving shows its totals |
| `opening_over`, `shop_landed` | the marks to count progression from |
| `bought`, `not_bought`, `shop_opened`, `shop_closed`, `sold` | the shop: what, level, price, the balance after |
| `hooked`, `rope_released` | what the rope hooked and how far; why it let go (`player`, `moved` by the server, `died`, `target_gone`, `gathered`) and after how long |
| `rope_jump_pressed` | Space with a rope hooked, in that player's own file: whether it pushed off the rock, whether they stood, metres to the standing spot (-1: not planted), speed |
| `drift_began`, `drift_over`, `somersault` | a player's weightlessness and the turns before a floor |
| `problem`, `problem_over` | something does not add up, see below; how long it lasted |
| `error` | the game's own error, the first three of each |
| `rock_broken` | the kind, the tool, seconds from the first hit, worth, crystals left hanging, distance, elevation |
| `pocket_full`, `pocket_dropped`, `picked_up` | crystals |
| `trip` | from the platform and back: seconds, the farthest point, the least air, the worth brought |
| `died`, `respawned` | the cause, metres to the nearest platform, the least air |
| `status` | every 30 s a player: place, air, pocket, tool and the counters since the last one |
| `status_crew`, `status_client` | every 30 s: the balance, frames per second, ping, problems so far |
| `summary_problems` | how many problems of each kind |
| `summary_player`, `run_ended` | levels, tools and all counters; the length and the balance |

## Problems
| Kind | What does not add up |
|---|---|
| `body_split` | the capsule (what the shop, the air, the platforms look at) is over 1 m from the visible body for 0.5 s |
| `weightless_over_floor` | the visible body is over a platform's floor and has had no gravity for 2.5 s; `why` says what took it |
| `stuck` | the walk keys are held and the body has not moved 0.5 m in 4 s (walking into a wall gives it too) |
| `rope_kept` | the rope is still hooked a second after a death or a move by the server |
| `air_not_filling` | the visible body is in the air and the tank does not fill for 2 s (host) |
| `use_refused`, `purchase_refused` | the player's peer allowed a use or a purchase and the server refused it; the distance (host) |
| `crystals_mismatch`, `money_mismatch` | a pocket or the crew's money changed by what no line says (host); the debug window's money gives it too |

Counters: `hooks`, `rope_misses`, `releases`, `plants`, `trips`, `deaths`, `flown_m`, `platform_s`, `out_s_above` /
`level` / `below` (seconds off the platform by the angle from it, 20 degrees), `used_s_<tool>`, `rocks_<kind>`,
`got_worth`, `picked_worth`, `dropped_worth`, `sold_worth`, `spent`, `pocket_full_s`, `problems_<kind>`.

## Key places
- `IRunLog` (`Contracts`, layer 1): `Write` a line, `Count` what is too frequent for one; ignored while no run is written.
  **A new mechanic of the progression writes itself here in the same change**; one that gives or takes crystals or money
  counts it (`got_worth`, `spent`, ...), or the ledgers call it a mismatch. `Problem` for what must not happen.
- `RunLogRecorder` begins and ends the log with `UpgradeRunModel`; `RunLogPlayerWatch` reads a player's body every frame;
  `RunLogHeader` the numbers; `RunLogFile` the two places; `RunLogCounters`.
- `RunLogClientRecorder` the client's file. The checks: `RunLogBodyChecks` (every peer), `RunLogAirCheck`,
  `RunLogLedger` (crystals, money), `RunLogErrors`; `RunLogCondition` = "wrong for longer than"; `RunLogProblemTally`.

## Assemblies and tests
`Features.RunLogModule.Contracts` (layer 1: Mirror, NetworkModel), `Features.RunLogModule` (layer 8).
`Features.RunLogModule.Editor.Tests`: the counters, the condition, the ledger, the launch logs.
