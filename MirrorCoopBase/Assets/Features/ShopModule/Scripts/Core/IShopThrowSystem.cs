using Features.ShopModule.Scripts.Data;

namespace Features.ShopModule.Scripts.Core {
    // Server: the trader throws what a buyer bought once the buyer's shop window is closed.
    public interface IShopThrowSystem {
        public void Add(uint buyerNetId, ShopThrowOrder order);
        public void OpenShop(uint buyerNetId);
        // Also for a buyer who left the game: what they paid for still comes out.
        public void CloseShop(uint buyerNetId);
    }
}
