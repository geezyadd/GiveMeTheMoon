using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How fast the feet of the pack's walk, run and sprint clips go over the ground on the hero, meters per second. The
    // blend tree places each clip at its speed, so the legs step as fast as the body moves and the feet do not slide.
    [Serializable]
    public struct StrideSpeeds {
        // The pack has no backward sprint: between straight sideways and backward diagonally the fastest clip changes.
        private const float SIDEWAYS_DEGREES = 90f;
        private const float BACKWARD_DEGREES = 135f;

        [Min(0.1f)] public float Walk;
        [Min(0.1f)] public float Run;
        [Tooltip("Backward, straight and diagonal.")]
        [Min(0.1f)] public float RunBackward;
        [Tooltip("Forward and sideways; there is no backward sprint.")]
        [Min(0.1f)] public float Sprint;

        // How much faster than normal the clips play for this local velocity (x right, y forward): above 1 only for a body
        // faster than the fastest clip that way.
        public float PlaybackSpeed(Vector2 localVelocity) {
            float speed = localVelocity.magnitude;
            if (speed <= 0f)
                return 1f;

            float degrees = Vector2.Angle(Vector2.up, localVelocity);
            float fastest = Mathf.Lerp(Sprint, RunBackward, Mathf.InverseLerp(SIDEWAYS_DEGREES, BACKWARD_DEGREES, degrees));
            return Mathf.Max(1f, speed / fastest);
        }
    }
}
