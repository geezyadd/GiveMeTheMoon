using Features.HandWeaponModule.Scripts;
using Features.ShipModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using UnityEngine;
using Zenject;

namespace Features.ShopModule.Scripts.Core {
    // Logs an error at startup for a catalog entry no shop tab takes: it would not be shown in the shop window.
    public sealed class ShopCatalogTabsValidator : IInitializable {
        private const string NO_TAB_ERROR = "{0}: no shop tab takes '{1}', it is not shown in the shop window.";

        private readonly ShopCatalog _shopCatalog;

        public ShopCatalogTabsValidator(ShopCatalog shopCatalog) =>
            _shopCatalog = shopCatalog;

        public void Initialize() {
            foreach (ModuleDefinition module in _shopCatalog.Modules)
                if (_shopCatalog.TabOfModule(module.SlotType) < 0)
                    Debug.LogErrorFormat(NO_TAB_ERROR, _shopCatalog.name, module.DisplayName);

            if (_shopCatalog.Tools.Count > 0 && _shopCatalog.TabOfRepairTools() < 0)
                Debug.LogErrorFormat(NO_TAB_ERROR, _shopCatalog.name, "repair tools");

            foreach (HandWeaponDefinition handWeapon in _shopCatalog.HandWeapons)
                if (_shopCatalog.TabOfHandWeapon(handWeapon) < 0)
                    Debug.LogErrorFormat(NO_TAB_ERROR, _shopCatalog.name, handWeapon.DisplayName);

            if (_shopCatalog.Backpacks != null && _shopCatalog.Backpacks.UpgradeCount > 0 && _shopCatalog.TabOfBackpacks() < 0)
                Debug.LogErrorFormat(NO_TAB_ERROR, _shopCatalog.name, "backpacks");

            if (_shopCatalog.Upgrades == null)
                return;

            foreach (UpgradeDefinition upgrade in _shopCatalog.Upgrades.Upgrades)
                if (HasLevelsToBuy(upgrade) && _shopCatalog.TabOfUpgrade(upgrade) < 0)
                    Debug.LogErrorFormat(NO_TAB_ERROR, _shopCatalog.name, upgrade.DisplayName);
        }

        // Every player has the first level; an upgrade with nothing after it only holds a value and is not sold.
        private static bool HasLevelsToBuy(UpgradeDefinition upgrade) =>
            upgrade.Levels.Count > 1;
    }
}
