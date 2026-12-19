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
Air is spent only in a scene with a respawn place (the dive; `PlayerRespawnModel` of PlayerLifeModule), not in the
lobby.

## Assembly
`Features.OxygenModule` (layer 6; references UpgradeModule, DiveModule for the first flight, AudioModule, Mirror, Zenject, NetworkModelModule, Mvp, UGUI, ShipModule for the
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
  (`DamageType.Suffocation`). A dead body's tank is kept full, so whoever comes back breathes.
- The first flight of a run, from the start to the shop, has its own supply (`First Flight Seconds` 150 since 2026-12-20,
  was 240: enough without hurrying, see DiveTutorialModule): while DiveModule's
  `DiveFirstFlightModel` has the player, the tank is that big.
- What the local player sees and hears (`Scripts/AirLoss`, since 2026-12-19, no text): `AirLossSystem` drives
  `AirLossView.prefab` (two global volumes, priority 110 / 111) and `AirLossHeart` (`event:/Gameplay/Sfx/Player/player_heart`,
  a looped 2D event only this player hears). From `Darken From Seconds` 10 the edges close in, the most at no air (the strength is the
  profile's vignette: 0.7, was 0.75, the user's pick 2026-12-20), and the
  heart grows from `Heart Start Volume` 0.25 to 1; with no air the whole view can also fade with the lost health, up to
  `Most Blackout Alive` (0 since 2026-12-20: off, was 0.35); dead it is black and silent until the player is back. Screen-space UI is not darkened.
- `OxygenRule` (pure): the step, the share and the empty check.
- HUD: `OxygenView` in `GameHudWindow.prefab` (the `Oxygen` object: a bar in the top left corner, "O₂" and a
  fill in the inventory slots' frame and background, since 2026-12-20; the fill slides left under the track's mask), `OxygenPresenter` (the local body's tank through `IPlayerBodyRegistry.LocalBody`): shown only while the tank is
  not full, the low colour pulsing below `LowShare`.
- `OxygenConfiguration` (Addressables `OxygenConfiguration_Default`): `Spends Air` on since 2026-12-19 (was
  off; off: the air is never spent, the tank stays full), refill 3 s, 20 damage every 1 s, low
  below 30 %.

## Tests
`Features.OxygenModule.Editor.Tests`: `OxygenRuleTests` (runs down off a platform, stops at zero, an empty tank fills
over the refill time, never overfills, the share, the empty check), `AirLossRuleTests` (the edges over the last seconds, the fade with the health).
