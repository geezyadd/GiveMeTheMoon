# DroneModule — the crew's drones in the dive

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

Status: since 2026-12-22; since 2026-12-28 with their models and flying round obstacles (were primitives that flew through
everything). Nobody owns a drone; they work for the whole crew.

## What there is
- **Drill drones** (`Drill/`): fly out to the nearest rock they may take and drill it until it breaks (a beam to it,
  a spinning bit); the crystals go as from any broken rock, to the player nearest to it. Upgrade `drill-drones`
  (crew-wide, 250 / 450 / 700, from the crew's level 12, in the shop's Automation tab): each level is one more drone. Upgrade
  `drill-drone-power` (since 2026-12-23): 20 / 40 / 50 damage a strike (since 2026-12-30), and a bigger rock it may take
  (`Drill Max Health By Damage Level` 1000 / 2400 / 4000: T2, T3, T4, the last one for the levels after it; was tied to the count).
- **Collector drones** (`Collector/`): fetch the crystals hanging in space (DiveModule's `DiveDroppedCrystals`: those
  that did not fit a pocket, a dead player's), take as many crystals of a drop as they have
  room for (`ServerTake`; was the whole drop until 2026-12-23), go on to the next drop until they are full or nothing is
  left, and carry them to the trader (a glowing
  crystal under it) and sell it into the crew's wallet. Upgrade `collector-drones` (crew-wide, 300 / 550, from level 6 since 2026-12-25: the collectors come first, they bring back what the players leave behind): each
  level is one more drone. Upgrade `collector-drone-cargo` (since 2026-12-23): 40 / 100 / 250 crystals a trip.
- `DroneHangar` (on the `CrewWallet` object in `DiveScene`): on the server it keeps as many drones of each kind flying as
  the crew's levels say (spawns or removes them) and answers the drones: home (`DivePlatform`), the trader (`ShopKiosk`),
  the rocks (`DiveRockRegistry`; with none in reach the drone takes the nearest far rock, `DiveFarRockWaker`), the drops, the wallet; numbers on it (`Search Meters` 300, was 140, a strike every
  `Drill Seconds` 0.4). `DroneTargetClaims` keeps two drones off the same target.
- `DiveDrone` (both prefabs, `GameResources/Prefabs`): the server flies it (`FlyTo`, `Hover`), a network transform
  carries it (`Sync Direction` must be Server To Client: with Client To Server and no owner nobody but the host saw it
  move, until 2026-12-24); `ServerShowWork` / `ServerShowCargo` are synced and every peer shows them (`Look/`):
  `DroneLaserHead` turns the drill drone's laser to the rock and draws the beam, `DroneCargoLook` shows one of the
  collector's three models (empty, half, full). The drone stays upright, leans into its flight, and at work leans only as
  far as the laser cannot look by itself (0 to 65 degrees down).
- **The flight** (`Flight/`, server only, numbers in `DroneHangar`'s `Flight`): `DroneRoute` flies straight while nothing is
  between the drone and its target, else `DronePathSearch` looks for a way round (A* over a loose grid, 60 places a frame)
  and the drone flies to the farthest point of it in sight; it looks again every 0.15 s, so a rock that drifted in is flown
  round too. `DroneMotion` moves the body as a ball of 0.65 m that slides along what it touches, never through.
  `DroneObstacles` is what counts: colliders of the `Solid` layers (no player ragdolls, no triggers) and the far rocks, which
  are only data; a way is looked for as if the players were not there, the body still stops at them. A target with no way
  to it is left alone for 20 s (`DroneTargetClaims.LeaveAlone`), and so is one a drone gets no nearer to for 5 s
  (`DroneStuckWatch`). The route always aims at where the rock is now (until 2026-12-28 at where it was when the drone set
  off: the rock drifted out of the laser's reach and the drone hung there for good). A rock that has drifted against a drone
  does not hold it: it may leave it or slide along it, not go through, and
  a piece of a broken rock that flies at a drone pushes it aside (`DroneMotion.GiveWay`). Home and the trader are in the middle of the station, so
  drones appear, hang about and sell over it (`Spawn Height` 11 m, was 4, inside it two times of three; `Sell Height` 7 m
  over the trader, was 3, inside the shopkeeper).
- **Flames** under the four turbines (`Look/DroneThrusters`, every peer, nothing sent): 0.22 m long while the drone hangs,
  0.75 m at speed, flickering; orange on the drill drone, cyan on the collector (`DroneFlame.shader`, `DroneDrillFlame` /
  `DroneCollectorFlame` materials, the tube `Meshes/DroneFlame`).
- **The body's materials are our copies** (`Materials/Body`, `DroneBody.shader`): the pack's shader writes no depth, so the
  space haze painted over the drones and they looked see-through. A new model of the pack needs its materials copied too.
- The models are `Global/Packages/PLX/DronesRC2` (`FLASH`, `SCOOP_Empty` / `_Half` / `_Full`, 1.14 m wide, scale 1 as the
  artist asks), nested in our prefabs with their colliders taken off: ropes and players do not touch a drone. **Saving
  these prefabs from code sets `_assetId` to 0**: put the old one back, or the clients cannot spawn them.
- The brains are behaviour trees (BehaviourTreeModule, server only): `DrillDroneTree` (pick a rock → fly → drill, else
  hang about home), `CollectorDroneTree` (sell when full or with nothing left to fetch, else pick a drop → fly → take, else hang about home);
  the steps are in `DrillDroneBrain` / `CollectorDroneBrain`, the runners give the brain the drone and the hangar.

## Known limits
- Checked on the host only, by raising the levels in code (3 drill, 2 collectors): 5 drones, 25 fewer rocks in 30 s,
  the collectors sold a drop and the crystals over a full pocket. Bought in a playtest on 2026-12-24, where the client did not see them; the fix is not checked with two
  players; the BT Inspector not tried on them.
- Two drones may fly through each other; a player does not touch a drone. No sound.
- The flight is checked on the host only (2026-12-28: 5 drones, 2 400 frames, drops round and right under the station, no
  drone inside anything).
- A drill drone's crystals fly to the nearest player however far.

## Assembly
`Features.DroneModule` (layer 8): DiveModule, ShopModule, UpgradeModule, BehaviourTreeModule (+ Network), Mirror,
Zenject. Tests: `Features.DroneModule.Editor.Tests`, `DroneFlightTests` (round a platform to right under it, out of a box,
round a far rock, up to a rock's surface, no way to a walled-in target, a body stops at a wall).
