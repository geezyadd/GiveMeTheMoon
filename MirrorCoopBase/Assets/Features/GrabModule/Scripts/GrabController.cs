using System.Collections.Generic;
using Features.GrabModule.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.GrabModule.Scripts {
    // The player's hand. What it holds is the PlayerHand model (one per player, keyed by the stable player ID);
    // the server is the only one that changes it. A storable item is picked up through the storage the player's
    // inventory binds here; the hand stays the truth of what is held.
    public sealed class GrabController : PlayerHandBridge, IHeldItemRelease {
        [SerializeField] private Transform _armPoint;

        private HeldItemRegistry _heldItems;
        private InteractionReach _reach;
        private IHeldItemStorage _storage;

        public Transform ArmPoint => _armPoint != null ? _armPoint : transform;
        public bool IsHolding => Bound != null && Bound.HeldItemNetId != 0;
        // The player may drop or throw what the hand holds.
        public bool CanDropHeld => IsHolding && HoldsStayingItem == false;
        public bool IsHandFree => IsHolding == false;
        public uint HeldItemNetId => Bound != null ? Bound.HeldItemNetId : 0;
        public Grabbable Held => _heldItems.TryGetItem(this, out Grabbable item) ? item : null;

        private bool HoldsStayingItem => Held != null && Held.StaysInHand;

        [Inject]
        private void Construct(HeldItemRegistry heldItems, InteractionReach reach) {
            _heldItems = heldItems;
            _reach = reach;
        }

        // An item held at disconnect drops where the player was, one that stays in the hand goes with the player;
        // nothing stays in an offline player's hand.
        public override void OnStopServer() {
            if (Bound != null) {
                if (HoldsStayingItem)
                    ServerConsumeHeld();
                else
                    ServerReleaseHeld();
            }

            base.OnStopServer();
        }

        // The player's inventory, on the same prefab, binds itself as the storage of this hand.
        public void UseStorage(IHeldItemStorage storage) =>
            _storage = storage;

        // Replaces the list with everything the player has: in the hand and stowed.
        public void CollectItems(List<Grabbable> results) =>
            _heldItems.CollectItems(this, results);

        // A storable item goes to the storage when there is one; anything else only into an empty hand.
        public bool CanTake(Grabbable item) =>
            IsStoredItem(item) ? _storage.CanStore(item) : IsHolding == false;

        public void RequestGrab(Grabbable item) {
            if (item != null && item.CanBeGrabbed && CanTake(item))
                CmdTryGrab(item);
        }

        public void RequestRelease() {
            if (CanDropHeld)
                CmdRelease();
        }

        // The item leaves the hand for the world: its storage slot is emptied first, so it drops instead of being
        // stowed.
        [Server]
        public void ServerReleaseHeld() {
            uint heldItemNetId = HeldItemNetId;
            if (_storage != null && heldItemNetId != 0)
                _storage.ServerForget(heldItemNetId);

            ServerSetHeldItemNetId(0);
        }

        // The hand and everything the player carries drop where the player is, but for an item that stays in the hand.
        [Server]
        public void ServerDropEverything() {
            if (_storage != null)
                _storage.ServerDropAll();

            if (HoldsStayingItem == false)
                ServerReleaseHeld();
        }

        [Server]
        public bool ServerGive(Grabbable item) {
            if (item == null || item.CanBeGrabbed == false)
                return false;

            if (IsStoredItem(item))
                return _storage.ServerStore(item);

            if (IsHolding)
                return false;

            ServerSetHeldItemNetId(item.netId);
            return true;
        }

        [Server]
        public void ServerConsumeHeld() {
            Grabbable held = Held;
            if (held == null)
                return;

            ServerReleaseHeld();
            NetworkServer.Destroy(held.gameObject);
        }

        // Death: the hand is empty while dead. What lies in the player's slots stays with them, anything else drops.
        [Server]
        public void ServerPutAway() {
            if (_storage == null || _storage.ServerStow() == false)
                ServerReleaseHeld();
        }

        [Server]
        public void ServerTakeOut() =>
            _storage?.ServerTakeOut();

        // One of the items the player has (CollectItems), in the hand or stowed, is loose again.
        [Server]
        public void ServerLetGo(Grabbable item) {
            if (item == Held)
                ServerReleaseHeld();
            else
                _storage?.ServerForget(item.netId);
        }

        // One of the items the player has (CollectItems), in the hand or stowed, is used up.
        [Server]
        public void ServerConsume(Grabbable item) {
            if (item == Held) {
                ServerConsumeHeld();
                return;
            }

            if (_storage != null)
                _storage.ServerForget(item.netId);

            NetworkServer.Destroy(item.gameObject);
        }

        // HeldItemRegistry reports an item destroyed under the hand; a newer item in the hand is left alone.
        internal void ServerForgetHeld(uint itemNetId) {
            if (isServer && Bound != null && Bound.HeldItemNetId == itemNetId)
                ServerReleaseHeld();
        }

        // HeldItemRegistry reports a stowed item destroyed: it leaves its storage slot.
        internal void ServerForgetCarried(uint itemNetId) {
            if (isServer && _storage != null)
                _storage.ServerForget(itemNetId);
        }

        protected override void BindCallbacks() {
            Bound.OnHeldItemNetIdChanged += ApplyChangedHeldItem;
            ApplyHeldItem(false);
        }

        protected override void ReleaseCallbacks() {
            if (Bound != null)
                Bound.OnHeldItemNetIdChanged -= ApplyChangedHeldItem;

            _heldItems.Release(this);
        }

        [Command]
        private void CmdTryGrab(Grabbable item) {
            if (item == null || item.CanBeGrabbed == false)
                return;

            if (_reach.Contains(transform, item.transform.position) == false)
                return;

            ServerGive(item);
        }

        [Command]
        private void CmdRelease() {
            if (CanDropHeld)
                ServerReleaseHeld();
        }

        private bool IsStoredItem(Grabbable item) =>
            _storage != null && item.CanStoreInInventory;

        private void ApplyChangedHeldItem() =>
            ApplyHeldItem(true);

        private void ApplyHeldItem(bool playsEquipSound) {
            uint itemNetId = Bound.HeldItemNetId;
            if (itemNetId == 0)
                _heldItems.Release(this);
            else
                _heldItems.Hold(this, itemNetId, playsEquipSound);
        }
    }
}
