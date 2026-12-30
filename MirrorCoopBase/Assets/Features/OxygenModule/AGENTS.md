# OxygenModule — the player's air off the platforms

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The space-dive prototype's timer (2026-12-15): a player off the platforms breathes from a tank; back on a platform the
tank refills. With an empty tank a player holds on for `Grace Seconds` 3, then dies unless they reach air. The drill's crusher
spends the same air. The jetpack's bursts did too until 2026-12-29, they have their own fuel now
([BackpackFlightModule](../BackpackFlightModule/AGENTS.md)): it refills inside the bubble marked `Is Shop` (`AirZones.IsNearShop`).

## Status
Prototype. Checked on the host in Play mode in `DiveScene`: placed 45 m off the platform the air ran down 30 → 0 in
30 s, the HUD bar showed and emptied, then the player died (in about 5 s then, by 20 damage a second); back in
the lobby the tank refilled to full within 3 s and the bar hid. **Not checked with two players, nor with a rejoin.**
Air is spent only in a scene with a respawn place (the dive; `PlayerRespawnModel` of PlayerLifeModule), not in the
lobby.

## Assembly
`Features.OxygenModule` (layer 6; references UpgradeModule, WeaponModule, GrabModule, RunLogModule.Contracts, DiveModule for the first flight, AudioModule, Mirror, Zenject, NetworkModelModule, Mvp, UGUI, ShipModule for the
overboard query, PlayerLifeModule for the bodies and damage).
- Per-player synced model `PlayerOxygen` (atomic, `PerPlayer`; definition
  `NetworkModelModule/GameResources/Definitions/PlayerOxygen.asset`, generated into `Scripts/Generated`): `Oxygen`
  (seconds of air left) and `TankSeconds` (a full tank). A rejoin with the same key gets the air back.
- `PlayerOxygen` (the bridge, on `DummyPlayer`, before `PlayerLifeBody`): on server start sets the tank size from the
  player's tank upgrade (`Tank Upgrade` in the configuration, 20 / 25 / 40 / 60 s since 2026-12-20, [UpgradeModule](../UpgradeModule/AGENTS.md)) and fills a new key's tank;
  `OxygenSystem` resizes it when the crew buys the next level.
- `OxygenSystem` (server, every frame): for every living server body, where `AirZones` finds no air the tank runs down a
  second per second, where it does it refills to full over
  `RefillSeconds`; with an empty tank for `Grace Seconds` (3 since 2026-12-29, always, whatever the health; was 20 damage
  a second, 5 s at full health; alone, with nobody to help after a faint, `Alone Grace Seconds`, 6 since 2026-12-29, was 3 too) the player faints or dies (`DamageType.Suffocation`); running out of air takes no health, any air starts the
  count again. A dead body's tank is kept full, so whoever comes back breathes.
- Fainting and a crewmate's help (since 2026-12-21, `Scripts/Faint`): where the grace is over,
  `FaintService` (server) lets the player faint instead (`IsFainted` in the `PlayerLife` model) while there is another player who has
  not fainted (the dead count, they are back in a moment): limp, no controls, the rope lets go, `Faint Seconds` 15. Any air in the
  tank wakes them with full health: a crewmate's, or a bubble's they drift or are pulled into. Then, or with nobody left to help, they
  die. Alone nothing changes. `CrewmateAirShare` (on `DummyPlayer`, with the trigger `AirShareZone` around the body, on only while
  fainted): a crewmate within reach holds E for `Share Hold Seconds` 1.2 and gives `Shared Air Share` half of the air they have. The view
  of the fainted goes from `Faint Blackout Start` 0.35 to `End` 0.85, black at once if they die of it. Run log: `fainted`,
  `shared_air`, `came_to`. The marker on them is DiveTutorialModule's.
- What else burns the air goes through `PlayerOxygen.ServerSpend`. `WeaponCrushAirSystem` (server): a hit that crushes a
  rock off the platforms (`WeaponCrushModel`, reported by `DiveAsteroidHealth`) burns the weapon's `Air Per Crushing Hit` (the
  drill's crusher, 0.5, about 5 a second); drilling that needs no crushing burns none; `tool_air_s` in the run log.
