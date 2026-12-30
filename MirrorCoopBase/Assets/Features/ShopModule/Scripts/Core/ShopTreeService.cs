using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.Core {
    public sealed class ShopTreeService : IShopTreeService {
        private readonly ShopCatalog _shopCatalog;
        private readonly IShopStock _stock;

        public ShopTreeService(ShopCatalog shopCatalog, IShopStock stock) {
            _shopCatalog = shopCatalog;
            _stock = stock;
        }

        public ShopTreeNodeState StateOf(ShopTreeDefinition tree, int nodeIndex, IUpgradeLevels player) {
            ShopTreeNode node = tree.Nodes[nodeIndex];
            foreach (int before in node.HiddenUntil)
                if (IsBought(tree.Nodes[before], player) == false)
                    return ShopTreeNodeState.Hidden;

            if (node.IsInStock(_stock.OpenTier, _stock.Blueprints) == false)
                return ShopTreeNodeState.Hidden;

            if (IsBought(node, player))
                return ShopTreeNodeState.Bought;

            // An upgrade is raised level by level, whatever the tree says.
            if (node.IsHandWeapon == false && player.LevelOf(node.Upgrade) != node.Level - 1)
                return ShopTreeNodeState.Locked;

            foreach (int before in node.OpensAfter)
                if (IsBought(tree.Nodes[before], player) == false)
                    return ShopTreeNodeState.Locked;

            return ShopTreeNodeState.Open;
        }

        public bool IsOpen(int entryIndex, IUpgradeLevels player) {
            foreach (ShopTabDefinition tab in _shopCatalog.Tabs) {
                if (tab.Tree == null)
                    continue;

                for (int i = 0; i < tab.Tree.Nodes.Count; i++)
                    if (IsSoldBy(entryIndex, tab.Tree.Nodes[i], player))
                        return StateOf(tab.Tree, i, player) is ShopTreeNodeState.Open or ShopTreeNodeState.Bought;
            }

            return true;
        }

        public int EntryOf(ShopTreeNode node) =>
            node.IsHandWeapon ? _shopCatalog.EntryOfHandWeapon(node.HandWeapon) : _shopCatalog.EntryOfUpgrade(node.Upgrade);

        // An upgrade's entry sells its next level, so it is the node of that level.
        private bool IsSoldBy(int entryIndex, ShopTreeNode node, IUpgradeLevels player) =>
            EntryOf(node) == entryIndex
            && (node.IsHandWeapon || node.Level == player.LevelOf(node.Upgrade) + 1);

        private bool IsBought(ShopTreeNode node, IUpgradeLevels player) {
            if (node.IsHandWeapon == false)
                return player.LevelOf(node.Upgrade) >= node.Level;

            int entry = _shopCatalog.EntryOfHandWeapon(node.HandWeapon);
            return _shopCatalog.TryGetHandWeapon(entry, out int index)
                && ShopHandWeaponsBought.Contains(player.HandWeaponsBought, index);
        }
    }
}
