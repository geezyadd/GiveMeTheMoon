# DirectorModule — tension director

The server paces threats in flight so the crew gets calm stretches and peaks that pull everyone off their posts. Read the
[root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

## Assembly
- `Features.DirectorModule.Contracts` (layer 1, no references): what modules register. Sensors: `IDirectorSensor`
  (`Sample(IDirectorSignalWriter)`: `Add(signalId, value)`, `AddWeapon(damagePerSecond)`), `IDirectorSensorRegistry`,
  `DirectorSignalIds`. Threat cards: `IThreatHandler` (`CanStart` / `Start(ThreatContext)` -> `IThreatRun`),
  `IThreatRegistry.Register(threatId, handler)`, `ThreatOutcome`, `FinishedThreatRun`, `RegistryHandle`.
- `Features.DirectorModule` (layer 7; references: Contracts, Ship, StagePresetModule.Data, DebugModule.Contracts,
  NetworkModel, Mirror, Zenject): the director. Installed by `DirectorModuleInstaller` in `GlobalSceneInstaller`;
  `DirectorSignals` and `DirectorDifficultyModel` in `DataInstaller`; `DirectorConfiguration_Default` in
  `ConfigurationInstaller` (Addressables `Configurations`).

## How it works (server)
- Only while the ship cruises and not on the introductory flight (`ITutorialFlightState`, the tutorial has its own waves).
  The bugs' old random 60 s rolls are off (`BugConfiguration._isRandomSpawnEnabled: 0`).
- **Sensors** (every `SampleIntervalSeconds`, 1 s): `ShipDirectorSensor` (loop, hull share, broken modules, open breaches,
  speed), `CrewDirectorSensor` (living, overboard), `ParcelDirectorSensor` (loose parcels), `TurretDirectorSensor` (every
  working turret as a weapon), `HandWeaponDirectorSensor` (every hand weapon as a weapon). `DirectorSampler` turns the
  weapons into `crew_damage_per_second` with `CrewFirepowerRule`: the strongest weapons, only as many as there are living
  players on board (one person fires one weapon; solo with a turret and a pistol counts the turret only).
- **Phases** (`TensionPacing`, `DirectorConfiguration` phase settings; retuned 2026-11-08 for steady pressure): calm 8-12 s
  (no threats) -> build-up 25-35 s (cards up to level 2, 60 % of the budget but at least 2 points, one every 8 s) -> peak
  20-25 s (up to level 5, 120 % of the budget but at least 3 points, one every 3 s) -> relief 12-18 s -> calm...
- **Budget** (`ThreatBudgetRule`): `BaseBudgetByLoop` (loop 0: 4, 1: 5, 2: 6, 3-5: 8, 6+: 11 threat level points) x every
  `BudgetModifier` curve at its signal (crew dps 0 -> 0.85, 21 -> 1, 72 -> 1.4; living 1 -> 0.85 ... 4 -> 1.4; hull share
  below 0.5 -> 0.5-0.6; broken modules 1 -> 0.85, 2 -> 0.7; speed 1.5 -> 1.1) x the difficulty multiplier
  (`_difficultyMultiplier`, the debug window overrides it in play).
- **Cards** (`ThreatSelector`): a card is a `ThreatDefinition` entry in the configuration (id, name, level 1-5, amount,
  weight, cooldown, first loop, conditions over signals); its handler is registered by its module under the same id. A
  pick: handler registered, level within the phase and the budget left, loop, cooldown, not the same card twice in a
  row, conditions, `CanStart`; then by weight. A failed start (no hidden spawn point) keeps the budget.
- **Fairness:** no new threat while the whole living crew drifts overboard.
- **Rest by crew size** (`_restSecondsByLivingPlayers`): calm and relief last longer for a small crew (x1.6 alone,
  x1.3 for two, x1.1 for three, x1 for four), since one player steers, shoots and patches alone.
- **Pressure holds** (`DirectorConfiguration._holds`, `DirectorHoldRule`): while any hold's conditions all hold, the
  director goes to relief and stays there (no phase steps, no threats); when it ends, relief runs out as usual. Shipped:
  `parcel_off_board` (`parcels_off_board >= 1`: a parcel carried off by a thief, adrift or on a rope), so the crew can
  turn round and chase it. Pause holds (`_isRelief: 0`: no new threats, the phase runs on): `too_many_bugs`
  (`bugs_alive_per_shooter >= 3`), `open_breaches` (`open_breaches >= 3`). A new hold is a configuration entry over any
  signal.
- **Shipped cards:** `bug_swarm_small` (level 1, 3 bugs), `bug_swarm_large` (level 2, 5 bugs, from loop 1),
  `bug_parcel_hunters` (level 2, 4 bugs, only with a loose parcel) — `BugSwarmThreatHandler` (BugModule);
  `ship_random_breakdown` (level 1, while fewer than 2 modules are broken) — `RandomBreakdownThreatHandler`,
  `ship_random_breach` (level 1, while the hull is above 30 % and no breach is open) — `RandomBreachThreatHandler` (ShipDamageModule).
- **A new card:** a handler class in its module (`IThreatHandler`, registered in `Initialize`) plus an entry in
  `DirectorConfiguration_Default`. **A new signal:** a sensor class in its module and an id; conditions and modifiers
  name it in the configuration. The director's code does not change.

## Debug
Debug window -> Director (host): "Difficulty multiplier" (slider value), "Force peak", "Force relief", "Start: <card>".
Every phase start and card start is logged with `[Director]` (budget, loop, crew dps, living, hull, difficulty).

## Known limits
- Positive cards (gifts, help) and telegraphing are not there yet; the contracts allow them (a card is any handler).
- No tests yet (the user checks in the editor).
