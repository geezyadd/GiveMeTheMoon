using System.Collections.Generic;
using Features.UpgradeModule;

namespace Features.PlaneModule {
    // Which plane comes for a player: the best one they have bought, the later in the list the better.
    public static class PlaneModelChoice {
        public const int None = -1;

        public static int BestOf(IReadOnlyList<PlaneModel> models, IUpgradeLevels upgrades) {
            for (int i = models.Count - 1; i >= 0; i--)
                if (upgrades.ValueOf(models[i].Upgrade) > 0f)
                    return i;

            return None;
        }
    }
}
