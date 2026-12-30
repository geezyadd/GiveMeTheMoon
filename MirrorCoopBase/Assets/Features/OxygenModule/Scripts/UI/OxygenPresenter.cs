using Features.MvpModule;
using Features.OxygenModule.Scripts.Generated;
using Features.PlayerLifeModule.Scripts;
using Features.UpgradeModule;

namespace Features.OxygenModule.Scripts.UI {
    // The local player's air as the HUD bar, shown only while the tank is not full (off a platform or refilling) or
    // while the jetpack's fuel still fills near the shop, so that both go together.
    // No local player body yet: no bar. The bar is as long as the player's tank upgrade makes it; the first flight's
    // bigger supply is not an upgrade and keeps the length.
    public sealed class OxygenPresenter : PresenterBehaviour<OxygenViewBase> {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly OxygenConfiguration _configuration;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly RefillHudModel _refills;

        private IReadOnlyPlayerOxygenModel _tank;

        public OxygenPresenter(IPlayerBodyRegistry playerBodyRegistry, OxygenConfiguration configuration,
                               OwnUpgradesModel ownUpgrades, RefillHudModel refills) {
            _playerBodyRegistry = playerBodyRegistry;
            _configuration = configuration;
            _ownUpgrades = ownUpgrades;
            _refills = refills;
        }

        protected override void OnViewSet() {
            _playerBodyRegistry.OnClientBodiesChanged += Rebind;
            _ownUpgrades.OnChanged += RefreshLength;
            _refills.OnChanged += Refresh;
            Rebind();
            RefreshLength();
        }

        protected override void OnDisposed() {
            _playerBodyRegistry.OnClientBodiesChanged -= Rebind;
            _ownUpgrades.OnChanged -= RefreshLength;
            _refills.OnChanged -= Refresh;
            _refills.SetAirRefilling(false);
            Unbind();
        }

        private void Rebind() {
            PlayerLifeBody body = _playerBodyRegistry.LocalBody;
            PlayerOxygen oxygen = body != null ? body.GetComponent<PlayerOxygen>() : null;
            IReadOnlyPlayerOxygenModel tank = oxygen != null ? oxygen.Tank : null;
            if (tank == _tank) {
                Refresh();
                return;
            }

            Unbind();
            _tank = tank;
            if (_tank != null)
                _tank.OnChanged += Refresh;

            Refresh();
        }

        private void Unbind() {
            if (_tank != null)
                _tank.OnChanged -= Refresh;

            _tank = null;
        }

        private void RefreshLength() {
            UpgradeDefinition tankUpgrade = _configuration.TankUpgrade;
            View.SetExtraTankSeconds(_ownUpgrades.Levels.ValueOf(tankUpgrade) - tankUpgrade.Levels[0].Value);
        }

        private void Refresh() {
            bool hasTank = _tank != null && _tank.IsAvailable && _tank.TankSeconds > 0f;
            float share = hasTank ? OxygenRule.Share(_tank.Oxygen, _tank.TankSeconds) : 1f;
            _refills.SetAirRefilling(hasTank && share < 1f);
            View.SetBarVisible(hasTank && (share < 1f || _refills.IsFuelRefilling));
            View.SetAir(share, share < _configuration.LowShare);
            if (hasTank)
                View.SetSeconds(_tank.Oxygen, _tank.TankSeconds);
        }
    }
}
