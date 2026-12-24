# DroneModule — the crew's drones in the dive

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Status: since 2026-12-22, a first version made of primitives (to be replaced by art). Nobody owns a drone; they work for
the whole crew.

## What there is
- **Drill drones** (`Drill/`): fly out to the nearest rock they may take and drill it until it breaks (a beam to it,
  a spinning bit); the crystals go as from any broken rock, to the player nearest to it. Upgrade `drill-drones`
  (crew-wide, 250 / 450 / 700, from the crew's level 12, in the shop's Automation tab): each level is one more drone. Upgrade
  `drill-drone-power` (since 2026-12-23): 12 / 24 / 40 / 60 damage a strike, and a bigger rock it may take
  (`Drill Max Health By Damage Level` 20 / 220 / 500, the last one for the levels after it; was tied to the count).
- **Collector drones** (`Collector/`): fetch the crystals hanging in space (DiveModule's `DiveDroppedCrystals`: those
  that did not fit a pocket, a dead player's), take as many crystals of a drop as they have
  room for (`ServerTake`; was the whole drop until 2026-12-23), go on to the next drop until they are full or nothing is
  left, and carry them to the trader (a glowing
  crystal under it) and sell it into the crew's wallet. Upgrade `collector-drones` (crew-wide, 300 / 550, from level 6 since 2026-12-25: the collectors come first, they bring back what the players leave behind): each
  level is one more drone. Upgrade `collector-drone-cargo` (since 2026-12-23): 40 / 100 / 250 crystals a trip.
- `DroneHangar` (on the `CrewWallet` object in `DiveScene`): on the server it keeps as many drones of each kind flying as
  the crew's levels say (spawns or removes them) and answers the drones: home (`DivePlatform`), the trader (`ShopKiosk`),
  the rocks (`DiveRockRegistry`; with none in reach the drone takes the nearest far rock, `DiveFarRockWaker`), the drops, the wallet; numbers on it (`Search Meters` 140, a strike every
  `Drill Seconds` 0.4). `DroneTargetClaims` keeps two drones off the same target.
- `DiveDrone` (both prefabs, `GameResources/Prefabs`): the server flies it (`FlyTo`, `Hover`), a network transform
  carries it (`Sync Direction` must be Server To Client: with Client To Server and no owner nobody but the host saw it
  move, until 2026-12-24); `ServerShowWork` / `ServerShowCargo` are synced and every peer draws the beam and the cargo.
- The brains are behaviour trees (BehaviourTreeModule, server only): `DrillDroneTree` (pick a rock → fly → drill, else
  hang about home), `CollectorDroneTree` (sell when full or with nothing left to fetch, else pick a drop → fly → take, else hang about home);
  the steps are in `DrillDroneBrain` / `CollectorDroneBrain`, the runners give the brain the drone and the hangar.

## Known limits
- Checked on the host only, by raising the levels in code (3 drill, 2 collectors): 5 drones, 25 fewer rocks in 30 s,
  the collectors sold a drop and the crystals over a full pocket. Bought in a playtest on 2026-12-24, where the client did not see them; the fix is not checked with two
  players; the BT Inspector not tried on them.
- No collision: drones fly through rocks and players. No sound.
- A drill drone's crystals fly to the nearest player however far.

## Assembly
`Features.DroneModule` (layer 8): DiveModule, ShopModule, UpgradeModule, BehaviourTreeModule (+ Network), Mirror,
Zenject. No tests of its own yet.
