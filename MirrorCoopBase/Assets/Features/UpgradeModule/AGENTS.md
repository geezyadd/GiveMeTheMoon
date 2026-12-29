# UpgradeModule — the players' upgrades

What a player can make better, as data. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map).
Change this module's description here, not in the root file.

## Assembly
`Features.UpgradeModule` (layer 4; references Mirror, Zenject, NetworkModelModule, DebugModule.Contracts, RunLogModule.Contracts). It knows nothing of drills, ropes or
tanks: the modules that use a value reference it.

## How it works (since 2026-12-19, space-dive prototype)
- `UpgradeDefinition` (assets in `GameResources/Upgrades`): id, name, description, how the shop writes a value
  (`Value Format`, "x{0:0.#}"), icon, and the levels in order, each a price and a value. The first level is the one every
  run starts with; its price is not used.
- `UpgradeCatalog` (Addressables `UpgradeCatalog_Default`): what is sold. An upgrade's place in the list is the place
  of its level in the synced model. Upgrades are compared by id, because a build holds its own copy of an asset that is
  referenced from outside Addressables.

  | Upgrade | Values | Prices | Who uses the value |
  |---|---|---|---|
  | Drill power | 1 / 2 / 4 / 10 times | 10 / 50 / 150 | `WeaponDefinition` `Damage Upgrade` of the drill |
  | Drill laser (`drill-beam`) | 3 / 15 m | 30 | `WeaponDefinition` `Beam Upgrade` |
  | Oxygen tank | 25 / 50 / 70 / 100 / 120 / 150 s | 15 / 50 / 150 / 220 / 400 | `OxygenConfiguration` `Tank Upgrade`; no effect while `Spends Air` is off |
  | Crystal pocket | 10 / 50 / 100 / 200 / 400 crystals | 10 / 50 / 100 / 200 | `DiveAsteroidFieldConfiguration` `Pocket Upgrade` |
  | Rope (`rope-length`) | 40 / 60 / 80 / 100 / 200 / 300 m | 20 / 100 / 200 / 250 / 500 | `GrappleConfiguration` `Reach Upgrade`: how far it hooks, and how fast it flies the player there |
  | Jetpack (`backpack`; named Backpack until 2026-12-29) | 0 / 18 / 26 / 36 / 48 m/s; 3 / 6 / 10 / 10 bursts of fuel | 50 / 70 / 150 / 300 | `BackpackFlightConfiguration` `Burst Upgrade` ([BackpackFlightModule](../BackpackFlightModule/AGENTS.md)) |
  | Laser ricochet (`drill-ricochet`, since 2026-12-22) | 0 / 1 / 2 / 3 hops | 100 / 200 / 300 | `WeaponDefinition` `Ricochet Upgrade` of the drill: the beam hops on to that many rocks (DiveModule, "The laser's ricochet") |
  | Laser burst (`drill-ricochet-split`, since 2026-12-24) | 1 / 4 rocks at once | 500 | `WeaponDefinition` `Ricochet Split Upgrade` of the drill |
  | Drill drones (`drill-drones`, the crew's, since 2026-12-22) | 0 / 1 / 2 / 3 drones | 150 / 250 / 400 | DroneModule |
  | Collector drones (`collector-drones`, the crew's, since 2026-12-22) | 0 / 1 / 2 drones | 300 / 350 | DroneModule |
  | Drill drone power (`drill-drone-power`, the crew's, since 2026-12-23) | 12 / 24 / 40 / 60 damage a strike | 200 / 250 / 350 | DroneModule; the first two levels also let them take bigger rocks |
  | Collector drone cargo (`collector-drone-cargo`, the crew's, since 2026-12-23) | 40 / 100 / 250 crystals | 250 / 300 | DroneModule |
  | Spider bomb reach / blow (`binding-radius`, `binding-damage`, since 2026-12-23) | 15 / 23 / 30 m; 240 / 1000 / 1680 damage | 200 / 400 each | DiveModule `DiveBindingGrip` |
  | Black hole size / grind (`black-hole-radius`, `black-hole-damage`, since 2026-12-23) | 18 / 22 / 27 m; 35 / 60 / 100 a tick | 200 / 300 each | DiveModule `DiveBlackHole` |
  | Radio tower (`radio`, the crew's) | 12 / 100 / 250 / 400 m | 10 / 50 / 70 | `VoiceConfiguration` `Radio Upgrade`: how far a friend sounds as if next to you |

  Values and prices are the designer's of 2026-12-29, the last levels cheaper and tank 4 and 5 longer (120 / 150 s, were 90 / 120: level 4 was worse than
  level 3) so that the dive's sectors pay for them. When each level opens is in ShopModule's file.
  The impact landing (`drill-impact`) and the crusher (`drill-crusher`) left the catalog on 2026-12-22 (nobody wanted to
  climb to them); their assets and the drill's references stay, so both read as off.
  One rope upgrade since 2026-12-20 (were two, length up to 200 m and a winch that pulled harder: nobody felt the winch).
  These numbers are since 2026-12-20: the player starts weak (short rope, 20 s of air) and works the small rocks by the
  shop, then goes farther. Rock health grows faster than what a rock pays ([DiveModule](../DiveModule/AGENTS.md)), so each
  drill level makes the next rock size the best paid one; nothing is locked. The prices are estimates, not played through.

- **Every player has upgrades of their own (since 2026-12-20, were the whole crew's); the money is the crew's.** The
  per-player synced model `PlayerUpgrades` (`Levels`, `HandWeaponsBought`: the tools this player has bought, `Run`) lives
  on the server by the stable player key, so a rejoin gets everything back. Its bridge `PlayerUpgrades` is on
  `DummyPlayer` and is that player's `IUpgradeLevels` (`LevelOf`, `ValueOf`, `TryGetNext`, `IsRunOn`,
  `HandWeaponsBought`): what stands on the player (rope, tank, pocket) has a reference to it.
- `UpgradeRun` (on the `CrewWallet` object of `DiveScene`) begins a run in `UpgradeRunModel`: while the scene is there the
  upgrades count, and a record of an earlier run starts over with nothing bought. With no run on (the lobby) every upgrade
  is at its first level.
- **Crew-wide upgrades (since 2026-12-22): the radio tower.** An upgrade with `Crew Wide` on is bought once for the
  whole crew: the shared synced model `CrewUpgrades` (`Levels`, `Run`; bridge `CrewUpgrades` on the `CrewWallet` object
  of `DiveScene`) holds its level, `UpgradeLevels` reads it from there for every player, so whoever buys it everyone has
  it, a player who joins later too. The shop raises it through `CrewUpgradesAccess` (the server's way to the bridge).
- `UpgradeProgress.ShareOf`: how much of their own upgrades a player has bought, 0 to 1 (PlaneModule: when the yellow plane comes).
- `IUpgradeLevelsService.Of(PlayerKey)`: for whoever has only the key (`WeaponHitService`, the shooter's damage).
  `OwnUpgradesModel`: what the player of this peer has bought, for the shop window.
- The shop raises the buyer's level on the server (`PlayerUpgrades.ServerRaise`, ShopModule).

A new upgrade: a definition asset, a place at the end of the catalog, a reference to it where its value is used.

## Values set by hand (debug, since 2026-12-20)
`UpgradeDebugSystem` (editor / development builds) puts a slider per upgrade into the debug window: 0 to twice the shop's
top value, for the local player only, live, whatever is bought. The value goes to the server (`PlayerUpgrades`
`CmdSetDebugValue`, refused in a release build) into the synced list `DebugValues` (-1: none) and `UpgradeLevels.ValueOf`
answers it before the bought level's; the levels and the shop stay as they are. "Back to what I bought" clears them. A new
upgrade gets its slider by itself.

## Status
Checked on the host in `DiveScene`: all four bought to the top, the money taken matches the prices, clicks past the top are
refused, tank 60 s, drill 3 a hit, a full pocket takes only what fits. Not checked with two players.

## Tests
`Features.UpgradeModule.Editor.Tests`: `UpgradeLevelsTests` (a value set by hand, first level with no run, the value of a bought level,
the next level, none after the top).
