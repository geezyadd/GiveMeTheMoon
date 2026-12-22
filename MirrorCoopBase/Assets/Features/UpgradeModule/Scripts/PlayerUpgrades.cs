using Features.UpgradeModule.Generated;
using Features.RunLogModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.UpgradeModule {
    // What this player has bought: their own upgrades and tools. They live in the per-player PlayerUpgrades model, so a
    // rejoin with the same key gets them back; a record of an earlier run starts over. The shop raises them on the server.
    public sealed class PlayerUpgrades : PlayerUpgradesBridge, IUpgradeLevels {
        private const float NO_DEBUG_VALUE = -1f;

        private IRunLog _runLog;
        private UpgradeCatalog _catalog;
        private UpgradeRunModel _run;
        private OwnUpgradesModel _own;
        private IReadOnlyCrewUpgradesModel _crew;
        private PlayerUpgradesModel _readModel;
        private UpgradeLevels _levels;

        public bool IsRunOn => Levels.IsRunOn;
        public int HandWeaponsBought => Levels.HandWeaponsBought;

        private UpgradeLevels Levels {
            get {
                if (_levels == null || _readModel != Bound) {
                    _readModel = Bound;
                    _levels = new UpgradeLevels(Bound, _crew, _catalog, _run);
                }

                return _levels;
            }
        }

        [Inject]
        private void InjectDependencies(UpgradeCatalog catalog, UpgradeRunModel run, OwnUpgradesModel own,
            IReadOnlyCrewUpgradesModel crew, IRunLog runLog) {
            _crew = crew;
            _runLog = runLog;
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

        // The debug window: this player's own value of an upgrade whatever is bought; below zero takes it back.
        public void RequestDebugValue(int index, float value) =>
            CmdSetDebugValue(index, value);

        [Command]
        private void CmdSetDebugValue(int index, float value) {
            if (Debug.isDebugBuild == false || _run.IsOn == false || index < 0 || index >= _catalog.Upgrades.Count)
                return;

            ServerKeepToRun();
            ServerSetDebugValues(index, value);
            _runLog.Count("debug_changes", connectionToClient);
        }

        private void Update() {
            if (Bound == null)
                return;

            if (isServer)
                ServerKeepToRun();

            if (isLocalPlayer)
                _own.Set(Bound, this);
        }

        private void ServerKeepToRun() {
            if (_run.IsOn == false || Bound.Run == _run.Run)
                return;

            ServerSetRun(_run.Run);
            ServerSetHandWeaponsBought(0);
            ServerClearLevels();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                ServerAddLevels(0);

            ServerClearDebugValues();
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                ServerAddDebugValues(NO_DEBUG_VALUE);
        }
    }
}
