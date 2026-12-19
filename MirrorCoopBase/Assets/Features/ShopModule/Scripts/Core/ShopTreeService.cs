using Features.ShopModule.Scripts.Configurations;
using Features.UpgradeModule;

namespace Features.ShopModule.Scripts.Core {
    public sealed class ShopTreeService : IShopTreeService {
        private readonly ShopCatalog _shopCatalog;
        private readonly IUpgradeLevelsService _upgradeLevelsService;

        public ShopTreeService(ShopCatalog shopCatalog, IUpgradeLevelsService upgradeLevelsService) {
            _shopCatalog = shopCatalog;
            _upgradeLevelsService = upgradeLevelsService;
        }

        public ShopTreeNodeState StateOf(ShopTreeDefinition tree, int nodeIndex, int handWeaponsBought) {
            ShopTreeNode node = tree.Nodes[nodeIndex];
            if (IsBought(node, handWeaponsBought))
                return ShopTreeNodeState.Bought;

            // An upgrade is raised level by level, whatever the tree says.
            if (node.IsHandWeapon == false && _upgradeLevelsService.LevelOf(node.Upgrade) != node.Level - 1)
                return ShopTreeNodeState.Locked;

            foreach (int before in node.OpensAfter)
                if (IsBought(tree.Nodes[before], handWeaponsBought) == false)
                    return ShopTreeNodeState.Locked;

            return ShopTreeNodeState.Open;
        }

        public bool IsOpen(int entryIndex, int handWeaponsBought) {
            foreach (ShopTabDefinition tab in _shopCatalog.Tabs) {
                if (tab.Tree == null)
                    continue;

                for (int i = 0; i < tab.Tree.Nodes.Count; i++)
                    if (IsSoldBy(entryIndex, tab.Tree.Nodes[i]))
                        return StateOf(tab.Tree, i, handWeaponsBought) != ShopTreeNodeState.Locked;
            }

            return true;
        }

        public int EntryOf(ShopTreeNode node) =>
            node.IsHandWeapon ? _shopCatalog.EntryOfHandWeapon(node.HandWeapon) : _shopCatalog.EntryOfUpgrade(node.Upgrade);

        // An upgrade's entry sells its next level, so it is the node of that level.
        private bool IsSoldBy(int entryIndex, ShopTreeNode node) =>
            EntryOf(node) == entryIndex
            && (node.IsHandWeapon || node.Level == _upgradeLevelsService.LevelOf(node.Upgrade) + 1);

        private bool IsBought(ShopTreeNode node, int handWeaponsBought) {
            if (node.IsHandWeapon == false)
                return _upgradeLevelsService.LevelOf(node.Upgrade) >= node.Level;

            int entry = _shopCatalog.EntryOfHandWeapon(node.HandWeapon);
            return _shopCatalog.TryGetHandWeapon(entry, out int index)
                && ShopHandWeaponsBought.Contains(handWeaponsBought, index);
        }
    }
}