- The first flight of a run, from the start to the shop, has its own supply (`First Flight Seconds` 150 since 2026-12-20,
  was 240: enough without hurrying, see DiveTutorialModule): while DiveModule's
  `DiveFirstFlightModel` has the player, the tank is that big.
- What the local player sees and hears (`Scripts/AirLoss`, since 2026-12-19, no text): `AirLossSystem` drives
  `AirLossView.prefab` (two global volumes, priority 110 / 111) and `AirLossHeart` (`event:/Gameplay/Sfx/Player/player_heart`,
  a looped 2D event only this player hears). Below `Low Share` 0.3 of the tank (since 2026-12-30, the same number as the red HUD line; was the last 6 s, only 10 % of the best tank) the edges are seen at once at `Low Edges` 0.35 and close in, the most at no air (the strength is the
  profile's vignette: 0.7, was 0.75, the user's pick 2026-12-20), and the
  heart grows from `Heart Start Volume` 0.25 to 1; with no air the whole view can also fade over the grace, up to
  `Most Blackout Alive` (0 since 2026-12-20: off, was 0.35); dead it is silent at once and black from `Death Blackout Delay` 1.3 s after the death
  (since 2026-12-21, was at once: the limp body is seen first; fully black at about 2.1 s, the player is moved at 3 s) until the player is back. The volumes darken only the
  picture; the HUD drawn over it fades by the same share (`HudVisibilityModel.Darkness`, since 2026-12-27, was seen over the black screen).
- `OxygenRule` (pure): the step, the share and the empty check.
- HUD: `OxygenView` in `GameHudWindow.prefab` (the `Oxygen` object, top left: since 2026-12-27 "O₂", a thin line
  ([HudStyleModule](../HudStyleModule/AGENTS.md)) and the seconds under it, "38 / 50"; was a framed bar; since
  2026-12-20 a better tank is a longer line: 300 wide for the first tank plus `Width Per Extra Second` 8, so 300 / 340 / 460 / 620
  over the upgrade's levels, `Max Width` 660 since 2026-12-27, was 760 and ran into the ship's bar; the first flight's bigger supply keeps the length), `OxygenPresenter` (the local body's tank through `IPlayerBodyRegistry.LocalBody`): shown only while the tank is
  not full or the jetpack's fuel still fills near the shop (`RefillHudModel`: both leave the HUD together), the low colour pulsing below `LowShare`.
- Where there is air (since 2026-12-20, was "on a platform"): inside a bubble (`AirZone`, the sphere's own size), adrift or
  standing. Up to `Owned Meters` 15 past its surface the bubble alone decides; farther away, at a platform with no bubble (the
  start platform), whoever is not overboard (`IShipOverboardQuery`) breathes. Gravity and the drift still go by the
  overboard area, not by the bubble.
- The bubble's look (`AirBubble` under `DivePlatform` in `DiveScene`, since 2026-12-20): a see-through sphere
  with no collider round the shop's platform, seen from both sides (`AirBubble.shader`, look in `AirBubble.mat`). It
  breathes slowly, and `AirBubbleRipples` sends a wave from where a player goes through it (each peer by the bodies it
  shows; brighter for a faster player). What is in its `Crafts` (the trader's van in its arrival cutscene) makes two
  stronger waves: when it touches the surface and when all of it is through.
- `OxygenConfiguration` (Addressables `OxygenConfiguration_Default`): `Spends Air` on since 2026-12-19 (was
  off; off: the air is never spent, the tank stays full), refill 3 s, grace 3 s, low
  below 30 %.

## Tests
`Features.OxygenModule.Editor.Tests`: `OxygenRuleTests` (runs down off a platform, stops at zero, an empty tank fills
over the refill time, never overfills, the share, the empty check, the bar's width), `AirLossRuleTests` (the edges below the low share, the heart's volume, the fade over the grace), `AirBubbleCrossingTests` (a step through the surface, either way), `AirZonesTests` (inside, just outside, far away).
