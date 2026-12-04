using Features.FlybyModule.Scripts.Core;
using Features.GameCoreModule.Contracts;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.FlybyModule.Scripts.Network {
    // The passing ship, a Mirror object with no transform sync: its pass and start time travel in the spawn message,
    // and every peer places it by the pass from its own copy of the run's ship, so it moves as smoothly as that ship.
    public sealed class FlybyShip : NetworkBehaviour {
        [Tooltip("Half of the model's height in the world, meters: added to the crossing gap so the hull, not the middle, keeps the gap.")]
        [SerializeField, Min(0f)] private float _halfHeightMeters = 7f;

        [SyncVar] private Vector3 _startOffset;
        [SyncVar] private Vector3 _relativeVelocity;
        [SyncVar] private float _durationSeconds;
        [SyncVar] private double _startTime;

        private IShipPositionSource _shipPositionSource;

        public float HalfHeightMeters => _halfHeightMeters;
        public FlybyPath Path => new(_startOffset, _relativeVelocity, _durationSeconds);
        public float ElapsedSeconds => (float)(NetworkTime.time - _startTime);

        [Inject]
        public void Construct(IShipPositionSource shipPositionSource) =>
            _shipPositionSource = shipPositionSource;

        // Server, before the spawn.
        public void ServerSetup(FlybyPath path, double startTime) {
            _startOffset = path.StartOffset;
            _relativeVelocity = path.RelativeVelocity;
            _durationSeconds = path.DurationSeconds;
            _startTime = startTime;
        }

        public override void OnStartClient() =>
            Place();

        private void LateUpdate() =>
            Place();

        private void Place() {
            if (_shipPositionSource == null || _shipPositionSource.TryGetShipPosition(out Vector3 shipPosition) == false)
                return;

            FlybyPath path = Path;
            transform.SetPositionAndRotation(shipPosition + path.OffsetAt(ElapsedSeconds), Quaternion.LookRotation(path.RelativeVelocity));
        }
    }
}
