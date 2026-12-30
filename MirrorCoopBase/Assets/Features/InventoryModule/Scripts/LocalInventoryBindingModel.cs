using System;
using Features.InventoryModule.Scripts.Generated;

namespace Features.InventoryModule.Scripts {
    // The local player's inventory, for the HUD and the shop window.
    public sealed class LocalInventoryBindingModel {
        public IReadOnlyPlayerInventoryModel Inventory { get; private set; }

        public event Action OnInventoryChanged;

        public void Bind(IReadOnlyPlayerInventoryModel inventory) {
            Inventory = inventory;
            OnInventoryChanged?.Invoke();
        }

        public void Clear() {
            if (Inventory == null)
                return;

            Inventory = null;
            OnInventoryChanged?.Invoke();
        }
    }
}
