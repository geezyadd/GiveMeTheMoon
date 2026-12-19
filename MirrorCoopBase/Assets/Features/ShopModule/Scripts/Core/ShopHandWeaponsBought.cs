namespace Features.ShopModule.Scripts.Core {
    // Which hand weapons of the shop's list the crew has bought in this run, one bit each, as the wallet syncs it.
    public static class ShopHandWeaponsBought {
        public static bool Contains(int bought, int index) =>
            (bought & (1 << index)) != 0;

        public static int With(int bought, int index) =>
            bought | (1 << index);
    }
}
