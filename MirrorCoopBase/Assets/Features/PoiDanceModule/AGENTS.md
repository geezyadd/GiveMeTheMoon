# PoiDanceModule — the "repeat the dance" point

A dummy dances on a podium; every live player must dance the same dance (picked in the emote wheel, G) by the end of
the round. Three rounds; then the dome opens (spec 03). Read the [root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-02)
Played on a host in the lobby (round passed, a wrong dance threw the player and the round restarted with another
dance, three rounds opened the dome and gave the test item). In all three contracts with weight 1 as `PoiVariant_Dance`.
**Not checked:** two players, a client's ping, a late joiner, the flight, the music (no FMOD event yet).
2026-12-02: the dummy became the player's ragdoll body (below); played on a host in the lobby: idle on the podium,
every round's dance, the switches and the return to idle swing over physically, the break-dances stay on the
podium, the fail blast leaves it standing; `PoiPlatform_Dance` gets the same dummy. Not checked with a client.

## Assembly
`Features.PoiDanceModule` (layer 7; references: Mirror, Zenject, NetworkModelModule, PlayerLifeModule,
CharacterMovableModule, FloatingControllerModule, PoiChallengeModule, EmoteModule.Contracts and .Data,
ExplosionModule, ExplosionModule.Contracts, GrabModule, AudioModule, FMODUnity, TextMeshPro, PlayerAnimationModule,
ActiveRagdollModule). Installed in
`GlobalSceneInstaller` (`PoiDanceModuleInstaller`); `PoiDanceConfiguration_Default` (Addressables `Configurations`)
bound in `ConfigurationInstaller`. Tests: `Features.PoiDanceModule.Editor.Tests`.

