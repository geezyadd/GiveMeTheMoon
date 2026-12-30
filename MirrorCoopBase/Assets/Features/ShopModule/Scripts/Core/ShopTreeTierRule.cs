using System.Collections.Generic;
using System.Linq;
using Features.ShopModule.Scripts.Configurations;

namespace Features.ShopModule.Scripts.Core {
    // At which tier of a dive the crew comes to own a node (pure). A plane opens by its blueprint alone, so it belongs to
    // the tier of the first upgrade that waits for the same blueprint, and one with no upgrades of its own to the last tier.
    public static class ShopTreeTierRule {
        public static int TierOf(ShopTreeNode node, IReadOnlyList<ShopTreeNode> goods, int startTier, int lastTier) {
            if (node.Blueprint == 0 || node.Tier > startTier)
                return node.Tier;

            return goods.Where(other => other.Blueprint == node.Blueprint && other.Tier > startTier)
                .Select(other => other.Tier)
                .DefaultIfEmpty(lastTier)
                .Min();
        }
    }
}
