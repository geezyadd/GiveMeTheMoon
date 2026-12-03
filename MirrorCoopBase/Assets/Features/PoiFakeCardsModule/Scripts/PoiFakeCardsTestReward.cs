using Features.PoiChallengeModule;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PoiFakeCardsModule {
    // The lobby's reward for the right card: the plain test item (spec 02) laid on the guessed stand and handed to the
    // guesser, once. It changes no contract, finishes no point and fits no observatory.
    public sealed class PoiFakeCardsTestReward : NetworkBehaviour {
        [SerializeField] private PoiFakeCards _riddle;

        private PoiChallengeConfiguration _poiChallengeConfiguration;
        private IInstantiator _instantiator;

        [Inject]
        private void InjectDependencies(PoiChallengeConfiguration poiChallengeConfiguration, IInstantiator instantiator) {
            _poiChallengeConfiguration = poiChallengeConfiguration;
            _instantiator = instantiator;
        }

        public override void OnStartServer() =>
            _riddle.OnServerOpened += OnRiddleOpened;

        public override void OnStopServer() =>
            _riddle.OnServerOpened -= OnRiddleOpened;

        private void OnRiddleOpened() {
            Pose pose = _riddle.RewardPose;
            GameObject item = _instantiator.InstantiatePrefab(_poiChallengeConfiguration.TestItemPrefab.gameObject, pose.position, pose.rotation, null);
            NetworkServer.Spawn(item);
            _riddle.ServerHandOver(item);
        }
    }
}
