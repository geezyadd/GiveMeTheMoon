namespace Features.ShopModule.Scripts.Core {
    public interface IShopSaleSystem {
        public void ServerSell(ICrewWallet wallet, IShopBuyer seller, string socketId);
    }
}
