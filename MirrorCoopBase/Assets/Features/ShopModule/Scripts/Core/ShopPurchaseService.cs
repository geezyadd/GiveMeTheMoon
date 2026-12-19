using Features.GrabModule.Scripts;
using Features.HandWeaponModule.Scripts;
using Features.ShipDamageModule.Scripts.Repair;
using Features.ShipModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    // Shop entry indices: the catalog's modules first, then its tools, then its hand weapons, then the backpack's
    // levels, then the upgrades, each at the price of its next level; every bought item is a grabbable prefab, a backpack
    // level and an upgrade are none.
    public sealed class ShopPurchaseService : IShopPurchaseService {
        private readonly ShopCatalog _shopCatalog;
        private readonly IUpgradeLevelsService _upgradeLevelsService;

        public ShopPurchaseService(ShopCatalog shopCatalog, IUpgradeLevelsService upgradeLevelsService) {
            _shopCatalog = shopCatalog;
            _upgradeLevelsService = upgradeLevelsService;
        }

        public ShopPurchaseResult Evaluate(long balance, int entryIndex) {
            if (TryGetEntry(entryIndex, out long price, out Component item) == false)
                return new ShopPurchaseResult(ShopPurchaseStatus.UnknownItem, 0, null);

            Grabbable itemPrefab = item != null ? item.GetComponent<Grabbable>() : null;
            if (balance < price)
                return new ShopPurchaseResult(ShopPurchaseStatus.NotEnoughMoney, price, itemPrefab);

            return new ShopPurchaseResult(ShopPurchaseStatus.Success, price, itemPrefab);
        }

        public bool CanAfford(long balance, int entryIndex) =>
            TryGetEntry(entryIndex, out long price, out _) && balance >= price;

        private bool TryGetEntry(int entryIndex, out long price, out Component item) {
            price = 0;
            item = null;
            if (entryIndex < 0 || entryIndex >= _shopCatalog.EntryCount)
                return false;

            // An upgrade at its top level is not sold any more.
            if (_shopCatalog.TryGetUpgrade(entryIndex, out UpgradeDefinition upgrade, out _)) {
                bool hasNext = _upgradeLevelsService.TryGetNext(upgrade, out UpgradeLevel next);
                price = next.Price;
                return hasNext;
            }

            if (_shopCatalog.TryGetBackpackTier(entryIndex, out int tier)) {
                price = _shopCatalog.Backpacks.Tiers[tier].Price;
                return true;
            }

            int moduleCount = _shopCatalog.Modules.Count;
            if (entryIndex < moduleCount) {
                ModuleDefinition module = _shopCatalog.Modules[entryIndex];
                price = module.Price;
                item = module.ItemPrefab;
                return true;
            }

            int toolIndex = entryIndex - moduleCount;
            if (toolIndex < _shopCatalog.Tools.Count) {
                RepairToolDefinition tool = _shopCatalog.Tools[toolIndex];
                price = tool.Price;
                item = tool.ItemPrefab;
                return true;
            }

            HandWeaponDefinition handWeapon = _shopCatalog.HandWeapons[toolIndex - _shopCatalog.Tools.Count];
            price = handWeapon.Price;
            item = handWeapon.ItemPrefab;
            return true;
        }
    }
}
