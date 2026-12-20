using System;
using Features.UpgradeModule.Generated;

namespace Features.UpgradeModule {
    // Local: what the player of this peer has bought, for the shop window. Nothing until the player is here.
    public sealed class OwnUpgradesModel {
        private readonly UpgradeCatalog _catalog;
        private readonly UpgradeRunModel _run;
        private IReadOnlyPlayerUpgradesModel _model;

        public IUpgradeLevels Levels { get; private set; }

        // The player's own bridge, for what is asked of the server.
        public PlayerUpgrades Player { get; private set; }

        public event Action OnChanged;

        public OwnUpgradesModel(UpgradeCatalog catalog, UpgradeRunModel run) {
            _catalog = catalog;
            _run = run;
            Levels = new UpgradeLevels(null, catalog, run);
        }

        public void Set(IReadOnlyPlayerUpgradesModel model, PlayerUpgrades player) {
            Player = player;
            if (_model == model)
                return;

            if (_model != null)
                _model.OnChanged -= RaiseChanged;

            _model = model;
            if (_model != null)
                _model.OnChanged += RaiseChanged;

            Levels = new UpgradeLevels(model, _catalog, _run);
            RaiseChanged();
        }

        private void RaiseChanged() =>
            OnChanged?.Invoke();
    }
}
