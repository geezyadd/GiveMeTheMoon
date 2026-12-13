# DiveModule — the space dive's asteroids

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
The space-dive prototype (2026-12-13): loose physical rocks floating in a ring around `DiveScene`'s platform, to be
pulled with the rope ([GrappleModule](../GrappleModule/AGENTS.md)). No breaking, crystals or respawn yet.

## Status
Prototype. Checked on the host in Play mode: 25 asteroids spawn in `DiveScene`, the server simulates them, the rope
moves them, one put over the platform falls and lies on it. **Not checked with two players.**

## Assembly
`Features.DiveModule` (layer 3; references Mirror, Zenject, WeaponModule.Contracts, NetworkModelModule, FlightFieldModule for the rock break effect).
- `DiveAsteroidField` (NetworkBehaviour on the `DiveAsteroidField` scene object in `DiveScene`; refs: the shape
  prefabs): on the first frame the server side and the injection are both there, the server lays the field out around
  the object (`DiveAsteroidLayout`) and spawns every asteroid into the field's scene (on that frame the lobby can still
  be the active scene). Not in `OnStartServer` / `Start`: Mirror starts a scene object before the scene context injects
  it, and `Start` runs before Mirror spawns it.
- `DiveAsteroidLayout` (pure): each size class's count in a ring (`Inner / Outer Radius`, `Height Spread`), largest first,
  a gap kept between sizes' spheres; a spot that does not fit in 30 tries is skipped; the same seed gives the same field.
- `DiveAsteroid` (on each prefab): mass = `Density` × size³ from the config, the size being the object's scale (carried
  by the spawn), so every peer works out the same mass. Weightlessness is not its own: the prefab's `OverboardDriftBody`
  (ShipModule) puts it under `ShipOverboardItemSystem` like an item, so it drifts with the items' drift damping
  (1.2 / 0.4) off the platform, falls with gravity on it, and is removed past 100 m from every area.
- **Health (2026-12-13):** `DiveAsteroidHealth` (on each prefab) is a weapon target (`IWeaponTarget`, id range
  `0xD1A0…` + netId): the hammer, the drill and every gun damage it on the server; health = `Health Per Meter` (30) × size
  (`DiveAsteroidHealthRule`), so a 0.9 m rock takes 3 hammer blows of 10 and a 6 m one 18; at no health the server
  destroys it (no crystals yet). Just before, the rock **bursts** on every peer with the field rocks' break effect (FlightFieldModule's `IFieldRockBreakEffectPool`: chunks in the rock's own material and dust, sized by the rock's bounds, at the scene root): the host plays it at once (it shares the object with its server, so a call would arrive after the removal), the others through `RpcBreak`, sent before the removal message. Checked on the host: one burst per broken rock. The health is
  a SyncVar; every peer darkens the rock by the damage (`DiveAsteroidDamageTint` on the `Rock` child: the material's
  base colour × white → `Broken Tint` (0.3 grey), through a property block). `DiveAsteroidHitbox` on the `Rock`
  collider gives a ray the target id. The rocks are on layer Default, which the hammer and the pistol strike.
- Prefabs `GameResources/Prefabs/DiveAsteroid_A/B/C` (PolyOne `SM_Rocks_02/09/05`, normalised to 1 m, convex mesh
  collider): `NetworkIdentity`, `Rigidbody` (gravity on), `OverboardDriftBody`, `NetworkRigidbodyUnreliable` (**Server To Client**: the default Client To
  Server leaves the server's body kinematic), `DiveAsteroid`, `ZenAutoInjecter`. Registered in the network manager's
  spawn prefabs (`GlobalScene`).
- `DiveAsteroidFieldConfiguration` (Addressables `DiveAsteroidFieldConfiguration_Default`): seed 1, ring 15–60 m,
  height ±15 m, gap 1 m, density 30 kg/m³ (the player's body weighs 305); size classes 14 × 0.8–1.5 m,
  8 × 2.5–3.5 m, 3 × 5–7 m.

## Tests
`Features.DiveModule.Editor.Tests`: `DiveAsteroidLayoutTests` (all in the ring, the gap kept, a roomy field gets every
asteroid, same seed same field, the shape index in range), `DiveAsteroidHealthRuleTests` (a bigger rock has more health,
a hit never goes below zero or heals, the tint goes from white to the broken tint).
