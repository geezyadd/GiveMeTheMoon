using Features.MvpModule;
using Features.OxygenModule.Scripts.Generated;
using Features.PlayerLifeModule.Scripts;

namespace Features.OxygenModule.Scripts.UI {
    // The local player's air as the HUD bar, shown only while the tank is not full (off a platform or refilling).
    // No local player body yet: no bar.
    public sealed class OxygenPresenter : PresenterBehaviour<OxygenViewBase> {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly OxygenConfiguration _configuration;

        private IReadOnlyPlayerOxygenModel _tank;

        public OxygenPresenter(IPlayerBodyRegistry playerBodyRegistry, OxygenConfiguration configuration) {
            _playerBodyRegistry = playerBodyRegistry;
            _configuration = configuration;
        }

        protected override void OnViewSet() {
            _playerBodyRegistry.OnClientBodiesChanged += Rebind;
            Rebind();
        }

        protected override void OnDisposed() {
            _playerBodyRegistry.OnClientBodiesChanged -= Rebind;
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

        private void Refresh() {
            bool hasTank = _tank != null && _tank.IsAvailable && _tank.TankSeconds > 0f;
            float share = hasTank ? OxygenRule.Share(_tank.Oxygen, _tank.TankSeconds) : 1f;
            View.SetBarVisible(hasTank && share < 1f);
            View.SetAir(share, share < _configuration.LowShare);
        }
    }
}
