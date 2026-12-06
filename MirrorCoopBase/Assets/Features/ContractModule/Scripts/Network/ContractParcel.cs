using Features.ContractModule.Scripts.Server;
using Features.GrabModule.Scripts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Scripts.Network {
    // The contract's parcel crate (next to its Grabbable). On the server: the first hand that takes it reports it taken,
    // a receiver whose trigger it touches is offered the delivery, and a parcel gone any other way (it drifted off and
    // was removed, the field or the contract ended) reports itself lost. The server spawns it through the container.
    public sealed class ContractParcel : NetworkBehaviour {
        private const int MAX_OVERLAPS = 16;

        [SerializeField] private Grabbable _grabbable;
        [Tooltip("How far around the crate's middle a receiver's trigger counts as touched, m.")]
        [SerializeField, Min(0.1f)] private float _receiverReach = 0.8f;

        [Inject] private IContractParcelService _contractParcelService;

        private readonly Collider[] _overlaps = new Collider[MAX_OVERLAPS];
        private bool _isTaken;
        private bool _isSettled;

        public Grabbable Grabbable => _grabbable;

        // Delivered or taken away by the contract: its going away is no loss.
        [Server]
        public void ServerMarkSettled() =>
            _isSettled = true;

        public override void OnStopServer() {
            if (_isSettled == false)
                _contractParcelService?.ServerOnParcelLost(this);
        }

        private void FixedUpdate() {
            if (isServer == false || _isSettled || _contractParcelService == null)
                return;

            if (_isTaken == false && _grabbable != null && _grabbable.CanBeGrabbed == false) {
                _isTaken = true;
                _contractParcelService.ServerOnParcelTaken(this);
            }

            TryDeliver();
        }

        private void TryDeliver() {
            int count = Physics.OverlapSphereNonAlloc(transform.position, _receiverReach, _overlaps, ~0, QueryTriggerInteraction.Collide);
            for (int i = 0; i < count; i++) {
                ContractParcelReceiver receiver = _overlaps[i].GetComponentInParent<ContractParcelReceiver>();
                if (receiver != null && _contractParcelService.ServerTryDeliver(this, receiver))
                    return;
            }
        }
    }
}
