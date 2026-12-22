using Features.HandWeaponModule.Scripts;

namespace Features.ShopModule.Scripts.Core {
    // Server: gives a bought tool to its buyer.
    public interface IShopToolHandout {
        // Not a paid tool the buyer already carries.
        public bool ServerCanGive(HandWeaponDefinition tool, IShopBuyer buyer);

        public void ServerGive(HandWeaponDefinition tool, IShopBuyer buyer);
    }
}
