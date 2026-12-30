using Features.MvpModule;
using Features.OxygenModule.Scripts.UI;
using Features.PlayerLifeModule.Scripts;

namespace Features.BackpackFlightModule.UI {
    // The local player's jetpack fuel on the HUD, shown from the first jetpack on; near the shop only until both it and
    // the air are full.
    public sealed class JetpackFuelPresenter : PresenterBehaviour<JetpackFuelViewBase> {
        private readonly IPlayerBodyRegistry _playerBodyRegistry;
        private readonly BackpackFlightConfiguration _configuration;
        private readonly RefillHudModel _refills;

        private PlayerBackpackFlight _flight;

        public JetpackFuelPresenter(IPlayerBodyRegistry playerBodyRegistry, BackpackFlightConfiguration configuration,
            RefillHudModel refills) {
            _playerBodyRegistry = playerBodyRegistry;
            _configuration = configuration;
            _refills = refills;
        }

        protected override void OnViewSet() {
            _playerBodyRegistry.OnClientBodiesChanged += Rebind;
            _refills.OnChanged += Refresh;
            Rebind();
        }

        protected override void OnDisposed() {
            _playerBodyRegistry.OnClientBodiesChanged -= Rebind;
            _refills.OnChanged -= Refresh;
            _refills.SetFuelRefilling(false);
            Unbind();
        }

        private void Rebind() {
            Unbind();
            PlayerLifeBody body = _playerBodyRegistry.LocalBody;
            _flight = body != null ? body.GetComponent<PlayerBackpackFlight>() : null;
            if (_flight != null)
                _flight.OnFuelChanged += Refresh;

            Refresh();
        }

        private void Unbind() {
            if (_flight != null)
                _flight.OnFuelChanged -= Refresh;

            _flight = null;
        }

        private void Refresh() {
            int jumps = _flight != null ? _flight.Jumps : 0;
            float fuel = _flight != null ? _flight.Fuel : 0f;
            bool isNearShop = _flight != null && _flight.IsNearShop;
            _refills.SetFuelRefilling(isNearShop && fuel < jumps);
            View.SetBarVisible(jumps > 0 && (isNearShop == false || fuel < jumps || _refills.IsAirRefilling));
            View.SetFuel(fuel, jumps, JetpackFuel.Share(fuel, jumps) < _configuration.LowShare);
        }
    }
}
