using System.Collections.Generic;
using UnityEngine;

namespace Features.UpgradeModule {
    // How far one player has come with their own upgrades. What the whole crew has together does not count.
    public static class UpgradeProgress {
        // 0: nothing bought, 1: every level bought; every level counts the same whatever it costs. notCounted: upgrades left out.
        public static float ShareOf(IUpgradeLevels levels, UpgradeCatalog catalog, IReadOnlyList<UpgradeDefinition> notCounted) {
            int bought = 0;
            int all = 0;
            foreach (UpgradeDefinition upgrade in catalog.Upgrades) {
                if (upgrade.IsCrewWide || IsIn(notCounted, upgrade))
                    continue;

                bought += levels.LevelOf(upgrade);
                all += upgrade.Levels.Count - 1;
            }

            return all == 0 ? 0f : Mathf.Clamp01(bought / (float)all);
        }

        // By the id: a build may hold several copies of one asset.
        private static bool IsIn(IReadOnlyList<UpgradeDefinition> list, UpgradeDefinition upgrade) {
            for (int i = 0; i < list.Count; i++)
                if (list[i].Id == upgrade.Id)
                    return true;

            return false;
        }
    }
}
