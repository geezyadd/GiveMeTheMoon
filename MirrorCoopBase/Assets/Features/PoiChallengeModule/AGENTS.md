# PoiChallengeModule — a point's challenge and its dome

The shared part of the mini-game points (POI): the challenge a point's mini-game reports to, and the dome that keeps the
point's reward until the challenge is done. It knows nothing about contracts, so the same challenge and dome work in the
lobby and in flight; ContractModule references it, not the other way round. Each mini-game lives in its own module and
references this one. Read the [root AGENTS.md](../../../../AGENTS.md) first. Design: spec 02 (outside the repository).

## Status (2026-12-02)
Code only; written while no editor was available (see the run's progress). Not compiled since the dome and the test
button were added, not checked in Play mode. The lobby prototype prefab, the test item and the configuration asset are
editor steps still to do.

## Assembly
`Features.PoiChallengeModule` (layer 4; references: Mirror, Zenject, NetworkModelModule (`PlayerKey`,
`IPlayerIdentityService`), GrabModule (the test button is an `InteractableBase`), Game.Connection
(`ConnectionNetworkEvents`)). Tests: `Features.PoiChallengeModule.Editor.Tests`.

## Key places
| What | Where |
|---|---|
| Challenge | `PoiChallenge` (`NetworkBehaviour` on the point's root object or a child of it): `PoiChallengeState` = phase (`Waiting`, `Running`, `Completed`), steps done of `Total` (the prefab's step count), and who completed it (`PlayerKey`, empty when the whole crew did). Synced by SyncVars, so a late joiner gets it with the spawn. The mini-game writes it on the server (`ServerSetRunning`, `ServerSetDone`, `ServerComplete`); a completed challenge never changes again and `OnServerCompleted` fires once. `OnStateChanged` fires on every peer. No base class for the mini-games: each has its own rules |
| Reward gate | `IPoiRewardGate`: what keeps the reward until the challenge is done; `IsServerOpen`, `RewardPose`, `OnServerOpened` (server, once) |
| Guess gate | `IPoiGuessRewardGate` (an `IPoiRewardGate`): a gate opened by naming the right constellation (PoiFakeCardsModule): `GuessedConstellationId` and `ServerHandOver(reward)` (into the guesser's hands, else it stays) |
| Dome | `PoiDome` (`IPoiRewardGate`): a clear shell with colliders over a dummy of the reward (no `Grabbable`, no collider, so `PoiHintItem` never counts it as picked); one bulb per step (`_bulbs`, lit material for the done ones, hidden past `Total`). The completed challenge sets `_openedAt` (server time, SyncVar); every peer shrinks the shell over `_openSeconds` (1 s) from that time (`PoiDomeOpening`), the shell colliders go off at once, the dummy goes once it is fully open, and then the server raises `OnServerOpened` once |
| Lobby reward | `PoiDomeTestReward`: on the lobby's prototype only; once its dome opens the server spawns the plain test item (`PoiChallengeConfiguration.TestItemPrefab`) at the dome's reward point, once. It changes no contract, finishes no point and fits no observatory (it has no `PoiHintItem`). `PoiChallengePrefabRegistrationSystem` registers that prefab on every client start, before any spawn message (a late joiner too) |
| Test challenge | `PoiTestChallengeButton` (`InteractableBase`): one E completes the challenge, credited to the presser. Only on the lobby prototype; never in a contract |
| In flight | ContractModule: a platform's `ContractPoiPlatform._rewardGate` names the dome; `ContractPoiOpener` then lays the point's card out in its slot only when the gate opens (`ContractPoiGatedCard`), and `ContractCards` lays a lost one out again while the dome stays open |

## Rules for a new mini-game
- Put a `PoiChallenge` (its step count) and, if the point has a dome, a `PoiDome` on the point's prefab; drive the
  challenge from the mini-game's server code. The dome and the bulbs follow by themselves.
- The point's prefab has one `NetworkIdentity` at its root; nested identities are not spawned by Mirror.
- A prefab placed in the lobby scene has no `ZenAutoInjecter` (the scene context injects it); the flight platform is a
  variant of the same prefab (ContractModule's platform parts added).

## Tests
`PoiChallengeStateTests` (waiting with nothing done, progress clamped and kept over a stop, completing does every step
and remembers who, a completed challenge never changes, the crew completes with no player), `PoiDomeOpeningTests`
(closed, opening over its time, a late look finds it open). The contract side is in ContractModule's
`ContractPoiDomeTests`.
