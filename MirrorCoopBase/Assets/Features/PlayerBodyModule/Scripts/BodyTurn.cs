using Features.PlayerAnimationModule;
using UnityEngine;

namespace Features.PlayerBodyModule {
    // How far a standing body is still turned from where the player looks: it comes round softly, with a top speed,
    // instead of turning with the look.
    public sealed class BodyTurn {
        private float _lastLook;
        private bool _hasLastLook;
        private float _speed;

        // Degrees to add to the look for the body's facing (minus: the body is still to the left of it).
        public float Behind { get; private set; }

        // The look's yaw is relative to the carrier: a turning carrier takes the body along.
        public void Step(float lookYaw, bool isStanding, BodyTurnSettings settings, float deltaTime) {
            float turned = _hasLastLook ? Mathf.DeltaAngle(_lastLook, lookYaw) : 0f;
            _lastLook = lookYaw;
            _hasLastLook = true;
            if (deltaTime <= 0f)
                return;

            if (isStanding == false) {
                Behind *= Mathf.Exp(-deltaTime / settings.LetGoSeconds);
                _speed = 0f;
                return;
            }

            float behind = Mathf.SmoothDamp(Behind - turned, 0f, ref _speed, settings.Seconds, settings.MaxDegreesPerSecond,
                deltaTime);
            Behind = Mathf.Clamp(behind, -settings.MaxBehindDegrees, settings.MaxBehindDegrees);
        }

        // The next look is relative to another carrier.
        public void ForgetLook() =>
            _hasLastLook = false;

        // The body faces the look at once.
        public void Reset() {
            _hasLastLook = false;
            Behind = 0f;
            _speed = 0f;
        }
    }
}
