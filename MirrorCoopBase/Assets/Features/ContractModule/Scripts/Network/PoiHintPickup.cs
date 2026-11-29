using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Mirror;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // A hint lying on a point's platform: aim + E picks it up. The server spawns it through the container and tells it
    // which point it lies on and which hint it carries; picking it up reports the hint and takes it away.
    public sealed class PoiHintPickup : InteractableBase {
        [Inject] private IContractPoiProgress _contractPoiProgress;

        private int _pointIndex = -1;
        private HintDefinition _hint;
        private bool _isPicked;

        [Server]
        public void ServerSetHint(int pointIndex, HintDefinition hint) {
            _pointIndex = pointIndex;
            _hint = hint;
        }

        public override bool CanUse(NetworkIdentity user, GrabController grab) =>
            _isPicked == false;

        public override void ServerUse(NetworkIdentity user, GrabController grab) {
            if (_isPicked || _contractPoiProgress == null)
                return;

            _isPicked = true;
            _contractPoiProgress.ServerOnHintPicked(_pointIndex, _hint);
            NetworkServer.Destroy(gameObject);
        }
    }
}
