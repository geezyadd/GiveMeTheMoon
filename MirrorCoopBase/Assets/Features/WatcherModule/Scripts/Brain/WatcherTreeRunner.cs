using Features.BehaviourTreeModule.Network;
using Features.WatcherModule.Body;
using Features.WatcherModule.Server;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.WatcherModule.Brain {
    // Runs the watcher's tree on the server (NetworkBtTreeRunner), keeps the watcher in its swarm while it is spawned
    // and removes it when the tree asks (after the tick).
    public sealed class WatcherTreeRunner : NetworkBtTreeRunner<WatcherTree> {
        [SerializeField] private WatcherMotor _motor;
        [SerializeField] private WatcherHealth _health;
        [SerializeField] private WatcherSlapReaction _slapReaction;
        [SerializeField] private WatcherParcelCarrier _parcelCarrier;
        [SerializeField] private WatcherStateSync _stateSync;

        private WatcherSwarmModel _watcherSwarmModel;
        private WatcherClaimsModel _watcherClaimsModel;
        private WatcherBrainBody _body;

        [Inject]
        private void InjectSwarm(WatcherSwarmModel watcherSwarmModel, WatcherClaimsModel watcherClaimsModel) {
            _watcherSwarmModel = watcherSwarmModel;
            _watcherClaimsModel = watcherClaimsModel;
        }

        private void LateUpdate() {
            if (_body != null && _body.IsRemovalRequested && isServer)
                NetworkServer.Destroy(gameObject);
        }

        public override void OnStartServer() {
            _watcherSwarmModel.Add(netIdentity);
            base.OnStartServer();
        }

        public override void OnStopServer() {
            base.OnStopServer();
            _watcherClaimsModel.ReleaseAll(netId);
            _watcherSwarmModel.Remove(netIdentity);
            _body = null;
        }

        protected override object[] TreeArguments() {
            _body = new WatcherBrainBody(netId, _motor, _health, _slapReaction, _parcelCarrier, _stateSync);
            return new object[] { _body };
        }
    }
}
