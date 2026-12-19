using Features.ShopModule.Scripts.Configurations;

namespace Features.ShopModule.Scripts.Core {
    // What the crew has bought and may buy in the shop's trees. Bought hand weapons as the wallet syncs them
    // (ShopHandWeaponsBought).
    public interface IShopTreeService {
        public ShopTreeNodeState StateOf(ShopTreeDefinition tree, int nodeIndex, int handWeaponsBought);
        // False while the entry stands in a tree and its node is still locked; an entry in no tree is always open.
        public bool IsOpen(int entryIndex, int handWeaponsBought);
        // The shop's entry the node sells, -1 when the catalog does not have it.
        public int EntryOf(ShopTreeNode node);
    }
}
