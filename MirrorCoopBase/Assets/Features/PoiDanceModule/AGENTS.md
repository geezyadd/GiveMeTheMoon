# PoiDanceModule — the "repeat the dance" point

A dummy dances on a podium; every live player must dance the same dance (picked in the emote wheel, G) by the end of
the round. Three rounds; then the dome opens (spec 03). Read the [root AGENTS.md](../../../../AGENTS.md) first.

## Status (2026-12-02)
Played on a host in the lobby (round passed, a wrong dance threw the player and the round restarted with another
dance, three rounds opened the dome and gave the test item). In all three contracts with weight 1 as `PoiVariant_Dance`.
**Not checked:** two players, a client's ping, a late joiner, the flight, the music (no FMOD event yet).

## Assembly
`Features.PoiDanceModule` (layer 7; references: Mirror, Zenject, NetworkModelModule, PlayerLifeModule,
CharacterMovableModule, FloatingControllerModule, PoiChallengeModule, EmoteModule.Contracts and .Data,
ExplosionModule, GrabModule, AudioModule, FMODUnity, TextMeshPro, PlayerAnimationModule). Installed in
`GlobalSceneInstaller` (`PoiDanceModuleInstaller`); `PoiDanceConfiguration_Default` (Addressables `Configurations`)
bound in `ConfigurationInstaller`. Tests: `Features.PoiDanceModule.Editor.Tests`.

## Key places
| What | Where |
|---|---|
| Rules (pure) | `Core/PoiDanceGame`: start only when every live player is on the floor; a round's dancers are the live players at its start (who dies or leaves is no longer waited for, a newcomer from the next round on); at the round's end every dancer must stand on the floor on their feet with the dance playing now (`IEmotePlays.IsAvailable`, `IsEmoting`, the index) - the last emote alone does not count; a client's signal may be up to `JudgeGraceSeconds` 0.3 s late. Pass: a bulb, 2 s, the next round with another dance. Fail: every dancer on the floor is blown away (`ExplosionSmall`, one blast each), the passed rounds stay, the same round restarts by itself after 4 s with another dance if everyone is back up on the floor, else the button. After the last round 5 s of chorus, then the challenge completes. `Core/PoiDanceChooser`: never the last dance (after a failure too), no passed round's dance while others are left |
| Dances | `PoiDanceConfiguration._danceTriggers` by `TriggerName` (`EmoteDance1`, `EmoteHipHop`, `EmoteTwerk`, `EmoteBreakdance`, `EmoteFreezes`, `EmoteFlair`); `PoiDanceCatalog` turns them into EmoteCatalog places and checks at startup (`PoiDanceCatalogValidator`): at least 4, no repeat, in the catalog, looping. Rounds 12 / 9 / 7 s (their count = the bulbs) |
| Server | `PoiDanceFloor` (`NetworkBehaviour` on the point's root): ticks the game from `NetworkTime`, reads the players through `PoiDancerProbe` (the server's copy of the body: knocked down, seated, drifting; the floor is a box over `FloorCenter`), syncs the phase, the dance, the round's server start / end (started 0.5 s ahead) and the live players on the floor, drives the `PoiChallenge` (3 steps) |
| Peers | `PoiDanceDummy` (the player's model `humanoid demo.fbx` with `PlayerAnimator.controller`, cyan material, no ragdoll / input / network body; plays the synced dance from the round's start time, a late joiner at once), `PoiDanceTimerRing` (ring around the podium: the round's time left), `PoiDanceHintView` (3D sign over the button: "1/2 players", "Press E to dance", ...), `PoiDanceStartButton` (E), `PoiDanceMusic` (2D, players within 40 m; empty event = silence) |
| Prefabs | `GameResources/Prefabs/PoiDance.prefab` (the base, one NetworkIdentity at the root), `PoiDance_Lobby.prefab` (+ `PoiDomeTestReward`; one in `LobbyScene` at (100, 0, -5), east of the islands), and ContractModule's `PoiPlatform_Dance.prefab` (+ `ContractPoiPlatform` with the card slot under the dome and the dome as its reward gate, `ContractPoiObject`, `ZenAutoInjecter` so its client copies are injected) |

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
