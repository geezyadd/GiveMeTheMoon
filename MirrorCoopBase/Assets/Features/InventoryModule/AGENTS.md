# InventoryModule — the tool a player carries

One slot (count from the config, was 4 until 2026-12-25): the tool in the hand, shown as one icon at the bottom centre of
the HUD while it is carried. There are no keys or wheel to pick a slot; Q drops or throws,
but not the drill: it stays in the hand. The bombs are abilities on their own
keys now ([AbilityModule](../AbilityModule/AGENTS.md)). Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules,
module map) and [GrabModule](../GrabModule/AGENTS.md) (the hand). Change this module's description here, not in the
root file.

## Assembly
`Features.InventoryModule` (layer 4; references: Grab, NetworkModel, CharacterMovable, Camera, Input, InputRealization,
Mvp, Mirror, Zenject, UnityEngine.UI). Installer: `InventoryModuleInstaller` (in `GlobalSceneInstaller`); the models are
bound in `DataInstaller`, the config in `ConfigurationInstaller`. Nothing in GrabModule references this module: the hand
talks to it through `IHeldItemStorage`, which `PlayerInventory` binds on the hand (`GrabController.UseStorage`).

## Key places
| What | Where |
|---|---|
| Storable flag | `Grabbable.CanStoreInInventory` (inspector "Can Store In Inventory"): on for the four hand weapon items and the wrench and hammer, off for ship modules and everything else. Turning it on is all an item needs. |
| Slot display | `IInventoryItemDisplay` (GrabModule) on the item: `HandWeaponItem` and `RepairTool` give their definition's icon and name. An item without it shows its object name. |
| Synced state | `PlayerInventory` model (`PerPlayer`, generated from `NetworkModelModule/GameResources/Definitions/PlayerInventory.asset`): `SlotItemNetIds` (`List<uint>`, 0 = empty, `SlotCount` entries), `SelectedSlot`, `IsStowed`. |
| Bridge and server rules | `PlayerInventory` (on `DummyPlayer`): pickup, throw (`CmdThrow`), drop everything; it hands the slots to `HeldItemRegistry.SetCarried` on every peer. |
| Slot rules | `InventorySlots` (pure, tested): pickup slot, lookups, hand item. |
| Input | `LocalInventoryInput` (on `DummyPlayer`): `Release` (Q) as tap or hold (`ReleasePress`). |
| HUD | `InventoryView` in `GameHudWindow.prefab` (bottom centre), `InventoryPresenter`, slot prefab `GameResources/Prefabs/InventorySlotView.prefab` (since 2026-12-27 a white icon over a thin white line, was the shop tree's tile; `White Icons` holds the white icon of a coloured one, the drill's for now; shown only with an item), `LocalInventoryBindingModel` (the local inventory). |
| Config | `GameResources/InventoryConfiguration_Default` (Addressables, `Configurations`): `SlotCount` 1, slot view prefab, `ThrowHoldSeconds` 0.3, `ThrowSpeed` 9 m/s, `DropScatterRadius` 0.4 m, icon fade 10/s. |

## Behaviour
- **Hand = the slot's item.** It is stowed only while the player is dead.
- **Stowed items** (in a slot, not in the hand) are applied by `HeldItemRegistry` on every peer from the model:
  `Grabbable.ApplyStow` = the hold (kinematic, no collisions, network body off, follows the hand point) plus hidden
  renderers and disabled colliders (`StowedItemVisibility`, which restores each one's own state). `CanBeGrabbed` is false,
  so nobody can hover or grab it, the overboard drift, the deck and explosions skip it.
- **Pickup (E)** of a storable item: only with an empty hand (no highlight otherwise), like a non-storable one (a module).
- **The drill stays in the hand** (since 2026-12-25, `Grabbable.StaysInHand`, inspector "Stays In Hand", on `DrillItem`): once taken
  in the shop it cannot be dropped or thrown (client and server refuse), so it never lies about to be picked up. It stays
  through death and a knockdown, and is destroyed when its player leaves; who comes back takes it again in the shop, free.
  A tester dropped it by accident and thought the game broke.
- **Q** (any other item): released before `ThrowHoldSeconds` = drop under the hand as before (`LocalPlayerInteraction.ReleaseHeld`); held
  to `ThrowHoldSeconds` = throw along the camera view at `ThrowSpeed` plus the player's velocity (`CmdThrow`, the server
  sets the velocity). Both work for a non-storable item too. `LocalPlayerInteraction` no longer listens to `Release`, so
  only one of them fires.
- **The item leaves its slot** whenever it leaves the hand for the world (`GrabController.ServerReleaseHeld` asks the
  storage to forget it first): drop, throw, install / consume, destroyed under the hand. A
  stowed item that is despawned leaves its slot too (`HeldItemRegistry` → `GrabController.ServerForgetCarried`).
- **A knockdown** keeps the item in the hand (since 2026-12-22, was: a weapon dropped); it cannot be used until the player is up.
- **Death** keeps the slots (since 2026-12-20, was: drops everything): `PlayerLifeBody.ServerApplyDeath` → `IHeldItemRelease.ServerPutAway`
  empties the hand, the revival (`ServerTakeOut`) puts the selected item back into it; a held item that is in no slot drops.
- **Leaving** (`PlayerInventory.OnStopServer`) drops every slot item (one that stays in the hand is destroyed instead) around the hand point within `DropScatterRadius`. A rejoining
  player's entry is reset to empty on spawn (`ServerResetSlots`); nothing is saved.
- Input is ignored while the controls are blocked (a window, death), seated (`IsHeld`) or knocked down.

## Known limits
- With one slot (2026-12-25) checked on the host: taking the drill in the shop, the tile. A client is not checked.
- Slot icons are the definitions' `Icon` sprites, rendered once from the item models (256×256, transparent, 3/4 view;
  `GameResources/Icons`). The shop rows show the same icons. A new item without an icon shows its name.
- The HUD's spectator bar was moved up (y 72 → 124) to make room
  for the bar.

## Tests
- `Features.InventoryModule.Editor.Tests`: `InventorySlotsTests` (pickup slot, full, lookups), `ReleasePressTests` (tap, hold once, cancel), `InventoryGuardTests` (every hand weapon and
  tool the shop sells is storable and has a slot display, no module item is storable, the config loads with
  `SlotCount` ≥ 1, a slot view and a throw speed).
