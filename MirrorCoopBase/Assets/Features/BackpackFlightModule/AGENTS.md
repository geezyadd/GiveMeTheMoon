# BackpackFlightModule — the backpack's bursts in open space

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea (2026-12-20)
With nothing bought a player in open space can hardly move by themselves: the rope is the way to fly. The backpack is an
upgrade that buys bursts: **Space** while adrift throws the player where the move keys point (with none, where they look)
and burns air of the tank. So the tank, the rope and the backpack pull on the same resource.

## Assembly
`Features.BackpackFlightModule` (layer 7; references CharacterMovableModule, CameraModule.Contracts, HintModule.Contracts,
OxygenModule, GrappleModule, UpgradeModule, RunLogModule.Contracts, Mirror, Zenject).

## How it works
- The upgrade `BackpackUpgrade` (id `backpack`): the speed one burst gives, 0 / 18 / 26 / 36 m/s.
- `BackpackFlightConfiguration` (Addressables `BackpackFlightConfiguration_Default`): air per burst by level (3 / 2.5 /
  2 s), how long it pushes (0.3 s), the gap between two (0.5 s), and how far bursts in a row add up (1.5 of one).
- `PlayerBackpackFlight` (on `DummyPlayer`): the owner's peer pushes its own body at once (`BackpackBurst`, pure; it never
  brakes a faster body), the server takes the air (`PlayerOxygen.ServerSpend`), the other peers see the jet
  (`BackpackJet` on the main bone, `Hips`: the trail of the trader's van, `ShopVanTrail`, made smaller and short; it blows straight down
  that bone and lives in its space, so it stays along the body however it turns and whatever way the burst goes). No burst while standing on a rock, knocked down, or with less air than it burns.
- The move keys push a player adrift weakly again since 2026-12-21 (`Move Keys Push` in `ShipOverboardConfiguration_Default`, was off for a
  day): 2 m/s² up to 2 m/s along the view, free, so a player out of the rope's reach can get to a rock or the platform on the first tank
  (about 40 m) instead of hanging there. It never brakes a faster flight. The debug window's Flight checkbox makes it 10 times stronger.
- The hint "Drift slowly [WASD]" shows in the corner while adrift, "Backpack burst" below it while a burst is possible (`BackpackHintModel` → `FlightHintModel`).
- With a taut rope on a loose body the hint is "Haul it [WASD]" instead (GrappleModule's `GrappleTow.CanTow`).
- The run log counts `bursts` and `burst_air_s`.

## Tests
`Features.BackpackFlightModule.Editor.Tests`: `BackpackBurstTests`.
