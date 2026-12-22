using Mirror;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Ricochet {
    // Draws the laser's hops on every peer: a bolt of light runs from rock to rock along the points the server sends.
    public sealed class DiveRicochetTrail : NetworkBehaviour {
        [Tooltip("The bolt that runs along the hops (DiveRicochetBolt with a trail).")]
        [SerializeField] private DiveRicochetBolt _boltPrefab;

        private DiveLaserRicochet _ricochet;

        [Inject]
        private void InjectDependencies(DiveLaserRicochet ricochet) =>
            _ricochet = ricochet;

        public override void OnStartServer() =>
            _ricochet.Attach(this);

        public override void OnStopServer() =>
            _ricochet.Detach(this);

        [Server]
        public void ServerFly(Vector3[] points) =>
            RpcFly(points);

        [ClientRpc]
        private void RpcFly(Vector3[] points) =>
            Instantiate(_boltPrefab, points[0], Quaternion.identity).Run(points);
    }
}
