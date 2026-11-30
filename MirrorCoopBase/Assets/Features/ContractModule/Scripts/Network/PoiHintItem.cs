using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // A hint lying on a point's platform, an item the crew carries (next to its Grabbable; its body is kinematic until
    // the first hand lets go of it, so nothing knocks it off its place): the first hand that takes it
    // reports the hint found (the point is done); whoever holds it sees the constellation it names over the screen
    // (synced to every peer). With observatories it is the point's card, loaded there (ContractCardReceiver). The server spawns it through the container and tells it its point and hint.
    public sealed class PoiHintItem : NetworkBehaviour {
        [SerializeField] private Grabbable _grabbable;

        [SyncVar] private string _constellationId;

        [Inject] private IContractPoiProgress _contractPoiProgress;

        private int _pointIndex = -1;
        private HintDefinition _hint;
        private bool _isFound;

        // Known on the server only.
        public int PointIndex => _pointIndex;

        // The constellation this hint names (empty: none).
        public string ConstellationId => _constellationId;

        [Server]
        public void ServerSetHint(int pointIndex, HintDefinition hint, string constellationId) {
            _pointIndex = pointIndex;
            _hint = hint;
            _constellationId = constellationId;
        }

        private void FixedUpdate() {
            if (isServer == false || _isFound || _contractPoiProgress == null || _grabbable == null || _grabbable.CanBeGrabbed)
                return;

            _isFound = true;
            _contractPoiProgress.ServerOnHintPicked(_pointIndex, _hint);
        }
    }
}
