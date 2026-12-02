using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiChallengeModule {
    // The lobby's reward under a dome: once the dome is open the server lays out the plain test item in the dummy's
    // place, once. It changes no contract, finishes no point and fits no observatory.
    public sealed class PoiDomeTestReward : NetworkBehaviour {
        [SerializeField] private PoiDome _dome;

        private PoiChallengeConfiguration _poiChallengeConfiguration;
        private IInstantiator _instantiator;

        [Inject]
        private void InjectDependencies(PoiChallengeConfiguration poiChallengeConfiguration, IInstantiator instantiator) {
            _poiChallengeConfiguration = poiChallengeConfiguration;
            _instantiator = instantiator;
        }

        public override void OnStartServer() =>
            _dome.OnServerOpened += OnDomeOpened;

        public override void OnStopServer() =>
            _dome.OnServerOpened -= OnDomeOpened;

        private void OnDomeOpened() {
            Pose pose = _dome.RewardPose;
            GameObject item = _instantiator.InstantiatePrefab(_poiChallengeConfiguration.TestItemPrefab.gameObject, pose.position, pose.rotation, null);
            NetworkServer.Spawn(item);
        }
    }
}
