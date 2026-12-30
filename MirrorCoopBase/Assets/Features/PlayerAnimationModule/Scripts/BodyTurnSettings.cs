using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // How a standing body turns after the look.
    [Serializable]
    public struct BodyTurnSettings {
        [Tooltip("About how long the body takes to come round to the look, seconds. More: softer and later.")]
        [Min(0.01f)] public float Seconds;
        [Tooltip("The fastest the body turns, degrees per second.")]
        [Min(1f)] public float MaxDegreesPerSecond;
        [Tooltip("The look never gets further ahead of the body than this, degrees: past it the body is turned along at once.")]
        [Min(1f)] public float MaxBehindDegrees;
        [Tooltip("How fast a body still behind comes round once it walks or leaves the ground, seconds.")]
        [Min(0.01f)] public float LetGoSeconds;
    }
}
