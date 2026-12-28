using Features.HandWeaponModule.Scripts;
using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.Core {
    // Server: gives a player who came back the tools they had bought, from their own record. An ability needs nothing: it
    // works from the record alone.
    public sealed class ShopToolReturn {
        private readonly ShopCatalog _shopCatalog;
        private readonly IShopToolHandout _toolHandout;

        public ShopToolReturn(ShopCatalog shopCatalog, IShopToolHandout toolHandout) {
            _shopCatalog = shopCatalog;
            _toolHandout = toolHandout;
        }

        public void ServerGiveBought(PlayerUpgrades upgrades, IShopBuyer buyer) {
            int bought = upgrades.HandWeaponsBought;
            for (int i = 0; i < _shopCatalog.HandWeapons.Count; i++) {
                HandWeaponDefinition tool = _shopCatalog.HandWeapons[i];
                if (ShopHandWeaponsBought.Contains(bought, i) && tool.IsAbility == false
                    && ShopToolRule.IsReplaced(_shopCatalog.HandWeapons, bought, tool) == false)
                    _toolHandout.ServerGive(tool, buyer);
            }
        }
    }
}
