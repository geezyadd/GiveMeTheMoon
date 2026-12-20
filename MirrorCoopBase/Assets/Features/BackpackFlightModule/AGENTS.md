# BackpackFlightModule — the backpack's bursts in open space

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea (2026-12-20)
With nothing bought a player in open space can hardly move by themselves: the rope is the way to fly. The backpack is an
upgrade that buys bursts: **Space** while adrift throws the player where the move keys point (with none, where they look)
and burns air of the tank. So the tank, the rope and the backpack pull on the same resource.

## Assembly
`Features.BackpackFlightModule` (layer 7; references CharacterMovableModule, CameraModule.Contracts, HintModule.Contracts,
OxygenModule, UpgradeModule, RunLogModule.Contracts, Mirror, Zenject).

## How it works
- The upgrade `BackpackUpgrade` (id `backpack`): the speed one burst gives, 0 / 18 / 26 / 36 m/s.
- `BackpackFlightConfiguration` (Addressables `BackpackFlightConfiguration_Default`): air per burst by level (3 / 2.5 /
  2 s), how long it pushes (0.3 s), the gap between two (0.5 s), and how far bursts in a row add up (1.5 of one).
- `PlayerBackpackFlight` (on `DummyPlayer`): the owner's peer pushes its own body at once (`BackpackBurst`, pure; it never
  brakes a faster body), the server takes the air (`PlayerOxygen.ServerSpend`), the other peers see the jet
  (`BackpackJet` on the chest bone: the trail of the trader's van, `ShopVanTrail`, made smaller and short; always down along
  the body, whatever way the burst goes). No burst while standing on a rock, knocked down, or with less air than it burns.
- The free push of the move keys adrift (`ShipOverboardConfiguration_Default`) went down with it: acceleration 3 → 2, top
  speed 4 → 2 m/s. It stays so that nobody is stranded.
- The hint "Backpack burst" shows in the corner while a burst is possible (`BackpackHintModel` → `FlightHintModel`).
- The run log counts `bursts` and `burst_air_s`.

## Tests
`Features.BackpackFlightModule.Editor.Tests`: `BackpackBurstTests`.
