# FlybyModule — the ship flyby

The director's positive card `rest_flyby`: in a relief a neon ship, one of four picked at random, crosses straight above
or below the cruising ship. It
is only to be looked at: no colliders, no gameplay. Read the [root AGENTS.md](../../../../AGENTS.md) first. Change this
module's description here.

## Assembly
`Features.FlybyModule` (layer 5; references: Ship, DirectorModule.Contracts, FlightFieldModule.Contracts,
GameCoreModule.Contracts, Game.Connection, AudioModule, FMODUnity, Mirror, Zenject). Installed by `FlybyModuleInstaller` in
`GlobalSceneInstaller`; `FlybyConfiguration_Default` in `ConfigurationInstaller` (Addressables `Configurations`).
Tests: `Features.FlybyModule.Editor.Tests` (`FlybyPathRuleTests`: the duration, straight above the ship at the
crossing height half way for several courses, below over the whole pass, the course's direction, flat at the speed,
done past the end).

## How a flyby goes
- **The card** (`DirectorConfiguration_Default`): `rest_flyby`, `_isPositive` on, tension 0, weight 1, cooldown 120 s.
  The director starts it only in a relief, by its chance per relief, with no budget and no tension, weighed against
  the trader (see "Positive cards" in [DirectorModule](../DirectorModule/AGENTS.md)).
- **Start** (server, `FlybyThreatHandler`): only in cruise, with the ship bound and no flyby still passing.
  `FlybyPathPlanner` draws a pass (`FlybyPathRule`) on the ground plane along a random course (any direction, not tied
  to the ship's heading), from `PassHalfLengthMeters` (250 m) before the crossing to as far after it, at
  `RelativeSpeed` (45 m/s, so about 11 s). At the middle of the pass it shares X and Z with the ship: straight above or
  below it (`AboveChance` 0.5) at the crossing gap `MinCrossingGapMeters`..`MaxCrossingGapMeters` (22-45 m) plus the
  picked ship's own half height (`FlybyShip._halfHeightMeters`), so the gap is from our ship to its hull and a big ship
  passes as far from the deck as a small one. It comes out of the haze (hidden past 260 m) and goes back in; the gap is
  the one knob for how close it comes (120-190 m in the haze was too far to see).
- **Which ship:** `FlybyThreatHandler` picks one of `ShipPrefabs` at random per pass.
- **The pass is in the ship's frame** (`FlybyPath`: start offset from the ship and velocity relative to it, both fixed at
  the start): it crosses at the same distance whatever the ship's speed or turns.
- **Network** (`FlybyServer`): the server spawns the picked prefab through `IInstantiator` and
  `NetworkServer.Spawn`; the pass and its start time (`NetworkTime`) are `FlybyShip`'s SyncVars, so they travel in the
  spawn message (no transform sync). Every peer places it in `LateUpdate` from its own copy of the run's ship
  (`IShipPositionSource`), so it moves as smoothly as that ship. A remote client builds its copy through the container
  (`FlybyPrefabRegistrationSystem` registers every prefab with a spawn handler on every client start), so the copy gets
  its injection.
- **End** (server, `FlybySystem`): despawned once the pass is over, when the run's ship is gone, and with the flight
  field (landing, a wreck, a run reset, a new field). The card's run (`FlybyThreatRun`) lasts until then; while it runs
  the director starts no other card (one card at a time).

## The ships (`GameResources/Prefabs`)
Each prefab: root `NetworkIdentity` + `FlybyShip` (with `_halfHeightMeters`) + `FlybyShipSound`; `Model/Hull` the pack's
model with our URP materials (`GameResources/Materials`, made from the pack's textures: base, normal, metallic, AO, the
glow map as emission; the packs' own materials use the built-in shaders); `Neon`: 8 ShipModule `NeonLamp` instances, two
along each side, top and bottom, all `Neon_Violet` (`Tube`'s material overridden); bloom comes from the global volume.
The nose is +Z on every model. The packs are in `Global/Packages/CGPitbull/` (demo scenes and PSD files removed).

| Prefab | Pack model | Size (m) | Half height |
|---|---|---|---|
| `FlybyCorvette` | `F3_Corvette/Meshes/F3_Grey` (Model scale 0.6) | 67 x 43 x 14 | 7.0 |
| `FlybyFighter` | `SF_Fighter/Meshes/SF_Free-Fighter` | 26 x 20 x 10 | 4.9 |
| `FlybySparrow` | `Sparrow_Fighter/Meshes/Sparrow_grey` | 24 x 26 x 12 | 6.2 |
| `FlybyBattleship` | `USS-Virginia/Meshes/USS-Virginia_dark` (with its turrets) | 110 x 61 x 42 | 21.0 |

The fighters' tubes are 0.35 m thick, the corvette's 0.8 m, the battleship's 1.3 m. A new ship: a prefab like these
(its own `_halfHeightMeters`) added to `FlybyConfiguration_Default._shipPrefabs`.

## Sound
`FlybyShipSound` (on every prefab's root, every peer): the looping 3D event `event:/Sfx/SpaceShip/passing_ship` (bank
`Ship`) through `IAudioService.CreateInstance`: started at the ship when it appears, moved with it every
`LateUpdate` (`SoundInstance.SetPosition`), stopped with its fade (`Dispose`) when it goes away. How far it is heard is
the event's spatializer distances in FMOD Studio.

## Debug
Debug window -> Director -> "Start: Ship flyby" (host, in cruise) starts a pass now with a random ship.

## Known limits
- Checked on a host only (2026-12-04), at the station with the pass spawned directly (no cruise) and the old close
  pass: the corvette passed over the deck, its neon lit, and it went away at the end. The fighters, the battleship
  and the gap by half height (2026-12-04) were only looked at in the prefabs. Not checked in cruise or with a second player.
- No engine particles yet. The sound was not listened to: it was hooked up while only the agent editor (without the
  `Ship` bank) answered.
- Nothing keeps the pass clear of field rocks: it flies through them.
