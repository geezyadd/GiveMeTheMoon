# GrabModule — interaction

Aim, grab, use and hold-to-use interaction. Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description here, not in the root file.

## Assembly
`Features.GrabModule` (layer 3; references: Camera, CharacterMovable, Contracts, NetworkModel).

## Key places
| What | Where |
|---|---|
| Interaction | `Assets/Features/GrabModule/`: `LocalPlayerInteraction` (aim, highlight, button; a hold target (repair) is pressed and released with the fire button, LMB, not interact; one with `IsHeldWithRelease` (taking a module out) with the release button, Q; one with `IsHeldWithInteract` (sharing air with a fainted crewmate) with interact, E, since 2026-12-21), `GrabController` (hand, `PlayerHand` model), `UseController` (single use and the server-run hold to use, `Hold/`), `HeldItemRegistry`, `InteractableBase`, `Grabbable`, `GrabConfiguration`. |
| Held uses | `Held/IHeldUse` (since 2026-12-29): an interactable that works for as long as interact (E) is held on it, with nothing to move; nothing is one now but the levers (`IHeldControl`), the shop's `CrystalReceiver` takes a plain press. `UseController` calls `ServerTryTakeHold` / `ServerLetGo` with the same checks as a held control; the view stays free, so it ends when the crosshair leaves it too. |
| Held controls | `Held/`: an interactable that also implements `IHeldControl` (server) and `IHeldControlDriver` (the holder's peer) is moved while the interact button is held, e.g. the ship's throttle lever. Press E on it: `LocalPlayerInteraction` sends `UseController.CmdTakeHeldControl` (reach + `CanUse`, then `IHeldControl.ServerTryTakeHold`), locks the view (`CameraLookLockModel`) and hands the mouse's look input (`MoveHeldControl`, also the tests' entry) to `IHeldControlDriver.LocalDrive` every frame; the driver says when to send a position (`HeldControlFrame`), sent by `CmdMoveHeldControl` (reach checked) to `ServerReceivePosition`. It ends on release (with the last position), a control block (death, a window), the driver reporting the hold lost, the control being destroyed (it went with its map: no last position then), and on the server when the player leaves reach, may no longer use it or disconnects (`ServerLetGo`). The crosshair leaving a moving handle does not end it. A new held control is a new interactable, no branch here. `InteractableBase.ServerUse` is virtual with an empty body (was abstract), so a held control does not override it; every other interactable still overrides it. |

**Carried items (the inventory).** A storable item (`Grabbable.CanStoreInInventory`) is picked up through the hand's
`IHeldItemStorage` (bound by InventoryModule's `PlayerInventory`); `GrabController.CanTake` decides what the aim may
offer. `HeldItemRegistry.SetCarried` gets each holder's slot items: one outside the hand is stowed (`Grabbable.ApplyStow`:
held out of sight, hidden renderers and colliders), and the hand moving between carried items never releases one. The
release button (Q, drop / throw) is handled by InventoryModule's `LocalInventoryInput`; `LocalPlayerInteraction.ReleaseHeld`
is the drop it calls. Death only empties the hand (`IHeldItemRelease.ServerPutAway`), the slots stay; a trigger zone (the shop's counter) does not hide an item
that lies in it, nor a solid thing to use on it (the note on the shop), from the aim (`InteractionAim`). See
[InventoryModule](../InventoryModule/AGENTS.md).

An item leaving a hand fires `HeldItemRegistry.OnItemReleased` on that peer (the flying ship's deck catches an item let
go in flight with it), and `Grabbable.ApplyLoosePhysics` is the one place that gives an item nobody holds its physics
(the server simulates it, a client's network body moves it); the release and the ship's deck use it. A stow is not a
release: it fires nothing.

**Equip sound.** `Grabbable.EquipSound` (an FMOD event, empty = none) plays through AudioModule's `IAudioService` where
the item comes into a hand: pickup or taken out of an inventory slot. `GrabController` passes `playsEquipSound` to
`HeldItemRegistry.Hold` only for a change of its `PlayerHand` model, not for the state found when the hand binds, so a
joining player hears nothing for what others already hold; an item not spawned yet plays it once it attaches. Nothing
extra goes over the network. The asmdef references `Features.AudioModule` and `FMODUnity`.

Seats and the helm are in [ShipModule](../ShipModule/AGENTS.md).

**Ship view.** While the pilot sees the ship from afar (`IGameCameraService.IsShipView`) nothing is aimed at.

**Aim on a moving deck.** `LocalPlayerInteraction` aims in `IGameCameraService.CameraMoved`, right after the camera has
moved: in `Update` the camera still stands where the last frame left it while the ship has moved on. The flying ship is
drawn between its physics steps, a little behind its colliders, so `InteractionAim` casts two rays: one as drawn, for
everything but the carrier's own colliders (the world, the deck cargo pinned at the ship's drawn pose), and the same ray
moved and turned from the carrier's drawn pose to its physics pose, for the carrier's colliders only. The carrier is the
driven body's `ICarrierRider.Carrier`, standing and seated alike (before 2026-11-30 the player's capsule gave the lag,
which was none in a seat and wrong for the cargo). A target the ray just slipped off stays aimed at for
`GrabConfiguration.AimHoldSeconds` (0.1 s), so a one-frame miss does not make the outline flicker.

## Tests
- `Features.GrabModule.Editor.Tests` (`HoldUseProgressTests`: the hold completes after its time, resets on release, walking away, another item in the hand or an unusable target)
