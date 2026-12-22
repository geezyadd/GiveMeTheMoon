using Features.UpgradeModule.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.UpgradeModule {
    // The levels of the upgrades bought once for the whole crew (the radio tower), on the server: whoever buys one, every
    // player has it, a player who joins later too. A record of an earlier run starts over with nothing bought.
    public sealed class CrewUpgrades : CrewUpgradesBridge {
        private UpgradeCatalog _catalog;
        private UpgradeRunModel _run;
        private CrewUpgradesAccess _access;

        [Inject]
        private void InjectDependencies(UpgradeCatalog catalog, UpgradeRunModel run, CrewUpgradesAccess access) {
            _access = access;
            _catalog = catalog;
            _run = run;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            _access.Attach(this);
        }

        public override void OnStopServer() {
            _access.Detach(this);
            base.OnStopServer();
        }

        [Server]
        public void ServerRaise(int index) {
            ServerKeepToRun();
            ServerSetLevels(index, Model.Levels[index] + 1);
        }

        private void Update() {
            if (isServer && Model != null)
                ServerKeepToRun();
        }

        private void ServerKeepToRun() {
            if (_run.IsOn == false || (Model.Run == _run.Run && Model.Levels.Count == _catalog.Upgrades.Count))
                return;

            ServerSetRun(_run.Run);
            ServerClearLevels();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                ServerAddLevels(0);
        }
    }
}
