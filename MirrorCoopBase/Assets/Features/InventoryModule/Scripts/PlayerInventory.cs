using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.InventoryModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.InventoryModule.Scripts {
    // A player's inventory slots (the PlayerInventory model, one per player) and the storage of the player's hand.
    // The hand holds the selected slot's item; every other carried item is stowed by HeldItemRegistry on every peer,
    // from this model. Only the server changes the slots: a pickup, a drop, a throw. A rejoining player starts
    // empty: everything carried drops on leaving, but an item that stays in the hand (the drill) goes with the player. A dead player keeps the slots, with an empty hand.
    public sealed class PlayerInventory : PlayerInventoryBridge, IHeldItemStorage {
        private const float MIN_DIRECTION_SQR_MAGNITUDE = 0.0001f;

        [SerializeField] private GrabController _grab;
        [Tooltip("The player's body: a throw adds its velocity.")]
        [SerializeField] private Rigidbody _body;

        private readonly List<uint> _droppedItemNetIds = new List<uint>(4);
        private HeldItemRegistry _heldItemRegistry;
        private InventoryConfiguration _inventoryConfiguration;
        private LocalInventoryBindingModel _localInventoryBindingModel;

        private InventorySlots Slots =>
            new InventorySlots(Bound.SlotItemNetIds, _inventoryConfiguration.SlotCount, new InventorySelection(Bound.SelectedSlot, Bound.IsStowed));

        [Inject]
        private void InjectDependencies(
            HeldItemRegistry heldItemRegistry,
            InventoryConfiguration inventoryConfiguration,
            LocalInventoryBindingModel localInventoryBindingModel) {
            _heldItemRegistry = heldItemRegistry;
            _inventoryConfiguration = inventoryConfiguration;
            _localInventoryBindingModel = localInventoryBindingModel;
        }

        private void Awake() =>
            _grab.UseStorage(this);

        public override void OnStartServer() {
            base.OnStartServer();
            ServerResetSlots();
        }

        // Applied only after the full state is in: a rejoining player's entry still holds the ids of what it dropped.
        public override void OnStartClient() {
            base.OnStartClient();
            if (Bound != null)
                ApplyCarried();
        }

        public override void OnStopServer() {
            if (Bound != null) {
                ServerTakeAwayStaying();
                ServerDropAll();
            }

            base.OnStopServer();
        }

        public override void OnStartLocalPlayer() =>
            _localInventoryBindingModel.Bind(Bound);

        public override void OnStopLocalPlayer() =>
            _localInventoryBindingModel.Clear();

        public bool CanStore(Grabbable item) =>
            Bound != null && IsHoldingForeignItem() == false && Slots.FindPickupSlot() != InventorySlots.NO_SLOT;

        public void RequestThrow(Vector3 viewDirection) {
            if (_grab.CanDropHeld)
                CmdThrow(viewDirection);
        }

        [Server]
        public bool ServerStore(Grabbable item) {
            if (CanStore(item) == false)
                return false;

            int slot = Slots.FindPickupSlot();
            ServerSetSlotItemNetIds(slot, item.netId);
            ServerSetSelectedSlot(slot);
            ServerSetIsStowed(false);
            _grab.ServerSetHeldItemNetId(item.netId);
            return true;
        }

        [Server]
        public void ServerForget(uint itemNetId) {
            if (Bound == null)
                return;

            int slot = Slots.IndexOf(itemNetId);
            if (slot == InventorySlots.NO_SLOT)
                return;

            ServerSetSlotItemNetIds(slot, 0);
            if (slot == Bound.SelectedSlot)
                ServerSetIsStowed(false);
        }

        // Every carried item drops around where the player was, scattered so they do not land in one point. One that stays
        // in the hand stays.
        [Server]
        public void ServerDropAll() {
            if (Bound == null)
                return;

            _droppedItemNetIds.Clear();
            for (int i = 0; i < Bound.SlotItemNetIds.Count; i++)
                if (Bound.SlotItemNetIds[i] != 0 && IsStaying(Bound.SlotItemNetIds[i], out _) == false)
                    _droppedItemNetIds.Add(Bound.SlotItemNetIds[i]);

            for (int i = 0; i < _droppedItemNetIds.Count; i++)
                ServerDrop(_droppedItemNetIds[i]);

            if (Slots.ItemAt(Bound.SelectedSlot) == 0)
                ServerSetIsStowed(false);
        }

        [Server]
        public bool ServerStow() {
            if (Bound == null || IsHoldingForeignItem())
                return false;

            ServerApplySelection(new InventorySelection(Bound.SelectedSlot, true));
            return true;
        }

        [Server]
        public void ServerTakeOut() {
            if (Bound != null && Bound.IsStowed && IsHoldingForeignItem() == false)
                ServerApplySelection(new InventorySelection(Bound.SelectedSlot, false));
        }

        protected override void BindCallbacks() {
            base.BindCallbacks();
            Bound.OnSlotItemNetIdsChanged += ApplyCarried;
        }

        protected override void ReleaseCallbacks() {
            base.ReleaseCallbacks();
            if (Bound != null) {
                Bound.OnSlotItemNetIdsChanged -= ApplyCarried;
            }

            _heldItemRegistry.ClearCarried(_grab);
        }

        // A hand holding an item that is in no slot (a ship module) keeps it: no storing.
        private bool IsHoldingForeignItem() =>
            _grab.HeldItemNetId != 0 && Slots.IndexOf(_grab.HeldItemNetId) == InventorySlots.NO_SLOT;

        // A rejoining player's entry is reused: it starts empty, nothing carried is saved.
        private void ServerResetSlots() {
            ServerClearSlotItemNetIds();
            for (int i = 0; i < _inventoryConfiguration.SlotCount; i++)
                ServerAddSlotItemNetIds(0);

            ServerSetSelectedSlot(0);
            ServerSetIsStowed(false);
        }

        private void ServerApplySelection(InventorySelection selection) {
            uint handItemNetId = Slots.HandItemNetIdFor(selection);
            ServerSetSelectedSlot(selection.Slot);
            ServerSetIsStowed(selection.IsStowed);
            _grab.ServerSetHeldItemNetId(handItemNetId);
        }

        // Moved before it is let go: the flying deck takes an item's place on the ship as it leaves the carrier. A carried
        // item follows the carrier's hand, stowed or not, so it scatters from where it is.
        private void ServerDrop(uint itemNetId) {
            if (NetworkServer.spawned.TryGetValue(itemNetId, out NetworkIdentity identity)
                && identity != null
                && identity.TryGetComponent(out Grabbable item))
                item.ServerMoveTo(item.transform.position + RandomScatter());

            if (itemNetId == _grab.HeldItemNetId)
                _grab.ServerReleaseHeld();
            else
                ServerForget(itemNetId);
        }

        // The player leaves: what stays in the hand leaves the game with them.
        private void ServerTakeAwayStaying() {
            for (int slot = 0; slot < Bound.SlotItemNetIds.Count; slot++)
                if (IsStaying(Bound.SlotItemNetIds[slot], out Grabbable item))
                    _grab.ServerConsume(item);
        }

        private static bool IsStaying(uint itemNetId, out Grabbable item) {
            item = null;
            return NetworkServer.spawned.TryGetValue(itemNetId, out NetworkIdentity identity)
                && identity != null
                && identity.TryGetComponent(out item)
                && item.StaysInHand;
        }

        private Vector3 RandomScatter() {
            Vector2 offset = Random.insideUnitCircle * _inventoryConfiguration.DropScatterRadius;
            return new Vector3(offset.x, 0f, offset.y);
        }

        private Vector3 ThrowDirection(Vector3 viewDirection) =>
            viewDirection.sqrMagnitude < MIN_DIRECTION_SQR_MAGNITUDE ? transform.forward : viewDirection.normalized;

        private void ApplyCarried() =>
            _heldItemRegistry.SetCarried(_grab, Bound.SlotItemNetIds);

        // Thrown along the view: the client sends where it looks, the server gives the item its velocity.
        [Command]
        private void CmdThrow(Vector3 viewDirection) {
            Grabbable item = _grab.Held;
            if (item == null || item.StaysInHand)
                return;

            Vector3 velocity = ThrowDirection(viewDirection) * _inventoryConfiguration.ThrowSpeed + _body.linearVelocity;
            _grab.ServerReleaseHeld();
            item.ServerLaunch(velocity);
        }
    }
}