## Key places
| What | Where |
|---|---|
| Rules (pure) | `Core/PoiDanceGame`: start only when every live player is on the floor; a round's dancers are the live players at its start (who dies or leaves is no longer waited for, a newcomer from the next round on); at the round's end every dancer must stand on the floor on their feet with the dance playing now (`IEmotePlays.IsAvailable`, `IsEmoting`, the index) - the last emote alone does not count; a client's signal may be up to `JudgeGraceSeconds` 0.3 s late. Pass: a bulb, 2 s, the next round with another dance. Fail: every dancer on the floor is blown away (`ExplosionSmall`, one blast each), the passed rounds stay, the same round restarts by itself after 4 s with another dance if everyone is back up on the floor, else the button. After the last round 5 s of chorus, then the challenge completes. `Core/PoiDanceChooser`: never the last dance (after a failure too), no passed round's dance while others are left |
| Dances | `PoiDanceConfiguration._danceTriggers` by `TriggerName` (`EmoteDance1`, `EmoteHipHop`, `EmoteTwerk`, `EmoteBreakdance`, `EmoteFreezes`, `EmoteFlair`); `PoiDanceCatalog` turns them into EmoteCatalog places and checks at startup (`PoiDanceCatalogValidator`): at least 4, no repeat, in the catalog, looping. Rounds 12 / 9 / 7 s (their count = the bulbs) |
| Server | `PoiDanceFloor` (`NetworkBehaviour` on the point's root): ticks the game from `NetworkTime`, reads the players through `PoiDancerProbe` (the server's copy of the body: knocked down, seated, drifting; the floor is a box over `FloorCenter`), syncs the phase, the dance, the round's server start / end (started 0.5 s ahead) and the live players on the floor, drives the `PoiChallenge` (3 steps) |
| Peers | `PoiDanceDummy` (plays the synced dance from the round's start time, a late joiner at once: the same `ResetTrigger(EmoteStop)` / `SetTrigger` a player's `EmotePlayer` makes; see "The dummy" below), `PoiDanceTimerRing` (ring around the podium: the round's time left), `PoiDanceHintView` (3D sign over the button: "1/2 players", "Press E to dance", ...), `PoiDanceStartButton` (E), `PoiDanceMusic` (2D, players within 40 m; empty event = silence) |
| Prefabs | `GameResources/Prefabs/PoiDance.prefab` (the base, one NetworkIdentity at the root), `PoiDance_Lobby.prefab` (+ `PoiDomeTestReward`; one in `LobbyScene` at (100, 0, -5), east of the islands), and ContractModule's `PoiPlatform_Dance.prefab` (+ `ContractPoiPlatform` with the card slot under the dome and the dome as its reward gate, `ContractPoiObject`, `ZenAutoInjecter` so its client copies are injected) |

## The dummy
`PoiDance.prefab/Dummy` is the player's body as a prop: the player's model (`humanoid demo.fbx`, scale 1.76, cyan
material) with `PlayerAnimator.controller` and the player's ActiveRagdollModule parts (`RagdollBody` with
PlayerBodyModule's `PlayerRagdollProfile`, `AnimatedPoseSampler`, `AnimatedPoseFollower`, ground sensor, hover,
gravity, drag, carrier ride + step end, knockdown); no input, network body, life, nameplate or slap rig. The limbs were
baked once in the editor with `RagdollBodyBaker.Bake` from that profile, then their capsules copied from
`DummyPlayer` (the player's head / arm / hand capsules are tuned by hand), on the `PlayerRagdoll` layer: every limb
equals the player's. To rebuild it after the player's body changed, do the same again on the prefab. It is awake from
the start (dynamic limbs, collisions, interpolation) and stays a child of the point (a world shift moves it along); the
ragdoll's own defaults for an owner without locomotion apply (drag, its own air gravity). Its animator is sampled once
a physics step and the limbs follow the pose, so a dance blends in and out the way it does on a player (the
controller's own 0.25 s / 0.1 s transitions alone looked like snaps on the plain animated model). The dance clips keep
their hip travel in the pose (Freezes 0.9 m, Flair 0.4 m), which slid the plain model; a ragdoll ignores the hips'
animated place.
- `PoiDanceDummySpot`: a dance pushes a ragdoll around through its feet and hands (a Flair carried the free dummy
  2.35 m off in one round; a player's movement brakes that, about 0.2 m on a player). Each physics step it pulls the
  whole body sideways back to its spot (where the root limb rests over the model's origin) with a damped spring:
  `PoiDanceConfiguration` `Dummy Spot Spring` 20 1/s^2, `Dummy Spot Damping` 8 1/s. Measured: Flair ≤ 0.35 m, Freezes
  0.15 m, Breakdance ≤ 0.2 m off the spot.
- `PoiDanceDummyBlastShield`: an `IExplosionReceiver` that claims the limbs and does nothing with a hit. A loose
  rigidbody is thrown only on the server, so without it the host's dummy alone would fly. A player's body is knocked
  down by the fail blast; the dummy keeps dancing on every peer.
- The podium's collider is a convex `MeshCollider` of its cylinder mesh (since 2026-12-02; it was a `CapsuleCollider`,
  which on the flat cylinder became a 1.6 m ball whose top stood 1.2 m above the drawn podium).

## Known limits
- The ambient music is not lowered while the dance music plays (AmbienceModule has no hook for it; no event yet).
- The sign is one-sided text: from behind it reads mirrored.
- Dance timing is per server time; the dummy and the players are not synced to the beat (not required).

## Tests
`PoiDanceGameTests` (start only with everyone on the floor, the right dance passes, a wrong / ended / unavailable /
misplaced / knocked-down dance fails after the grace, fixing the dance before the end, a late client signal within
the grace, progress kept after a failure and the restart with another dance, waiting for the button when the crew is
not back up, no repeated dance, the dead and the newcomer, everyone of the round gone stops it, the chorus and one
completion), `PoiDanceCatalogTests` (by trigger not place, fewer than four, unknown, repeated, not looping, the shipped
list fits the shipped catalog).
