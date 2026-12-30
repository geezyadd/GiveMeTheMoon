using System;
using System.Collections.Generic;
using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;
using Features.InventoryModule.Scripts;
using Features.InventoryModule.Scripts.Generated;
using Mirror;

namespace Features.ShopModule.Scripts.Core {
    // The tools in the local player's inventory, for the shop window.
    public sealed class OwnCarriedTools : IDisposable {
        private readonly LocalInventoryBindingModel _localInventory;
        private readonly List<Grabbable> _carried = new();
        private IReadOnlyPlayerInventoryModel _inventory;

        public event Action OnChanged;

        public OwnCarriedTools(LocalInventoryBindingModel localInventory) {
            _localInventory = localInventory;
            _localInventory.OnInventoryChanged += Rebind;
            Rebind();
        }

        public void Dispose() {
            _localInventory.OnInventoryChanged -= Rebind;
            Unbind();
        }

        public bool Has(HandWeaponDefinition tool) {
            _carried.Clear();
            if (_inventory != null)
                foreach (uint netId in _inventory.SlotItemNetIds)
                    if (TryGetSpawned(netId, out NetworkIdentity identity) && identity.TryGetComponent(out Grabbable item))
                        _carried.Add(item);

            return ShopToolRule.IsCarried(_carried, tool);
        }

        // A host's client side knows a new item only after its slot is already set.
        private static bool TryGetSpawned(uint netId, out NetworkIdentity identity) =>
            (NetworkClient.spawned.TryGetValue(netId, out identity) && identity != null)
            || (NetworkServer.active && NetworkServer.spawned.TryGetValue(netId, out identity) && identity != null);

        private void Rebind() {
            Unbind();
            _inventory = _localInventory.Inventory;
            if (_inventory != null)
                _inventory.OnSlotItemNetIdsChanged += InvokeChanged;

            InvokeChanged();
        }

        private void Unbind() {
            if (_inventory != null)
                _inventory.OnSlotItemNetIdsChanged -= InvokeChanged;

            _inventory = null;
        }

        private void InvokeChanged() =>
            OnChanged?.Invoke();
    }
}
