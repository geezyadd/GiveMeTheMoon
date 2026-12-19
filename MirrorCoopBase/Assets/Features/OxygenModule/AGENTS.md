# OxygenModule — the player's air off the platforms

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The space-dive prototype's timer (2026-12-15): a player off the platforms breathes from a tank; back on a platform the
tank refills. An empty tank hurts every second until the player dies or gets back. No jetpack yet: when it comes, its
thrust spends the same air.

## Status
Prototype. Checked on the host in Play mode in `DiveScene`: placed 45 m off the platform the air ran down 30 → 0 in
30 s, the HUD bar showed and emptied, then 20 damage a second (`Suffocation`) killed the player in about 5 s; back in
the lobby the tank refilled to full within 3 s and the bar hid. **Not checked with two players, nor with a rejoin.**
The lobby's islands count as platforms the same way, so a player drifting off a lobby island runs out of air too.

## Assembly
`Features.OxygenModule` (layer 6; references UpgradeModule, Mirror, Zenject, NetworkModelModule, Mvp, UGUI, ShipModule for the
overboard query, PlayerLifeModule for the bodies and damage).
- Per-player synced model `PlayerOxygen` (atomic, `PerPlayer`; definition
  `NetworkModelModule/GameResources/Definitions/PlayerOxygen.asset`, generated into `Scripts/Generated`): `Oxygen`
  (seconds of air left) and `TankSeconds` (a full tank). A rejoin with the same key gets the air back.
- `PlayerOxygen` (the bridge, on `DummyPlayer`, before `PlayerLifeBody`): on server start sets the tank size from the
  crew's tank upgrade (`Tank Upgrade` in the configuration, 30 / 40 / 50 / 60 s, [UpgradeModule](../UpgradeModule/AGENTS.md)) and fills a new key's tank;
  `OxygenSystem` resizes it when the crew buys the next level.
- `OxygenSystem` (server, every frame): for every living server body, off the platforms (`IShipOverboardQuery`, the
  same "overboard" that starts the drift) the air runs down a second per second, on a platform it refills to full over
  `RefillSeconds`; with an empty tank every `SuffocationTickSeconds` the body takes `SuffocationDamage`
  (`DamageType.Suffocation`). Dead bodies are skipped.
- `OxygenRule` (pure): the step, the share and the empty check.
- HUD: `OxygenView` in `GameHudWindow.prefab` (the `Oxygen` object: a thin vertical tank to the left of the inventory
  bar), `OxygenPresenter` (the local body's tank through `IPlayerBodyRegistry.LocalBody`): shown only while the tank is
  not full, the low colour pulsing below `LowShare`.
- `OxygenConfiguration` (Addressables `OxygenConfiguration_Default`): `Spends Air` off since 2026-12-16 (the air
  is never spent, the tank stays full; on: spent off the platforms as below), refill 3 s, 20 damage every 1 s, low
  below 30 %.

## Tests
`Features.OxygenModule.Editor.Tests`: `OxygenRuleTests` (runs down off a platform, stops at zero, an empty tank fills
over the refill time, never overfills, the share, the empty check).
