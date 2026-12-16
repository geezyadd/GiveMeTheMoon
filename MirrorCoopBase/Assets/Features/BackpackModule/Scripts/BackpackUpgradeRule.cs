namespace Features.BackpackModule {
    // The backpack's levels are bought in turn: only the one right after the current one, while there is one.
    public static class BackpackUpgradeRule {
        public static bool CanUpgrade(int currentTier, int tier, int tierCount) =>
            tier == currentTier + 1 && tier < tierCount;
    }
}
