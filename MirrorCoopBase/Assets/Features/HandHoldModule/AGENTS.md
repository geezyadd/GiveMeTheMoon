# HandHoldModule — two players grip each other

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

## The idea
A physical prototype to try the idea: two players stand close and both hold the right mouse button (`HandHold` in
`InputActions`) → they grip and their bodies are held together by a soft joint between their chests. Either one lets
go → both are free. A line between the two chests shows the grip. No arm reach, hand poses, animation, sound or UI.

## Status
**Off since 2026-12-13:** `PlayerHandHoldInput` is disabled on `DummyPlayer`, the right mouse button is the rope's
([GrappleModule](../GrappleModule/AGENTS.md)); the code stays.
Prototype (2026-12-06, `demo/hand-hold`). Checked: the pure rules (EditMode), the host alone in Play mode (the button
reaches the server, the slap on the left button still counts). **Not checked with two players yet**; the joint's feel
numbers are first guesses. The grip is not stored in a player model: a player who leaves or rejoins starts unpaired
(the server drops a pair whose partner is gone).

## Assembly
`Features.HandHoldModule` (layer 6; references Mirror, Zenject, `InputModule`, `InputModuleRalization`,
`CharacterMovableModule`, `CameraModule`, `GrabModule`, `ActiveRagdollModule`, `PlayerBodyModule`, `PlayerLifeModule`).
Installed by `HandHoldModuleInstaller` in `GlobalSceneInstaller`: `HandHoldRegistry`, `HandHoldPairingSystem`.
- `PlayerHandHold` (NetworkBehaviour on `DummyPlayer`; refs: the movement, `PlayerLifeBody`, `PlayerRagdollBody`, the
  `Spine2` limb as the chest): the owner sends its wish to grip when it changes (`CmdSetWish`); the server keeps it and
  registers the player in `HandHoldRegistry`; the partner's net id is a `SyncVar` (0 = none), so a late joiner sees the
  pairs at once. Of a pair, the player with the lower net id leads: it owns the joint and the line on every peer.
- `PlayerHandHoldInput` (on `DummyPlayer`; refs: `PlayerHandHold`, the movement, `GrabController`): on the owner's peer,
  every frame, the wish is the button held and allowed by `HandHoldWishRule`: the slap's gating (no item in the hand,
  not seated, the controls not blocked, the cursor not free) for a new grip; once gripped, only the button counts, so
  only letting go of it lets go.
- `HandHoldPairingSystem` (server, each physics step) + `HandHoldPairing` (pure): a pair breaks when either side can
  no longer hold (the wish off; death or a seat only refuse a new grip), the partner is gone or paired elsewhere, or the bodies (the player objects)
  are farther apart than `Break Distance` (1000 m in the default config for the test: in practice no break); then every player that can hold and is unpaired grips the nearest other
  such player within `Pair Range`.
- `HandHoldJoint` (on `DummyPlayer`): on every peer where both bodies are simulated (both ragdolls awake:
  `PlayerRagdollBody.IsAwake`) the leader's chest limb gets a `ConfigurableJoint` to the partner's chest limb: linear
  motion limited, rotation free, collisions kept, rest length = the chest distance at the grip clamped to
  `Min / Max Rest Distance`, the limit soft (`Limit Spring`, `Limit Damper`). The joint is added at runtime (a joint
  between two players cannot be authored) and destroyed when the grip ends, either body stops being simulated, the
  partner's chest is gone, or the chests are farther apart than `Break Distance` on this peer (a teleport must not yank
  the other body along). No network forces: each peer's own physics holds its copies together.
- `HandHoldLine` (on `DummyPlayer`'s child `HandHoldLine`, with its `LineRenderer`, material
  `GameResources/Materials/HandHoldLine` (URP Unlit, yellow)): the leader draws the line between the chests while paired.
- `HandHoldConfiguration` (Addressables `HandHoldConfiguration_Default`, bound in `ConfigurationInstaller`):
  `Pair Range` 1.5 m, `Break Distance` 3 m, `Min Rest Distance` 0.7 m, `Max Rest Distance` 1.2 m, `Limit Spring` 4000,
  `Limit Damper` 400.

## Tests
`Features.HandHoldModule.Editor.Tests`: `HandHoldPairingTests` (pair in range, out of range, the other not holding,
nearest picked, a paired one skipped, three in range make one pair, a release / distance / a missing partner breaks,
a close pair stays, a broken player re-pairs in the same step), `HandHoldWishRuleTests` (the button held counts; not
held, an item, a seat, a control block or a free cursor refuse it).
