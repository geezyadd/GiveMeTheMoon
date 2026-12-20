using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.UpgradeModule {
    // The upgrades a player can buy. The place in the list is the place of the level in the synced PlayerUpgrades model.
    [CreateAssetMenu(
        fileName = nameof(UpgradeCatalog) + "_Default",
        menuName = "Configurations/UpgradeModule/" + nameof(UpgradeCatalog))]
    public sealed class UpgradeCatalog : ScriptableObject {
        [SerializeField] private UpgradeDefinition[] _upgrades = Array.Empty<UpgradeDefinition>();

        public IReadOnlyList<UpgradeDefinition> Upgrades => _upgrades;

        // -1 when the upgrade is not sold.
        public int IndexOf(UpgradeDefinition upgrade) {
            for (int i = 0; i < _upgrades.Length; i++)
                if (_upgrades[i].Id == upgrade.Id)
                    return i;

            return -1;
        }
    }
}
