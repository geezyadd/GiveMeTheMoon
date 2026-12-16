using Features.ShipModule.Scripts.Overboard;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // A loose rock floating around the platform. Its size class (small, medium, large) sets its mass, the same for
    // every rock of the class whatever its width, and how fast its drift and spin die down off the platforms. The
    // server sets the class before the spawn, which carries it to every peer, so every peer has the same mass (a
    // rope's pull uses it on the puller's peer too). Its OverboardDriftBody makes it fall on a platform and drift
    // weightless off it, like an item. The server simulates it; clients see it by its network body.
    public sealed class DiveAsteroid : NetworkBehaviour {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private OverboardDriftBody _driftBody;

        [SyncVar] private int _sizeClass;

        private DiveAsteroidFieldConfiguration _configuration;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration) =>
            _configuration = configuration;

        [Server]
        public void ServerSetSizeClass(int sizeClass) =>
            _sizeClass = sizeClass;

        public override void OnStartServer() {
            if (TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) == false)
                return;

            _body.mass = sizeClass.Mass;
            _driftBody.SetDriftDamping(sizeClass.DriftLinearDamping, sizeClass.DriftAngularDamping);
        }

        public override void OnStartClient() {
            if (TryGetSizeClass(out DiveAsteroidSizeClass sizeClass))
                _body.mass = sizeClass.Mass;
        }

        private bool TryGetSizeClass(out DiveAsteroidSizeClass sizeClass) {
            DiveAsteroidSizeClass[] classes = _configuration.SizeClasses;
            bool isKnown = _sizeClass >= 0 && _sizeClass < classes.Length;
            sizeClass = isKnown ? classes[_sizeClass] : default;
            return isKnown;
        }
    }
}
