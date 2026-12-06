namespace Features.ShopModule.Scripts.Core {
    public sealed class ShopSaleRule : IShopSaleRule {
        private const long HALF_DIVISOR = 2;

        public long Evaluate(long price, bool isBoughtHere) {
            if (price <= 0)
                return 0;

            return isBoughtHere ? price : price / HALF_DIVISOR;
        }
    }
}
