using System.Collections.Generic;

namespace Features.ShopModule.Editor {
    // What one sector holds and what its goods cost, for one crew.
    public sealed class SectorBudget {
        public string Name;
        // What the laid out rocks pay and teach, on average over a few fields.
        public float Money;
        public float Experience;
        public float RockCount;
        public long GoodsPrice;
        public readonly List<StepBudget> Steps = new();

        // How much more money there is than the goods cost, as a share of their price.
        public float Spare => GoodsPrice > 0 ? Money / GoodsPrice - 1f : 0f;

        // One moment when the shop gets new goods.
        public sealed class StepBudget {
            public int Tier;
            public int Experience;
            // What the crew has earned by then if it clears the sectors in their order.
            public float MoneyEarned;
            public bool IsReachable;
            public string Goods;
        }
    }
}
