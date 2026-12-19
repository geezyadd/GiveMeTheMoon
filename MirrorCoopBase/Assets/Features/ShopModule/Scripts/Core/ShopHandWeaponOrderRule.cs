namespace Features.ShopModule.Scripts.Core {
    // The shop sells its hand weapons one after another: the next one only once the crew has bought the one before it.
    public static class ShopHandWeaponOrderRule {
        // Bought: how many first hand weapons of the list the crew has bought. They can be bought again.
        public static bool CanBuy(int index, int bought, bool isOrdered) =>
            isOrdered == false || index <= bought;

        // The count after the hand weapon of this index was bought.
        public static int AfterPurchase(int index, int bought) =>
            index >= bought ? index + 1 : bought;
    }
}
