using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.Core {
    // What a player has bought and may buy in the shop's trees: everyone climbs their own.
    public interface IShopTreeService {
        public ShopTreeNodeState StateOf(ShopTreeDefinition tree, int nodeIndex, IUpgradeLevels player);
        // False while the entry stands in a tree and its node is still locked; an entry in no tree is always open.
        public bool IsOpen(int entryIndex, IUpgradeLevels player);
        // The shop's entry the node sells, -1 when the catalog does not have it.
        public int EntryOf(ShopTreeNode node);
    }
}
