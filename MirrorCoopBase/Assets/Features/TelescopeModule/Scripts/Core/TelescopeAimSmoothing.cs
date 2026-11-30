using UnityEngine;

namespace Features.TelescopeModule.Core {
    // Eases another player's telescope toward each aim received, so the throttled updates read as a smooth turn (the
    // short way round). The first aim is taken at once.
    public sealed class TelescopeAimSmoothing {
        private readonly float _smoothingSeconds;

        private bool _hasValue;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; }

        public TelescopeAimSmoothing(float smoothingSeconds) =>
            _smoothingSeconds = smoothingSeconds;

        public void Advance(Vector2 target, float deltaTime) {
            if (_hasValue == false || _smoothingSeconds <= 0f) {
                SnapTo(target);
                return;
            }

            float share = 1f - Mathf.Exp(-deltaTime / _smoothingSeconds);
            Yaw += Mathf.DeltaAngle(Yaw, target.x) * share;
            Pitch += (target.y - Pitch) * share;
        }

        public void SnapTo(Vector2 aim) {
            Yaw = aim.x;
            Pitch = aim.y;
            _hasValue = true;
        }
    }
}
