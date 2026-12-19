using Features.DiveModule;

namespace Features.ShopModule.Scripts.Core {
    public interface ICrystalSaleSystem {
        // Server: the trader takes this much out of the player's pocket (or what is left) and pays the crew for it.
        // Gives what was sold.
        public long ServerSell(PlayerCrystals crystals, long worth);
    }
}
