using System;
using System.Collections.Generic;
using System.Linq;
using Features.DiveModule.Progress;
using Features.ShopModule.Scripts.Configurations;

namespace Features.ShopModule.Scripts.Core {
    // The names on the shop's tree nodes that a tier or a blueprint opens.
    public sealed class ShopStockNews : IDiveStockNews {
        private readonly ShopCatalog _catalog;

        public ShopStockNews(ShopCatalog catalog) =>
            _catalog = catalog;

        public IReadOnlyList<string> NamesOpened(int aboveTier, int upToTier) =>
            Names(node => node.Tier > aboveTier && node.Tier <= upToTier);

        public IReadOnlyList<string> NamesOpenedByBlueprints(int above, int upTo) =>
            Names(node => node.Blueprint > above && node.Blueprint <= upTo);

        private IReadOnlyList<string> Names(Func<ShopTreeNode, bool> isOpened) =>
            _catalog.Tabs.Where(tab => tab.Tree != null)
                .SelectMany(tab => tab.Tree.Nodes)
                .Where(isOpened)
                .OrderBy(node => node.IsHandWeapon || node.Level == 1 ? 0 : 1)
                .Select(node => node.IsHandWeapon ? node.HandWeapon.DisplayName : node.Upgrade.DisplayName)
                .Distinct()
                .ToList();
    }
}
