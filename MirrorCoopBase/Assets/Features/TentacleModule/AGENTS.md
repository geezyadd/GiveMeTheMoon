# TentacleModule — the anchor tentacle

The director's card `ship_tentacle_anchor`: with no warning at all a tentacle comes out of the void beside the cruising
ship, grabs the deck edge, stops the ship and drags it back with jerks until the crew kills it (guns or slaps). Later
steps (not built): a grabber that throws a player off the ship, breakers that pull the ship apart. Read the
[root AGENTS.md](../../../../AGENTS.md) first. Change this module's description here.

**PLACEHOLDER ART:** everything in `GameResources/Placeholder/` is placeholder and must be remade by the artist before
any public build (see the README there).

## Assembly
`Features.TentacleModule` (layer 6; references: Ship, ShipImpactModule, WeaponModule.Contracts, DirectorModule.Contracts,
GameCoreModule.Contracts, NetworkModel, TargetModule, Unity.Animation.Rigging, Mirror, Zenject). Installed by
`TentacleModuleInstaller` in `GlobalSceneInstaller`; `TentacleConfiguration_Default` in `ConfigurationInstaller`
(Addressables `Configurations`); GameCore's `TentacleNetworkChannelSystem` registers the client handlers on every client
start. Editor: `Features.TentacleModule.Editor` (Tools -> Tentacle -> Build Tentacle Assets). Tests:
`Features.TentacleModule.Editor.Tests`.

## How it goes
- **Start** (server, `TentacleThreatHandler`): only in cruise, with no tentacle holding the ship yet. The grip point
  (`TentacleGrabRule`, ship space): a random side, along the hull within `LengthShare` (0.6) of its half length, on the
  deck edge plus `GrabHeightMeters` (0.2). The root grows `RootOutMeters` (6) out, `RootDownMeters` (5) down and
  `RootBackMeters` (2) back from it. The card runs until the tentacle lets go.
- **Hold** (server, `TentacleHoldSystem`, every physics step): `ShipBase.Hold` (`IShipHold`, ShipModule): the ship's
  own speed brakes to 0 at `BrakeAcceleration` (14 m/s²) whatever the throttle says; the helm still turns it. The
  tentacle drags it at least `DragSpeed` (2.5 m/s) back along the heading, `DragSideShare` (0.3) towards its side
  (`IShipKnockback.SustainKnockback`). Every 3-5 s a jerk: a push of `JerkSpeed` (6 m/s) along the drag, a shake on
  every peer (`ShipImpactSync`, no damage) and the view's snap. The ship leaving cruise frees it.
- **Kill:** `Health` 100. Weapons: the bone triggers on layer `FieldRock` (`TentacleHitbox`, id `TentacleTargetIds`,
  tag 0x7E), answered on the server by `TentacleWeaponTargetSystem`. Slaps: the prefab's `Target` (aim point near the
  tip, at the deck edge) takes slaps like a head; the host's copy of the slap hurts it by `SlapDamage` (20) on the
  server. At 0 it lets go: the ship is released and flies on.
- **Network:** `TentacleSpawnMessage` (id, grip and root in ship space, side), `TentacleJerkMessage`,
  `TentacleEndMessage`. Joining is closed in flight.
- **Look** (every peer, `TentacleShowSystem` / `TentacleBody`): the prefab is parented to the ship; Appear plays on the
  animator's Appear layer, the chain IK (`ChainIKConstraint` spline_def_01 -> 16) reaches for the grip over
  `GrabSeconds` (0.8); on release Disappear plays and the body is removed after `GoneSeconds` (1.5). No sounds.

## Debug
Debug window -> Director -> "Start: Tentacle anchor" (host, in cruise).

## Known limits
- The numbers are first guesses, not tuned in play. Not checked with two players.
- The slap counts on the host only (where every attacker's body is simulated).

## Tests
`TentacleTargetIdsTests` (round trip, other targets), `TentacleGrabRuleTests` (side and deck edge, root placement,
clamped along).
