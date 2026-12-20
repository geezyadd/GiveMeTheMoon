# RunLogModule — the diary of a run

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Since 2026-12-20. The server (the host) writes down everything about the progression of a dive run, so runs of different
builds and different numbers can be compared. Nothing is synced and nothing is shown to players.

## Where it goes
- The host's `Player.log`, every line marked `[Run]`.
- A file per run: `RunLogs/run_<date>_<time>.log` in the persistent data folder
  (`%USERPROFILE%/AppData/LocalLow/DefaultCompany/MirrorCoopBase`). `Player.log` is overwritten after two launches, these
  are not.

A line: `t=<seconds since the run's start> <what> player="<name>" key=value ...`.

| Line | When |
|---|---|
| `run_started`, `config_*` | the build (its folder's name) and the numbers of the run: upgrades, tools, rocks, field, air |
| `joined`, `left` | a player's body; leaving shows its totals |
| `opening_over`, `shop_landed` | the marks to count progression from |
| `bought`, `not_bought`, `shop_opened`, `shop_closed`, `sold` | the shop: what, level, price, the balance after |
| `rock_broken` | the kind, the tool, seconds from the first hit, worth, crystals left hanging, distance, elevation |
| `pocket_full`, `pocket_dropped`, `picked_up` | crystals |
| `trip` | from the platform and back: seconds, the farthest point, the least air, the worth brought |
| `died`, `respawned` | |
| `status` | every 30 s a player: place, air, pocket, tool and the counters since the last one |
| `summary_player`, `run_ended` | levels, tools and all counters; the length and the balance |

Counters: `hooks`, `rope_misses`, `releases`, `plants`, `trips`, `deaths`, `flown_m`, `platform_s`, `out_s_above` /
`level` / `below` (seconds off the platform by the angle from it, 20 degrees), `used_s_<tool>`, `rocks_<kind>`,
`got_worth`, `sold_worth`, `spent`, `pocket_full_s`.

## Key places
- `IRunLog` (`Contracts`, layer 1): `Write` a line, `Count` what is too frequent for one; ignored while no run is written.
  **A new mechanic of the progression writes itself here in the same change.**
- `RunLogRecorder` begins and ends the log with `UpgradeRunModel`; `RunLogPlayerWatch` reads a player's body every frame;
  `RunLogHeader` the numbers; `RunLogFile` the two places; `RunLogCounters`.

## Assemblies and tests
`Features.RunLogModule.Contracts` (layer 1: Mirror, NetworkModel), `Features.RunLogModule` (layer 8).
`Features.RunLogModule.Editor.Tests`: the counters.
