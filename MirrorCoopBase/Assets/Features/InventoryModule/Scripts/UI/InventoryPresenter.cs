using Features.CharacterMovableModule.Scripts.Models;
using Features.InventoryModule.Scripts.Generated;
using Features.MvpModule;
using UnityEngine;

namespace Features.InventoryModule.Scripts.UI {
    // What the local player carries as tiles on the HUD. Nothing carried, no player yet or the actions locked: nothing is shown.
    public sealed class InventoryPresenter : PresenterBehaviour<InventoryViewBase> {
        private readonly LocalInventoryBindingModel _localInventoryBindingModel;
        private readonly InventoryConfiguration _inventoryConfiguration;
        private readonly IInventoryItemDisplaySource _inventoryItemDisplaySource;

        private readonly PlayerActionLockModel _actionLock;

        private IReadOnlyPlayerInventoryModel _inventory;

        public InventoryPresenter(
            LocalInventoryBindingModel localInventoryBindingModel,
            InventoryConfiguration inventoryConfiguration,
            IInventoryItemDisplaySource inventoryItemDisplaySource,
            PlayerActionLockModel actionLock) {
            _actionLock = actionLock;
            _localInventoryBindingModel = localInventoryBindingModel;
            _inventoryConfiguration = inventoryConfiguration;
            _inventoryItemDisplaySource = inventoryItemDisplaySource;
        }

        protected override void OnViewSet() {
            View.CreateSlots(_inventoryConfiguration);
            _localInventoryBindingModel.OnInventoryChanged += Rebind;
            _actionLock.OnChanged += Rebind;
            Rebind();
        }

        protected override void OnDisposed() {
            _localInventoryBindingModel.OnInventoryChanged -= Rebind;
            _actionLock.OnChanged -= Rebind;
            Unbind();
        }

        private void Rebind() {
            Unbind();
            _inventory = _localInventoryBindingModel.Inventory;
            if (_inventory == null || _actionLock.IsLocked) {
                _inventory = null;
                View.HideAll();
                return;
            }

            _inventory.OnSlotItemNetIdsChanged += RefreshItems;
            RefreshItems();
        }

        private void Unbind() {
            if (_inventory == null)
                return;

            _inventory.OnSlotItemNetIdsChanged -= RefreshItems;
            _inventory = null;
        }

        private void RefreshItems() {
            for (int slot = 0; slot < _inventoryConfiguration.SlotCount; slot++)
                RefreshItem(slot);
        }

        private void RefreshItem(int slot) {
            uint itemNetId = slot < _inventory.SlotItemNetIds.Count ? _inventory.SlotItemNetIds[slot] : 0;
            if (itemNetId != 0 && _inventoryItemDisplaySource.TryGetDisplay(itemNetId, out Sprite icon, out string itemName))
                View.SetSlotItem(slot, icon, itemName);
            else
                View.ClearSlotItem(slot);
        }
    }
}
