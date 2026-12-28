using System;
using System.Collections.Generic;
using Features.UpgradeModule;

namespace Features.PlaneModule.Editor.Tests {
    // Each upgrade in the list is at its second level, every other one at its first.
    public sealed class BoughtUpgrades : IUpgradeLevels {
        public HashSet<UpgradeDefinition> Upgrades { get; } = new();
        public bool IsRunOn => true;
        public int HandWeaponsBought => 0;

        public int LevelOf(UpgradeDefinition upgrade) =>
            Upgrades.Contains(upgrade) ? 1 : 0;

        public float ValueOf(UpgradeDefinition upgrade) =>
            upgrade.Levels[LevelOf(upgrade)].Value;

        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) =>
            throw new NotSupportedException();
    }
}
