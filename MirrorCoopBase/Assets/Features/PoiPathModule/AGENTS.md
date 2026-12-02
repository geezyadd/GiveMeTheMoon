# PoiPathModule — the walk check from the start

The server knows that a player walked the whole path on foot from its start, and did not fly in, drop from the ship or
get blown over part of it (spec 04 part A; the eye's bridge, spec 05, uses it; the minefield's grid can plug in later).
Read the [root AGENTS.md](../../../../AGENTS.md) first. Design: spec 04 (outside the repository).

## Status (2026-12-02)
Compiled, its EditMode tests pass, and it runs on the eye's lobby bridge (`PoiEyeModule`'s `PoiEye_Lobby`).
Checked on a host in the lobby (bot input: sprint, jump, walk): the start gives the mark (its light hangs over the
player), a running jump across a strip border keeps it, walking start -> finish completes the point's challenge (the
dome opens, the test item appears); put straight into the middle of the bridge and walked to the finish: no mark at
any time; walked off the side of a strip: the mark goes 0.25 s after leaving the footprint, the drift starts a moment
later. **Not checked:** a client (its body as the server's copy, with lag), a friend's rocket over strips, a drop from
the ship. Only the strip shape exists; the grid of the minefield (part B) is not made.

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
  section) are above that. Not measured with a client yet: check on a host and a client with lag.
- **Explosions**: every peer runs the same wave (`ExplosionMessage` to every client), so the server's copy of a
  client's body is thrown and knocked down by the server's own wave; the packet's flags are never read.
- **Verdict**: robust enough for the walk check without trusting the client's word on support, knockdown, seat or
  drift. The one hole is the position itself (client-authoritative movement in the whole game): a modified client that
  sends false positions can fake a walk. Closing it needs server-authoritative movement, out of scope here.

## Jump and strip length
Measured on a host in the lobby on the eye's bridge (2026-12-02; sprint held 1.6 s, then jump held to the top, flat
floor): sprint speed 8.0 m/s; the body's middle (what the path reads) loses its support and gets it back **6.2 m**
further on, after 0.78 s in the air, and rises **2.1 m** over its standing height (the middle stands 1.4 m over the
floor, so it tops out about 3.5 m over it). The calculation from `PlayerStatsConfiguration_Default` (takeoff
8.9 m/s, rise x 2.2 gravity, fall x 4: about 6 m) matches. So the strips stay **10 m** (`PoiPath._stripLength`; the
eye's 40 m bridge has 4) and the zone **7 m** high: a running jump never skips a strip, a normal jump stays in the
zone. A client was not measured (same stats and controller, so the same jump is expected).

## Key places
| What | Where |
|---|---|
| Shape | `Core/IPoiPathShape`: "which section" (`TryGetSection`, with how deep inside), "in the zone", "can step from to". Sections: `PoiPathSections.START` = 0, the finish last. `Core/PoiStripPathShape`: start, strips along z, finish, one width; forward only onto the next, back onto any. A grid shape implements the same interface |
| Rule | `Core/PoiPathRule` (pure): only feet on the start give the mark and standing there again starts over; a section counts only for feet at least `BorderMargin` 0.2 m inside a new one; a step the shape does not allow takes the mark; out of the zone (beside, under, above) longer than `OutsideGraceSeconds` 0.25 s, drifting and death take it at once; lying, sitting and the air count nothing and take nothing. `HasFinished` = the mark and the feet on the finish |
| Frame | `Core/PoiPathFrame`: positions in the axes of the path's origin, so a world shift moves nothing on the path |
| Server | `PoiPath` (`NetworkBehaviour`): each physics step every server body through `PoiPathBodyProbe` and the rule; state per `PlayerKey`; a body that is gone (left, rejoined as a new object) is forgotten, so a rejoining player starts without a mark. `OnServerFinished(PlayerKey)` every step a marked player stands on the finish; `TryGetWalker` (the mark, the last section) and `TryGetObservation` (the last step's view of the body: alive, drifting, on its feet, knocked down, the place) for the mini-game (the eye) |
| Mark | the marked players are a `SyncList<string>`; `PoiPathMarkView` (every peer) hangs one of its child lights over each of them (`PoiPathConfiguration.MarkHeight`) |
| Finish | `PoiPathFinishChallenge`: the first finisher completes the point's `PoiChallenge` (the dome opens for all) |
| Numbers | `PoiPathConfiguration` (Addressables `Configurations`, bound in `ConfigurationInstaller`); the shape's sizes sit on each `PoiPath`, next to the floors they describe |

## Tests
`PoiPathRuleTests`: the start gives the mark, every strip in turn reaches the finish, a skipped strip, start only to
the first strip, finish only from the last, back to any strip, arriving in the middle, the start again starts over, a
flight over strips, a normal jump, out of the zone briefly and too long (beside, under, above), drift, death, lying on a
new strip, lying on the start, the border margin, border jitter, the frame after a world shift.
