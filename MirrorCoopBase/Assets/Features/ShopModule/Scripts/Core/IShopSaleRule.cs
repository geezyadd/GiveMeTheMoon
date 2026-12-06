namespace Features.ShopModule.Scripts.Core {
    public interface IShopSaleRule {
        // What the shop pays for a module: its full price when it was bought at this station, else half of it.
        public long Evaluate(long price, bool isBoughtHere);
    }
}
