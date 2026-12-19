using Features.OxygenModule.Scripts.Generated;
using Features.UpgradeModule;
using Mirror;
using Zenject;

namespace Features.OxygenModule.Scripts {
    // The player's air tank. It lives in the per-player PlayerOxygen model, so a rejoin with the same key gets it back;
    // the server's OxygenSystem spends and refills it.
    public sealed class PlayerOxygen : PlayerOxygenBridge {
        private OxygenConfiguration _configuration;
        private IUpgradeLevelsService _upgrades;

        public IReadOnlyPlayerOxygenModel Tank =>
            Bound;

        [Inject]
        private void InjectDependencies(OxygenConfiguration configuration, IUpgradeLevelsService upgrades) {
            _configuration = configuration;
            _upgrades = upgrades;
        }

        public override void OnStartServer() {
            base.OnStartServer();
            // A new key has an empty record; a rejoin keeps the stored air.
            bool isNew = Bound.TankSeconds <= 0f;
            float tankSeconds = ServerSizeTank();
            if (isNew)
                ServerSetOxygen(tankSeconds);
        }

        // The tank is as big as the crew's upgrade makes it; gives that size in seconds of air.
        [Server]
        public float ServerSizeTank() {
            float tankSeconds = _upgrades.ValueOf(_configuration.TankUpgrade);
            if (Bound.TankSeconds != tankSeconds)
                ServerSetTankSeconds(tankSeconds);

            return tankSeconds;
        }
    }
}
