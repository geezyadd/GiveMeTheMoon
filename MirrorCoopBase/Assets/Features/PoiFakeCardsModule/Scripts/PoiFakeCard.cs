using Features.ExplosionModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // A wrong press's fake card (next to its Grabbable, which cannot be stored): on the server it explodes when its
    // fuse is out, wherever it is then (in a hand, in flight after a throw, on the ground; a holder who dies or leaves
    // drops it), and is gone. It names no constellation and fits no observatory.
    public sealed class PoiFakeCard : NetworkBehaviour {
        private PoiFakeCardsConfiguration _poiFakeCardsConfiguration;
        private IExplosionService _explosionService;
        private double _explodesAt = double.PositiveInfinity;

        [Inject]
        private void InjectDependencies(PoiFakeCardsConfiguration poiFakeCardsConfiguration, IExplosionService explosionService) {
            _poiFakeCardsConfiguration = poiFakeCardsConfiguration;
            _explosionService = explosionService;
        }

        [Server]
        public void ServerArm(double explodesAt) =>
            _explodesAt = explodesAt;

        private void Update() {
            if (isServer == false || NetworkTime.time < _explodesAt)
                return;

            _explodesAt = double.PositiveInfinity;
            _explosionService.ServerExplode(transform.position, _poiFakeCardsConfiguration.Explosion);
            NetworkServer.Destroy(gameObject);
        }
    }
}
