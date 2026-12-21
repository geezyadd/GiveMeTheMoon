using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule {
    // One huge crystal floating in the field, too heavy for one player: it is hauled on the ropes to the shop, which
    // buys it whole (ShopModule's HeavyCrystalTrader). It is a DiveAsteroid of its own size class, with no health: tools
    // do not break it. The server simulates it.
    public sealed class DiveHeavyCrystal : NetworkBehaviour {
        [SerializeField] private Rigidbody _body;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveHeavyCrystalModel _model;

        public Vector3 Position => _body.worldCenterOfMass;
        // One rope never pulls it harder than this, newtons, however far it is stretched.
        public float MostRopePull => _configuration.HeavyCrystalMostRopePull;

        [Inject]
        private void InjectDependencies(DiveAsteroidFieldConfiguration configuration, DiveHeavyCrystalModel model) {
            _configuration = configuration;
            _model = model;
        }

        public override void OnStartServer() =>
            _model.Add(this);

        public override void OnStopServer() =>
            _model.Remove(this);

        // Over a floor (it has gravity there) the floor itself holds it.
        private void FixedUpdate() {
            if (isServer == false || _body.isKinematic || _body.useGravity || _body.IsSleeping())
                return;

            _body.linearVelocity = DiveHaulResistance.Step(_body.linearVelocity, _configuration.HeavyCrystalResistance,
                _body.mass, Time.fixedDeltaTime);
        }
    }
}
