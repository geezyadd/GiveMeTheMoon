# PoiPathModule — the walk check from the start

The server knows that a player walked the whole path on foot from its start, and did not fly in, drop from the ship or
get blown over part of it (spec 04 part A; the eye's bridge, spec 05, uses it; the minefield's grid can plug in later).
Read the [root AGENTS.md](../../../../AGENTS.md) first. Design: spec 04 (outside the repository).

## Status (2026-12-02)
Code only, written while no editor was available: not compiled, not checked in Play mode, the lobby bridge prefab is an
editor step still to do. Only the strip shape exists; the grid of the minefield (part B) is not made.

## Assembly
`Features.PoiPathModule` (layer 6; references: Mirror, Zenject, NetworkModelModule, PlayerLifeModule,
CharacterMovableModule, FloatingControllerModule, PoiChallengeModule). Installed in `GlobalSceneInstaller`
(`PoiPathModuleInstaller`). Tests: `Features.PoiPathModule.Editor.Tests`.

## What the server knows of a client's body (checked by reading the code, 2026-12-02)
- Every player's body is simulated on every peer (PlayerReplicaModule). The server runs its own **copy** of a client's
  body: driven by the controls in the owner's state packets and pulled softly toward the packets' positions (a large
  error snaps). So the position is the owner's in the end (client-authoritative movement, as everywhere in the game);
  nothing here can stop a client that sends false positions. Everything else is read from the server's copy, not from
  the packet's flags:
  - **support**: the copy's own float probe (`IMovableBody.HasSupport`), plus a server raycast down from the copy's
    middle (`PoiPathBodyProbe`): the nearest collider that is not the body must be one of the path's floors, so the ship,
    an item or another player under the feet do not count;
  - **knocked down**: `CharacterMovableBase.IsKnockedDown` of the copy, set by the server's own explosion reaction
    (`PlayerExplosionReaction` runs on every peer that simulates the ragdoll);
  - **seated**: `CharacterMovableBase.IsHeld` (a seat or telescope holds the body on every peer);
  - **drifting**: `CharacterMovableBase.IsDrifting` of the copy (the overboard rule on the server);
  - **alive**: `PlayerLifeBody.LifeState` (server authoritative).
- **How late**: the copy shows the owner about the copy delay (`ReplicaConfiguration.CopyDelaySeconds`, 0.1 s) plus
  half the round trip in the past, at about 30 packets a second. The tolerances (0.25 s out of the zone, 0.2 m into a new
  section) are above that. Not measured in Play mode (no editor in this run): check on a host and a client with lag.

## Jump and strip length
Not measured (no editor). Calculated from `PlayerStatsConfiguration_Default` and `JumpAndAirGravity`: takeoff speed
`sqrt(2 * JumpHeight 4 * 9.81)` = 8.9 m/s, rising with gravity x (1 + RiseGravity 1.2) = 21.6 m/s2 (0.41 s, apex 1.8 m),
falling with x (1 + FallGravity 3) = 39.2 m/s2 (0.30 s): about 0.75 s in the air with the 0.07 s push; at the sprint
speed 8 m/s that is about 6 m, plus up to 1.6 m of coyote time and the body's own length: the farthest running jump is
about 8-9 m. The strips are **10 m** (`PoiPath._stripLength`), the zone **7 m** high (the scaled player's head at about
4 m plus the 1.8 m jump). Measure on a host and a client before relying on it and write the numbers here.

## Key places
| What | Where |
|---|---|
| Shape | `Core/IPoiPathShape`: "which section" (`TryGetSection`, with how deep inside), "in the zone", "can step from to". Sections: `PoiPathSections.START` = 0, the finish last. `Core/PoiStripPathShape`: start, strips along z, finish, one width; forward only onto the next, back onto any. A grid shape implements the same interface |
| Rule | `Core/PoiPathRule` (pure): only feet on the start give the mark and standing there again starts over; a section counts only for feet at least `BorderMargin` 0.2 m inside a new one; a step the shape does not allow takes the mark; out of the zone (beside, under, above) longer than `OutsideGraceSeconds` 0.25 s, drifting and death take it at once; lying, sitting and the air count nothing and take nothing. `HasFinished` = the mark and the feet on the finish |
| Frame | `Core/PoiPathFrame`: positions in the axes of the path's origin, so a world shift moves nothing on the path |
| Server | `PoiPath` (`NetworkBehaviour`): each physics step every server body through `PoiPathBodyProbe` and the rule; state per `PlayerKey`; a body that is gone (left, rejoined as a new object) is forgotten, so a rejoining player starts without a mark. `OnServerFinished(PlayerKey)` every step a marked player stands on the finish; `TryGetWalker` for the mini-game (the eye) |
| Mark | the marked players are a `SyncList<string>`; `PoiPathMarkView` (every peer) hangs one of its child lights over each of them (`PoiPathConfiguration.MarkHeight`) |
| Finish | `PoiPathFinishChallenge`: the first finisher completes the point's `PoiChallenge` (the dome opens for all) |
| Numbers | `PoiPathConfiguration` (Addressables `Configurations`, bound in `ConfigurationInstaller`: an editor step still to do) |

## Tests
`PoiPathRuleTests`: the start gives the mark, every strip in turn reaches the finish, a skipped strip, start only to
the first strip, finish only from the last, back to any strip, arriving in the middle, the start again starts over, a
flight over strips, a normal jump, out of the zone briefly and too long (beside, under, above), drift, death, lying on a
new strip, lying on the start, the border margin, border jitter, the frame after a world shift.
