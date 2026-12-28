using UnityEngine;

namespace Features.DroneModule.Flight {
    // Notices that a drone on its way has not got anywhere for a while, whatever holds it.
    public sealed class DroneStuckWatch {
        private const float MOVED_METERS = 0.5f;

        private Vector3 _from;
        private float _seconds;

        public void Restart(Vector3 position) {
            _from = position;
            _seconds = 0f;
        }

        public bool IsStuck(Vector3 position, float deltaTime, float longestSeconds) {
            if ((position - _from).sqrMagnitude > MOVED_METERS * MOVED_METERS)
                Restart(position);

            _seconds += deltaTime;
            return _seconds > longestSeconds;
        }
    }
}
