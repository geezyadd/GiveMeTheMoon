# PlayerLifeModule — death, damage, spectator

Player life, damage, death and the spectator. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file.

## Assembly
`Features.PlayerLifeModule` (layer 5; references: Ship, Grab, Camera, Mvp, NetworkModel, Connection, PlayerProfileModule.Data).

## Key places
| What | Where |
|---|---|
| Death, damage, spectator | `Assets/Features/PlayerLifeModule/`: `PlayerLifeSystem` (life state machines, all dead → lobby), `PlayerDamageable`, `PlayerLifeBody` (shows a death: suspends the player's ragdoll, `PlayerRagdollBody.SetSuspended`, before it turns off the capsule's colliders and freezes it; references PlayerBodyModule), `FallKillSystem`, `SpectatorSystem`, `PlayerLifeConfiguration`, `PlayerDamageConfiguration`; the debug window's Player → "Kill me" (`DebugLocalPlayerKillSystem`) kills the local player in editor / development builds |

## Coming back (since 2026-12-19, `Scripts/Respawn`)
A scene that sets a place in `PlayerRespawnModel` (DiveScene's `DiveRespawnPlace`) brings its dead back by itself:
`PlayerRespawnSystem` (server) revives each one there (the place gets the body, so it may differ per player) `Respawn Delay` 3 s after the death. There a dead crew is not sent to the
lobby and the dead do not spectate. Without a place (the ship's loop) death is as before.

There the dead body is not hidden (since 2026-12-21): on every peer the ragdoll goes limp where it is and flies or falls on
(`PlayerRagdollBody.TryGoLimp`), the owner's view goes black (OxygenModule's `Death Blackout Delay`), then the server moves the body
and it stands anew (`GetUpAnew`). Keep the respawn delay longer than the way to black. Elsewhere, or with no awake ragdoll on
the peer, the dead are frozen and hidden as before.

**Fainted** (since 2026-12-21): `IsFainted` in the `PlayerLife` model, set by OxygenModule (`PlayerLifeBody.ServerFaint`): still
`Alive`, but the ragdoll is limp on every peer and the owner has no controls. `ServerRestore` ends it, and so does a death.

## Tests
- `Features.PlayerLifeModule.Editor.Tests`
