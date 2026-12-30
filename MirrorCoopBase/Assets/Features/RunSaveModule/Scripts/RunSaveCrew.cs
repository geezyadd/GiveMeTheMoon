using System.Collections.Generic;
using System.Linq;
using Features.DioramaModule.Cartridge;
using Features.DiveModule.Progress;
using Features.DiveModule.Progress.Generated;
using Features.PlaneModule.Yellow;
using Features.RunSaveModule.Data;
using Features.ShopModule.Scripts.Network;
using Features.UpgradeModule;
using Features.UpgradeModule.Generated;
using UnityEngine;
using Zenject;

namespace Features.RunSaveModule {
    // The server's: what the whole crew shares in a save: the money, the way through the dive, the crew's upgrades and the
    // yellow plane's cartridges.
    public sealed class RunSaveCrew : MonoBehaviour {
        [SerializeField] private CrewWallet _wallet;
        [SerializeField] private DiveProgress _progress;
        [SerializeField] private CrewUpgrades _upgrades;
        [SerializeField] private YellowPlaneCalls _yellowPlane;

        private IReadOnlyCrewUpgradesModel _upgradesModel;
        private UpgradeCatalog _catalog;

        public long Balance => _wallet.Balance;

        [Inject]
        private void InjectDependencies(IReadOnlyCrewUpgradesModel upgradesModel, UpgradeCatalog catalog) {
            _upgradesModel = upgradesModel;
            _catalog = catalog;
        }

        public void ServerCapture(RunSaveData data) {
            DiveProgressState progress = _progress.State;
            data.Balance = _wallet.Balance;
            data.OpenTier = progress.OpenTier;
            data.Earned = progress.Earned;
            data.Experience = progress.Experience;
            data.PlayerExperience = new Dictionary<string, int>(_progress.ServerExperienceByPlayer);
            data.Blueprints = progress.Blueprints;
            data.Crew = progress.Crew;
            for (int i = 0; i < _upgradesModel.Levels.Count; i++)
                if (_upgradesModel.Levels[i] > 0)
                    data.CrewLevels[_catalog.Upgrades[i].Id] = _upgradesModel.Levels[i];

            data.Cartridges.AddRange(_yellowPlane.ServerGetCartridges().Select(state => (int)state));
        }

        public void ServerRestore(RunSaveData data) {
            _wallet.ServerSetBalance(data.Balance);
            _progress.ServerSetState(new DiveProgressState {
                OpenTier = data.OpenTier,
                Earned = data.Earned,
                Experience = data.Experience,
                Blueprints = data.Blueprints,
                Crew = Mathf.Max(data.Crew, 1)
            });
            // A save from when the crew shared its experience: everyone in it goes on from the whole.
            _progress.ServerRestoreExperience(data.PlayerExperience is { Count: > 0 }
                ? data.PlayerExperience
                : data.Players.ToDictionary(player => player.Key, _ => data.Experience));
            for (int i = 0; i < _catalog.Upgrades.Count; i++)
                if (data.CrewLevels.TryGetValue(_catalog.Upgrades[i].Id, out int level))
                    for (int raised = 0; raised < level; raised++)
                        _upgrades.ServerRaise(i);

            _yellowPlane.ServerRestore(data.Cartridges.Select(state => (DioramaCartridgeState)state).ToArray());
        }
    }
}
