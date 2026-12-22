using System.Collections.Generic;
using Features.UpgradeModule.Generated;
using UnityEngine;

namespace Features.UpgradeModule {
    // Reads one player's synced record, and the crew's for an upgrade bought for everyone; with no record (not here yet,
    // or no run on) nothing is bought.
    public sealed class UpgradeLevels : IUpgradeLevels {
        private readonly IReadOnlyPlayerUpgradesModel _model;
        private readonly IReadOnlyCrewUpgradesModel _crew;
        private readonly UpgradeCatalog _catalog;
        private readonly UpgradeRunModel _run;

        public UpgradeLevels(IReadOnlyPlayerUpgradesModel model, IReadOnlyCrewUpgradesModel crew, UpgradeCatalog catalog,
            UpgradeRunModel run) {
            _model = model;
            _crew = crew;
            _catalog = catalog;
            _run = run;
        }

        public bool IsRunOn =>
            _run.IsOn;

        public int HandWeaponsBought =>
            HasRecord ? _model.HandWeaponsBought : 0;

        private bool HasRecord =>
            _run.IsOn && _model != null;

        public int LevelOf(UpgradeDefinition upgrade) {
            int index = _catalog.IndexOf(upgrade);
            if (upgrade.IsCrewWide)
                return CrewLevelOf(upgrade, index);

            return HasRecord && index >= 0 && index < _model.Levels.Count
                ? Mathf.Clamp(_model.Levels[index], 0, upgrade.Levels.Count - 1)
                : 0;
        }

        // A value set by hand in the debug window goes before the bought level's.
        public float ValueOf(UpgradeDefinition upgrade) {
            int index = _catalog.IndexOf(upgrade);
            return HasRecord && index >= 0 && index < _model.DebugValues.Count && _model.DebugValues[index] >= 0f
                ? _model.DebugValues[index]
                : upgrade.Levels[LevelOf(upgrade)].Value;
        }

        private int CrewLevelOf(UpgradeDefinition upgrade, int index) =>
            _run.IsOn && _crew is { IsAvailable: true } && _crew.Run == _run.Run && index >= 0 && index < _crew.Levels.Count
                ? Mathf.Clamp(_crew.Levels[index], 0, upgrade.Levels.Count - 1)
                : 0;

        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) {
            IReadOnlyList<UpgradeLevel> levels = upgrade.Levels;
            int level = LevelOf(upgrade) + 1;
            next = level < levels.Count ? levels[level] : default;
            return level < levels.Count;
        }
    }
}
