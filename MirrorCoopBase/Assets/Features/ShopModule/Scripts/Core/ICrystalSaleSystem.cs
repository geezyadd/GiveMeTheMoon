using Features.DiveModule;

namespace Features.ShopModule.Scripts.Core {
    public interface ICrystalSaleSystem {
        // Server: the trader takes this many crystals out of the player's pocket (or what is left) and pays the crew for it.
        // Gives what they were sold for.
        public long ServerSell(PlayerCrystals crystals, int count);
    }
}
