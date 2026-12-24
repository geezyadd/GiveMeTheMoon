using System.Collections.Generic;
using UnityEngine;

namespace Features.InventoryModule.Scripts.UI {
    // The tool the player carries at the bottom centre of the HUD: one tile per slot of the configuration (one now),
    // laid out by the container's layout group; an empty one is not shown.
    public sealed class InventoryView : InventoryViewBase {
        [SerializeField] private RectTransform _slotContainer;

        private readonly List<InventorySlotView> _slots = new List<InventorySlotView>(1);

        public override void CreateSlots(InventoryConfiguration inventoryConfiguration) {
            for (int i = _slots.Count; i < inventoryConfiguration.SlotCount; i++) {
                InventorySlotView slot = Instantiate(inventoryConfiguration.SlotViewPrefab, _slotContainer);
                slot.Setup(inventoryConfiguration);
                _slots.Add(slot);
            }
        }

        public override void HideAll() {
            foreach (InventorySlotView slot in _slots)
                slot.ClearItem();
        }

        public override void SetSlotItem(int slot, Sprite icon, string itemName) =>
            _slots[slot].SetItem(icon, itemName);

        public override void ClearSlotItem(int slot) =>
            _slots[slot].ClearItem();
    }
}
