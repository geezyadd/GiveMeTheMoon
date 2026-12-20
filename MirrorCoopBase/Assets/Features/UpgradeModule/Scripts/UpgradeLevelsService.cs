using Features.NetworkModelModule.Scripts;
using Features.UpgradeModule.Generated;

namespace Features.UpgradeModule {
    public sealed class UpgradeLevelsService : IUpgradeLevelsService {
        private readonly IReadOnlyPlayerUpgradesRegistry _players;
        private readonly UpgradeCatalog _catalog;
        private readonly UpgradeRunModel _run;

        public UpgradeLevelsService(IReadOnlyPlayerUpgradesRegistry players, UpgradeCatalog catalog, UpgradeRunModel run) {
            _players = players;
            _catalog = catalog;
            _run = run;
        }

        // An empty key (nobody's weapon) and an unknown player have nothing bought.
        public IUpgradeLevels Of(PlayerKey player) {
            IReadOnlyPlayerUpgradesModel model = null;
            if (player.IsEmpty == false)
                _players.TryGet(player, out model);

            return new UpgradeLevels(model, _catalog, _run);
        }
    }
}
