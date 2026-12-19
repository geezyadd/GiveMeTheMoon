using System.Collections.Generic;
using Features.UpgradeModule.Generated;
using UnityEngine;

namespace Features.UpgradeModule {
    public sealed class UpgradeLevelsService : IUpgradeLevelsService {
        private readonly IReadOnlyCrewUpgradesModel _model;
        private readonly UpgradeCatalog _catalog;

        public UpgradeLevelsService(IReadOnlyCrewUpgradesModel model, UpgradeCatalog catalog) {
            _model = model;
            _catalog = catalog;
        }

        public bool IsRunOn =>
            _model.Levels.Count > 0;

        public int LevelOf(UpgradeDefinition upgrade) {
            int index = _catalog.IndexOf(upgrade);
            return index >= 0 && index < _model.Levels.Count
                ? Mathf.Clamp(_model.Levels[index], 0, upgrade.Levels.Count - 1)
                : 0;
        }

        public float ValueOf(UpgradeDefinition upgrade) =>
            upgrade.Levels[LevelOf(upgrade)].Value;

        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) {
            IReadOnlyList<UpgradeLevel> levels = upgrade.Levels;
            int level = LevelOf(upgrade) + 1;
            next = level < levels.Count ? levels[level] : default;
            return level < levels.Count;
        }
    }
}
