# DroneModule — the crew's drones in the dive

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Status: since 2026-12-22, a first version made of primitives (to be replaced by art). Nobody owns a drone; they work for
the whole crew.

## What there is
- **Drill drones** (`Drill/`): fly out to the nearest rock they may take and drill it until it breaks (a beam to it,
  a spinning bit); the crystals go as from any broken rock, to the player nearest to it. Upgrade `drill-drones`
  (crew-wide, 250 / 450 / 700, tiers 3 / 3 / 4 in the Upgrades tab): each level is one more drone and a bigger rock it
  may take (`Drill Max Health By Level` 0 / 20 / 220 / 500: the small ones first).
- **Collector drones** (`Collector/`): fetch the crystals hanging in space (DiveModule's `DiveDroppedCrystals`: those
  that did not fit a pocket, a dead player's), take a whole drop (`ServerTakeAll`), carry it to the trader (a glowing
  crystal under it) and sell it into the crew's wallet. Upgrade `collector-drones` (crew-wide, 300 / 550, tier 4): each
  level is one more drone.
- `DroneHangar` (on the `CrewWallet` object in `DiveScene`): on the server it keeps as many drones of each kind flying as
  the crew's levels say (spawns or removes them) and answers the drones: home (`DivePlatform`), the trader (`ShopKiosk`),
  the rocks (`DiveRockRegistry`; with none in reach the drone takes the nearest far rock, `DiveFarRockWaker`), the drops, the wallet; numbers on it (`Search Meters` 140, `Drill Damage` 12 every
  `Drill Seconds` 0.4). `DroneTargetClaims` keeps two drones off the same target.
- `DiveDrone` (both prefabs, `GameResources/Prefabs`): the server flies it (`FlyTo`, `Hover`), a network transform
  carries it; `ServerShowWork` / `ServerShowCargo` are synced and every peer draws the beam and the cargo.
- The brains are behaviour trees (BehaviourTreeModule, server only): `DrillDroneTree` (pick a rock → fly → drill, else
  hang about home), `CollectorDroneTree` (sell what it carries, else pick a drop → fly → take, else hang about home);
  the steps are in `DrillDroneBrain` / `CollectorDroneBrain`, the runners give the brain the drone and the hangar.

## Known limits
- Checked on the host only, by raising the levels in code (3 drill, 2 collectors): 5 drones, 25 fewer rocks in 30 s,
  the collectors sold a drop and the crystals over a full pocket. Not bought through the shop by hand; two players not
  checked; the BT Inspector not tried on them.
- No collision: drones fly through rocks and players. No sound.
- A drill drone's crystals fly to the nearest player however far.
- The shop nodes use the first Upgrades node's icon.

## Assembly
`Features.DroneModule` (layer 8): DiveModule, ShopModule, UpgradeModule, BehaviourTreeModule (+ Network), Mirror,
Zenject. No tests of its own yet.
