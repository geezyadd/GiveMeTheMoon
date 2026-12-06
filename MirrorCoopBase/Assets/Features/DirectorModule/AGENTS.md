# DirectorModule — tension director

The server paces threats in flight for the whole crew: calm stretches, a build-up, a peak that pulls everyone off their
posts, then relief. Tension is a real threat to the ship (the shared hull) or the crew, not a mini-game's difficulty.
Read the [root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

## Assembly
- `Features.DirectorModule.Contracts` (layer 1, no references): what other modules register. Sensors: `IDirectorSensor`
  (`Sample(IDirectorSignalWriter)`: `Add(signalId, value)`, `AddWeapon(damagePerSecond)`), `IDirectorSensorRegistry`,
  `DirectorSignalIds`. Threat cards: `IThreatHandler` (`CanStart` / `Start(ThreatContext)` -> `IThreatRun`; the
  context's `IsForced` is true for a debug start),
  `IThreatRegistry.Register(threatId, handler)`, `ThreatOutcome`, `FinishedThreatRun`, `RegistryHandle`.
- `Features.DirectorModule.Data` (layer 1, no references): `TensionModel` and `TensionPhase`, so a lower module (the
  contracts) can set the limits.
- `Features.DirectorModule` (layer 7; references: Contracts, Data, GameCoreModule.Contracts, Ship, PlayerLife,
  DebugModule.Contracts, NetworkModel, Mirror, Zenject): the director, its sensors and debug. Installed by
  `DirectorModuleInstaller` in `GlobalSceneInstaller`; `TensionModel`, `DirectorSignals` and `DirectorDifficultyModel` in
  `DataInstaller`; `DirectorConfiguration_Default` in `ConfigurationInstaller` (Addressables `Configurations`).
- Tests: `Features.DirectorModule.Editor.Tests` (`Scripts/Editor/Tests`).

## Tension model (server, not synced)
`TensionModel`: `Tension` 0..1 for the whole crew, the director's `Phase`, and the active contract's `Floor` / `Ceiling`
(0..1, a floor above the ceiling is lowered to it). Anything on the server may `Add` to it.
- **Raised by:** a started card (its tension x `TensionOnCardStart`, 0.5); a hit on the hull while the ship cruises
  (`HullDamageTensionSystem`: the damage after armor / `HullMax` x `TensionPerHullShare`, 2, so losing 10 % of the hull
  is +0.2).
- **Falls** (`TensionDecay`): `DecayPerSecond` (0.03) once `DecayDelaySeconds` (3 s) passed since it last rose, whoever
  raised it.
- **Reset** to 0 and calm when a cruise starts and when it ends; the limits stay.
- **Limits** come from the contract: `ContractDefinition` `_tensionFloor` / `_tensionCeiling`, set by ContractModule's
  `ContractTensionLimitsSystem` from the active contract; no contract = 0..1.

## How it works (server)
- Runs only while the ship cruises (`ShipRunPhase.Cruise`) and the configuration is enabled (`DirectorSystem`).
- **Sensors** (every `SampleIntervalSeconds`, 1 s; `Scripts/Sensors`): `ShipDirectorSensor` (loop, hull share, broken
  modules, open breaches, speed), `CrewDirectorSensor` (living players from `IPlayerBodyRegistry.ServerBodies`, living
  ones overboard through `IShipOverboardQuery`). `DirectorSampler` adds `shooters` (living on board, at least 1),
  `crew_damage_per_second` (no weapon sensors yet, so 0) and `tension`. Other modules' sensors: ContractModule's
  `players_at_poi` and `parcel_on_board` (1 while the contract's parcel is on board).
- **Phases** (`TensionPacing`): calm for its length (18-25 s, no cards) -> build-up until the tension reaches
  `PeakTension` (0.7) or its max seconds pass (35 s: every round reaches a peak; its min seconds are not used; cards up
  to 0.5, 60 % of the budget but at least 0.5, one every 11 s) -> peak for its length (20-25 s; cards up to 1, 120 % of
  the budget but at least 0.75, one every 5 s) -> relief for at least its min (20 s) and until the tension falls to
  `ReliefEndTension` (0.25), at most its max (40 s; no cards) -> calm...
- **Rest by crew size** (`_restSecondsByLivingPlayers`): calm and relief last longer for a small crew (x1.6 alone, x1.3
  for two, x1.1 for three, x1 for four).
- **Budget** (`ThreatBudgetRule`), in card tension (a card of 0.3 costs 0.3): `BaseBudgetByLoop` (loop 0: 1 -> loop 6:
  3, linear) x every `BudgetModifier` curve at its signal (living 1 -> 0.65 ... 4 -> 1.4; hull share below 0.5 -> 0.5-0.6;
  broken modules 1 -> 0.85, 2 -> 0.7; speed 1.5 -> 1.1) x the difficulty multiplier (`_difficultyMultiplier`, the debug
  window overrides it in play). A phase gets its share when it begins.
- **Cards** (`ThreatSelector`): a card is a `ThreatDefinition` in the configuration (id, name, tension 0..1, amount,
  weight, weight modifiers, cooldown, first loop, conditions over signals); its handler is registered by its module under the same id. A
  pick: handler registered, tension within the phase's max **and the contract's ceiling** (`min` of both) and within the
  budget left, loop, cooldown, not the same card twice in a row, conditions, `CanStart`; in a peak, cards at or above
  the contract's floor first (lighter ones only when none of them can come); then by weight. A failed start keeps the
  budget. **Weight modifiers** (`ThreatWeightModifier`, since 2026-12-06): a curve over a signal multiplies the card's
  weight (`ThreatWeightRule`: weight x every curve at its signal of the last sample, a missing signal x1, never below
  0), so a card comes more often where it fits; positive cards use them too.
- **Positive cards** (`ThreatDefinition._isPositive`, since 2026-12-04): a reward for the crew, not a threat. Never
  picked by `TryPick` (calm, build-up, peak); `PositiveCardPacing` rolls `_positiveCardChancePerRelief` (0.5) once when
  a relief begins (`BeginPhase`, also a forced relief; not a hold's relief) and, while that roll holds, the director
  tries `ThreatSelector.TryPickPositive` on every sample (1 s): weight, loop, cooldown, conditions and `CanStart` as for
  a threat, no budget, no phase or contract limit, no floor, and the threats' no-repeat rule does not count it. The
  first one that starts uses the relief's turn up (at most one per relief). It costs no budget and adds no tension. A
  forced start (debug) adds no tension either.
- **Fairness:** no new card while the whole living crew drifts overboard.
- **One card at a time** (`CardOverlapRule`): no new threat while a threat still runs or a positive card stands (the
  trader's island, until the ship leaves it), and no positive card while either runs. Cards that do everything at once
  (breach) never block; the meteor shower runs while its meteors fly, a tentacle while it holds on. A debug
  start ignores the rule.
- **Pressure holds** (`_holds`, `DirectorHoldRule`): while all of a hold's conditions hold, a relief hold sends the
  director to relief and keeps it there; a pause hold (`_isRelief: 0`) only stops new cards. Shipped: `open_breaches`
  (pause at `open_breaches >= 3`) and `players_at_poi` (relief while `players_at_poi >= 1`: a living player within a
  contract point's calm radius (`PoiVariantDefinition.DirectorCalmRadius`: the clear radius plus `_directorCalmMargin`,
  100 m), on its islands or on the ship stopped near it; ContractModule's `ContractPoiDirectorSensor`).
  When a relief hold begins it cancels the threats still running (`IThreatRun.Cancel`; the meteor shower drops its
  meteors still to launch, the ones in flight finish); a pause hold lets them run on; positive cards are never cancelled.
- **Shipped cards** (`DirectorConfiguration_Default`): `ship_random_breach` (0.15, weight 0.15: rare, cooldown 240 s, while
  `hull_share > 0.3` and `open_breaches < 1`), handler in ShipDamageModule (`ship_random_breakdown` was removed on
  2026-12-06); `ship_meteor_shower` (0.4, amount 8 meteors, weight 1, cooldown
  60 s), handler in [MeteorModule](../MeteorModule/AGENTS.md); `ship_tentacle_anchor` (0.5, weight 1, cooldown 90 s;
  runs until the tentacle dies), handler in [TentacleModule](../TentacleModule/AGENTS.md); `ship_watcher_thieves`
  (0.45, weight 0.6 x4 while `parcel_on_board` is 1, cooldown 90 s; runs while any watcher is around), handler in
  [WatcherModule](../WatcherModule/AGENTS.md); positive `rest_trader`
  (weight 1, cooldown 180 s; runs while its island stands), handler in [TraderModule](../TraderModule/AGENTS.md); positive `rest_flyby` (weight 1, cooldown 120 s; runs while the corvette
  passes), handler in [FlybyModule](../FlybyModule/AGENTS.md).
- **A new card:** a handler class in its module (`IThreatHandler`, registered in `Initialize`) plus an entry in
  `DirectorConfiguration_Default`. **A new signal:** a sensor (`IDirectorSensor`, registered in `IDirectorSensorRegistry`)
  and an id; conditions and modifiers name it in the configuration. The director's code does not change.

## Debug
Debug window -> Director (host, `DirectorDebugSystem`): "Log state" (tension, phase, floor / ceiling, the phase's budget
left, difficulty, active hold, in the log: the window has no read-only values), "Tension" (slider 0..1, opens at the
current tension; in cruise), "Difficulty multiplier" (slider 0..3), "Force peak", "Force relief" (in cruise),
"Start: <card>" per card (starts it now whatever the phase, the budget and the limits; the card's own checks still
apply; it starts with `ThreatContext.IsForced`, so a card may drop a rule meant only for the director's own picks).
Every phase start and card start is logged with `[Director]`.

## Known limits
- Not checked in Play mode or with two players; only the EditMode tests cover it.
- No weapon sensors (turrets, hand weapons): `crew_damage_per_second` is always 0 and no modifier uses it.
- The tension is server-only and not shown to players; POI content is not picked by tension yet.
- `TensionDecay` starts the delay on the first tick that sees the rise, so the real delay is up to one frame longer.

## Tests
`Features.DirectorModule.Editor.Tests`: `TensionModelTests` (clamping, limits, reset, change events),
`ThreatWeightRuleTests` (no modifiers, the curve at the signal, a low signal, a missing signal, never below 0),
`TensionPacingTests` (calm -> build-up, build-up -> peak by tension and by timeout, peak -> relief, relief's min, its
wait for the tension, its max, the rest scale), `TensionDecayTests` (the delay, the fall, a new rise restarts the delay,
never below 0), `ThreatSelectorTests` (max tension / ceiling, budget, floor preference and fallback, cooldown, no
repeat, no handler, a refusing handler, reset; a positive card is never a threat pick, the positive pick takes only
positive cards, needs no budget, waits for its cooldown and min loop, skips a refusing handler, does not count as the
last threat), `PositiveCardPacingTests` (due only in a relief, by the chance, chance 0, one per relief, dropped when the
relief ends, rolled again next relief).
