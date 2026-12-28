using UnityEngine;

namespace Features.PlayerAnimationModule {
    // Whether a body in the air starts a dive now: it has just run or jumped off a floor by itself, fast, and there is no
    // floor under it or where it flies next. One try per time in the air.
    public sealed class DiveStart {
        private const int Samples = 5;

        private float _airSeconds;
        private bool _isSpent = true;

        // Another dive has begun: this time in the air has no more of its own.
        public void Spend() =>
            _isSpent = true;

        // canDive: nothing else carries, holds or turns the body.
        public bool Step(bool isInAir, bool canDive, Vector3 position, Vector3 velocity, DiveSettings settings, float deltaTime) {
            if (isInAir == false) {
                _airSeconds = 0f;
                _isSpent = false;
                return false;
            }

            _airSeconds += deltaTime;
            // Carried off (the rope) or too late: this time in the air has no dive.
            _isSpent |= canDive == false || _airSeconds > settings.MaxAirSeconds;
            var along = new Vector3(velocity.x, 0f, velocity.z);
            if (_isSpent || along.magnitude < settings.MinSpeed || HasFloorAhead(position, along, settings))
                return false;

            _isSpent = true;
            return true;
        }

        private static bool HasFloorAhead(Vector3 position, Vector3 along, DiveSettings settings) {
            for (int i = 0; i < Samples; i++) {
                Vector3 point = position + along * (settings.FloorAheadSeconds * i / (Samples - 1));
                if (Physics.Raycast(point, Vector3.down, settings.FloorDepth, settings.FloorMask, QueryTriggerInteraction.Ignore))
                    return true;
            }

            return false;
        }
    }
}
