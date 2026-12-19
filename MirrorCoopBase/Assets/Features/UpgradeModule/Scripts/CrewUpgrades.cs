using Features.UpgradeModule.Generated;
using Mirror;
using Zenject;

namespace Features.UpgradeModule {
    // The crew's upgrades, in the scene of a run: every run starts with none bought. The shop raises them on the server.
    public sealed class CrewUpgrades : CrewUpgradesBridge, ICrewUpgrades {
        private UpgradeCatalog _catalog;
        private CrewUpgradesBindingModel _binding;

        [Inject]
        private void InjectDependencies(UpgradeCatalog catalog, CrewUpgradesBindingModel binding) {
            _catalog = catalog;
            _binding = binding;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            ServerClearLevels();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                ServerAddLevels(0);

            _binding.Bind(this);
        }

        public override void OnStopServer() {
            _binding.Clear(this);
            base.OnStopServer();
        }

        [Server]
        public void ServerRaise(int index) =>
            ServerSetLevels(index, Model.Levels[index] + 1);
    }
}
