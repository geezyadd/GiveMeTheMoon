using UnityEngine;

namespace Features.PlayerBodyModule {
    // Which way a body diving off a platform faces: the way it jumped, however the player looks round meanwhile (the clip
    // lays the body down, so turned with the look it would swing round like a propeller). After the dive it turns to the
    // look no faster than a set speed.
    public sealed class DiveFacing {
        private float? _yaw;

        // The dive goes this way, whatever the body faced.
        public void Face(float yaw) =>
            _yaw = yaw;

        // shownYaw: the facing shown until now; wantedYaw: where the body faces without a dive.
        public float Step(bool isDiving, bool isFlying, float shownYaw, float wantedYaw, float turnPerSecond, float deltaTime) {
            if (isDiving) {
                _yaw ??= shownYaw;
                return _yaw.Value;
            }

            if (isFlying == false)
                _yaw = null;
            if (_yaw.HasValue == false)
                return wantedYaw;

            float yaw = Mathf.MoveTowardsAngle(_yaw.Value, wantedYaw, turnPerSecond * deltaTime);
            _yaw = Mathf.Approximately(Mathf.DeltaAngle(yaw, wantedYaw), 0f) ? null : yaw;
            return yaw;
        }
    }
}
