using Features.DiveModule.Opening;
using Features.PlayerLifeModule.Scripts;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Death {
    // Dead divers come back in front of the trader's window; one who died on the first flight, before ever getting there,
    // starts that flight over.
    public sealed class DiveRespawnPlace : MonoBehaviour, IPlayerRespawnPlace {
        [SerializeField] private DiveOpeningPlaces _places;
        [Tooltip("Where the run starts.")]
        [SerializeField] private DiveOpeningPlaces _startPlaces;

        private PlayerRespawnModel _respawnModel;
        private DiveFirstFlightModel _firstFlight;

        [Inject]
        private void InjectDependencies(PlayerRespawnModel respawnModel, DiveFirstFlightModel firstFlight) {
            _respawnModel = respawnModel;
            _firstFlight = firstFlight;
        }

        private void Start() =>
            _respawnModel.Set(this);

        private void OnDestroy() =>
            _respawnModel?.Clear(this);

        public Pose TakePose(PlayerLifeBody body) =>
            (_firstFlight.IsOn(body.netId) ? _startPlaces : _places).TakePose();
    }
}
