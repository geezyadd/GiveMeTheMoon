using System.Collections.Generic;

namespace Features.DiveModule.Progress {
    // What the shop puts on sale as its tiers open; the shop, a higher module, knows its goods.
    public interface IDiveStockNews {
        // The names of what is on sale now and was not before: new things first, then better levels of known ones. What waits
        // for both a tier and a blueprint is news once it has both.
        public IReadOnlyList<string> NamesOpened(DiveStock before, DiveStock now);
    }
}
