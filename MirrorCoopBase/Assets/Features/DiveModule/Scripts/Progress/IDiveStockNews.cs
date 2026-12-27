using System.Collections.Generic;

namespace Features.DiveModule.Progress {
    // What the shop puts on sale as its tiers open; the shop, a higher module, knows its goods.
    public interface IDiveStockNews {
        // The names of what the tiers above the first one, up to the last one, brought: new things first, then better
        // levels of known ones.
        public IReadOnlyList<string> NamesOpened(int aboveTier, int upToTier);

        // The same for the blueprints found after the first number, up to the last one.
        public IReadOnlyList<string> NamesOpenedByBlueprints(int above, int upTo);
    }
}
