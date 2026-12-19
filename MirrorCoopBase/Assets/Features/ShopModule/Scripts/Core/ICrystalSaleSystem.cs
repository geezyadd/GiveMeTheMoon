using Features.DiveModule;

namespace Features.ShopModule.Scripts.Core {
    public interface ICrystalSaleSystem {
        // Server: the trader takes every crystal the player carries and pays the crew for them.
        public void ServerSellAll(PlayerCrystals crystals);
    }
}
