using Features.GameCoreModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Opening {
    // The dive takes players at any moment. While the whole crew is still on its first flight a new one starts that flight
    // too; later they appear in front of the trader.
    public sealed class DiveJoinPlace : MonoBehaviour, IMapJoinPlace {
        [Tooltip("In front of the trader.")]
        [SerializeField] private DiveOpeningPlaces _places;
        [Tooltip("Where the run starts.")]
        [SerializeField] private DiveOpeningPlaces _startPlaces;

        private MapJoinModel _joinModel;
        private DiveFirstFlightModel _firstFlight;

        [Inject]
        private void InjectDependencies(MapJoinModel joinModel, DiveFirstFlightModel firstFlight) {
            _joinModel = joinModel;
            _firstFlight = firstFlight;
        }

        private void Start() =>
            _joinModel.Set(this);

        private void OnDestroy() =>
            _joinModel?.Clear(this);

        public Pose TakeJoinPose() =>
            (_firstFlight.IsCrewOnWay ? _startPlaces : _places).TakePose();
    }
}
