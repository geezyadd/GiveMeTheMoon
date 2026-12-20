using Features.HandWeaponModule.Scripts;

namespace Features.ShopModule.Scripts.Core {
    // Server: gives a bought tool to its buyer.
    public interface IShopToolHandout {
        public void ServerGive(HandWeaponDefinition tool, IShopBuyer buyer);
    }
}
