using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.Core {
    // What an entry costs this buyer (an upgrade: the buyer's next level) and whether the money is enough.
    public interface IShopPurchaseService {
        public ShopPurchaseResult Evaluate(long balance, int entryIndex, IUpgradeLevels buyer);
        public bool CanAfford(long balance, int entryIndex, IUpgradeLevels buyer);
    }
}
