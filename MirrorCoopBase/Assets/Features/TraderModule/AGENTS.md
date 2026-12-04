# TraderModule — the trader

The director's first **positive** card `rest_trader`: in flight a small island with a working shop kiosk appears ahead
of the ship, below its flight plane. The crew drops onto it, buys from the normal shop catalog, carries the goods back
to the ship and flies on. Read the [root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

## Assembly
`Features.TraderModule` (layer 5; references: Ship, DirectorModule.Contracts, FlightFieldModule.Contracts,
GameCoreModule.Contracts, Game.Connection, NetworkModel, Mirror, Zenject). The kiosk on the prefab is ShopModule's
`ShopKioskInteractable`; the code does not reference ShopModule. Installed by `TraderModuleInstaller` in
`GlobalSceneInstaller`; `TraderConfiguration_Default` in `ConfigurationInstaller` (Addressables `Configurations`).
Tests: `Features.TraderModule.Editor.Tests`.

## How a trader goes
- **The card** (`DirectorConfiguration_Default`): `rest_trader`, `_isPositive` on, tension 0, weight 1, cooldown 180 s.
  The director starts it only in a relief, by its chance per relief, with no budget and no tension (see "Positive
  cards" in [DirectorModule](../DirectorModule/AGENTS.md)).
- **Start** (server, `TraderThreatHandler`): only in cruise, with the ship bound and no trader island of this flight
  still standing. `TraderPlacement` tries `PlacementAttempts` (8) random distances `MinAheadMeters`..`MaxAheadMeters`
  (250-350 m) straight ahead along the ship's heading on the ground plane (`TraderPlacementRule`), `HeightOffsetMeters`
  (-14 m) from the ship's height (the flight plane), random yaw; a place counts only when `IFieldRockQuery` finds no
  field rock within `RockClearanceMeters` (15 m: the island is about 21 x 20 m) of its middle. No clear place = the card
  fails (`[Trader] no place clear of rocks ahead of the ship`) and the director keeps its turn.
- **Spawn** (`TraderPlatformServer`): through `IInstantiator` (the island's `OverboardArea` registers, the kiosk gets its
  services), then `NetworkServer.Spawn`; the pose travels in the spawn message (no transform sync). Clients register
  the prefab on every client start (`TraderPrefabRegistrationSystem`).
- **The run** (`TraderThreatRun`) lasts while the island stands.
- **Despawn** (server, `TraderPlatformSystem`): once the island lies **behind** the ship's heading and farther than
  `DespawnDistanceMeters` (300 m) on the ground plane (`TraderLeftBehindRule`; a far island ahead stays, so a fresh one
  is never taken at once, and a crew that turns away leaves it behind too); with the flight field (`IFieldPoiListener`:
  the field taken down at landing, a wreck, a run reset, or a new field published). It stays during the landing and is
  gone once the ship stands at the station.
- **World shift** (`TraderPlatformWorldShift`, `IWorldShiftFollower`): the server moves its island, a remote client its
  copy (found by the `TraderPlatform` mark).

## The island (`GameResources/Prefabs/TraderPlatform.prefab`)
- An unpacked copy of ContractModule's `PoiPlatform_Island.prefab` (the single middle island, its 52 rock colliders as
  the `OverboardArea` floors, no return point) without the contract parts (`ContractPoiPlatform`, `ContractPoiObject`,
  the slots); root `NetworkIdentity` + `TraderPlatform` + `OverboardArea`. In flight the overboard rule counts it as
  ground, so the crew stands and walks on it.
- `ShopKiosk`: a copy of the station pad's kiosk with its `DeliveryPoint` and `DeliveryPad` (StationPad.prefab is not
  changed), sign "TRADER", `ShopKioskInteractable._worksInFlight` on (see "Flight kiosk" in
  [ShopModule](../ShopModule/AGENTS.md)). Bought items land on its pad on the island.
- `Shopkeeper`: the humanoid dummy (`Global/Packages/HumanoidDemo`) behind the counter facing the customers; static:
  its Animator is off, the arms are posed down in the prefab, no ragdoll, no network sync.
- Neon: eight `NeonLamp` prefab instances standing on the island's edge (pink and cyan alternately) and two lying along
  the kiosk sign (pink over, cyan under); bloom comes from the global volume.

## Debug
Debug window -> Director -> "Start: Trader" (host, in cruise) places it now (the card's own checks apply: cruise, no
trader standing, a place clear of rocks).

## Known limits
- Checked on a host only (2026-12-04): spawned 265-285 m ahead and 14 m below, the kiosk opened by interact in cruise,
  a propeller bought landed on the island's pad, the island went away once left 300+ m behind and at landing. Not
  checked with a second player: like the contract points, the island's `OverboardArea` registers only on the server
  (no `ZenAutoInjecter`).
- No sonar contact or marker: the crew finds it by eye (the neon). A ship at full speed passes it in seconds; the crew
  has to slow down with the throttle.
- The rock check only looks at field rocks within 15 m of the island's middle, not along the ship's way to it.
- Uses the normal shop catalog; no own assortment yet.

## Tests
`Features.TraderModule.Editor.Tests`: `TraderPlacementRuleTests` (ahead along the heading and below the plane, only the
ground heading counts, the yaw), `TraderLeftBehindRuleTests` (far ahead stays, close behind stays, far behind goes, a
ship turned away leaves it, height does not count).
