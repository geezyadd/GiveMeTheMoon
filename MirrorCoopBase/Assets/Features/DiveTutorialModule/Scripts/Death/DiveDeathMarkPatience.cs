using UnityEngine;

namespace Features.DiveTutorialModule.Death {
    // How long the player has not been flying to the place they died at.
    public sealed class DiveDeathMarkPatience {
        // Slower than this, m/s, a body only drifts.
        private const float MIN_SPEED = 1.5f;

        public float IdleSeconds { get; private set; }

        public void Reset() =>
            IdleSeconds = 0f;

        public void Step(Vector3 toPlace, Vector3 velocity, float headingDegrees, float deltaTime) {
            bool isHeadingThere = velocity.magnitude >= MIN_SPEED && Vector3.Angle(velocity, toPlace) <= headingDegrees;
            IdleSeconds = isHeadingThere ? 0f : IdleSeconds + deltaTime;
        }
    }
}
