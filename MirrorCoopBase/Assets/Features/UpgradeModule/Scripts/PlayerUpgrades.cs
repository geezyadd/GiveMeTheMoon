using Features.UpgradeModule.Generated;
using Mirror;
using Zenject;

namespace Features.UpgradeModule {
    // What this player has bought: their own upgrades and tools. They live in the per-player PlayerUpgrades model, so a
    // rejoin with the same key gets them back; a record of an earlier run starts over. The shop raises them on the server.
    public sealed class PlayerUpgrades : PlayerUpgradesBridge, IUpgradeLevels {
        private UpgradeCatalog _catalog;
        private UpgradeRunModel _run;
        private OwnUpgradesModel _own;
        private PlayerUpgradesModel _readModel;
        private UpgradeLevels _levels;

        public bool IsRunOn => Levels.IsRunOn;
        public int HandWeaponsBought => Levels.HandWeaponsBought;

        private UpgradeLevels Levels {
            get {
                if (_levels == null || _readModel != Bound) {
                    _readModel = Bound;
                    _levels = new UpgradeLevels(Bound, _catalog, _run);
                }

                return _levels;
            }
        }

        [Inject]
        private void InjectDependencies(UpgradeCatalog catalog, UpgradeRunModel run, OwnUpgradesModel own) {
            _catalog = catalog;
            _run = run;
            _own = own;
        }

        public int LevelOf(UpgradeDefinition upgrade) =>
            Levels.LevelOf(upgrade);

        public float ValueOf(UpgradeDefinition upgrade) =>
            Levels.ValueOf(upgrade);

        public bool TryGetNext(UpgradeDefinition upgrade, out UpgradeLevel next) =>
            Levels.TryGetNext(upgrade, out next);

        [Server]
        public void ServerRaise(int index) {
            ServerKeepToRun();
            ServerSetLevels(index, Bound.Levels[index] + 1);
        }

        [Server]
        public void ServerRecordHandWeapons(int handWeaponsBought) {
            ServerKeepToRun();
            ServerSetHandWeaponsBought(handWeaponsBought);
        }

        private void Update() {
            if (Bound == null)
                return;

            if (isServer)
                ServerKeepToRun();

            if (isLocalPlayer)
                _own.Set(Bound);
        }

        private void ServerKeepToRun() {
            if (_run.IsOn == false || Bound.Run == _run.Run)
                return;

            ServerSetRun(_run.Run);
            ServerSetHandWeaponsBought(0);
            ServerClearLevels();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                ServerAddLevels(0);
        }
    }
}
