using Features.OxygenModule.Scripts.Generated;
using Mirror;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // The player's air tank. It lives in the per-player PlayerOxygen model, so a rejoin with the same key gets it back;
    // the server's OxygenSystem spends and refills it.
    public sealed class PlayerOxygen : PlayerOxygenBridge {
        private OxygenConfiguration _configuration;

        public IReadOnlyPlayerOxygenModel Tank =>
            Bound;

        [Inject]
        private void InjectConfiguration(OxygenConfiguration configuration) =>
            _configuration = configuration;

        public override void OnStartServer() {
            base.OnStartServer();
            // A new key has an empty record; a rejoin keeps the stored air.
            bool isNew = Bound.TankSeconds <= 0f;
            ServerSetTankSeconds(_configuration.TankSeconds);
            if (isNew)
                ServerSetOxygen(_configuration.TankSeconds);
        }
    }
}
