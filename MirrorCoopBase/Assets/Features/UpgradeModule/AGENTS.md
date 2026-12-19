# UpgradeModule — the crew's upgrades

What the crew can make better, as data. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map).
Change this module's description here, not in the root file.

## Assembly
`Features.UpgradeModule` (layer 4; references Mirror, Zenject, NetworkModelModule). It knows nothing of drills, ropes or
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
  | Drill power | x1 / 1.4 / 2 / 3 (10 / 14 / 20 / 30 damage a second) | 10 / 60 / 250 | `WeaponDefinition` `Damage Upgrade` of the drill |
  | Oxygen tank | 30 / 40 / 50 / 60 s | 20 / 90 / 300 | `OxygenConfiguration` `Tank Upgrade`; no effect while `Spends Air` is off |
  | Rope winch | x1 / 1.5 / 2.2 / 3 | 30 / 120 / 400 | `GrappleConfiguration` `Pull Upgrade` |
  | Crystal pocket | 20 / 40 / 80 crystals | 40 / 200 | `DiveAsteroidFieldConfiguration` `Pocket Upgrade` |

- The levels are the whole crew's: the synced `CrewUpgrades` model (`Levels`, definition
  `NetworkModelModule/GameResources/Definitions/CrewUpgrades.asset`). Its bridge `CrewUpgrades` is on the `CrewWallet`
  object of `DiveScene`, so every run starts with none bought and a player who joins or rejoins gets the crew's levels.
- `IUpgradeLevelsService` (every peer): `LevelOf`, `ValueOf`, `TryGetNext`. With no run on (the lobby) every upgrade is
  at its first level.
- The shop raises a level on the server through `CrewUpgradesBindingModel` (ShopModule, "Upgrades tab").

A new upgrade: a definition asset, a place at the end of the catalog, a reference to it where its value is used.

## Status
Checked on the host in `DiveScene`: all four bought to the top, the money taken matches the prices, clicks past the top are
refused, tank 60 s, pull x3, drill 3 a hit, a full pocket takes only what fits. Not checked with two players.

## Tests
`Features.UpgradeModule.Editor.Tests`: `UpgradeLevelsServiceTests` (first level with no run, the value of a bought level,
the next level, none after the top).
