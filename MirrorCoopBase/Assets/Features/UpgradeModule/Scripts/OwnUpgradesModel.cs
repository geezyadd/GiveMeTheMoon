using System;
using Features.UpgradeModule.Generated;

namespace Features.UpgradeModule {
    // Local: what the player of this peer has bought, for the shop window. Nothing until the player is here.
    public sealed class OwnUpgradesModel {
        private readonly UpgradeCatalog _catalog;
        private readonly UpgradeRunModel _run;
        private readonly IReadOnlyCrewUpgradesModel _crew;
        private IReadOnlyPlayerUpgradesModel _model;

        public IUpgradeLevels Levels { get; private set; }

        // The player's own bridge, for what is asked of the server.
        public PlayerUpgrades Player { get; private set; }

        public event Action OnChanged;

        public OwnUpgradesModel(UpgradeCatalog catalog, UpgradeRunModel run, IReadOnlyCrewUpgradesModel crew) {
            _catalog = catalog;
            _run = run;
            _crew = crew;
            _crew.OnChanged += RaiseChanged;
            Levels = new UpgradeLevels(null, crew, catalog, run);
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

            Levels = new UpgradeLevels(model, _crew, _catalog, _run);
            RaiseChanged();
        }

        private void RaiseChanged() =>
            OnChanged?.Invoke();
    }
}
