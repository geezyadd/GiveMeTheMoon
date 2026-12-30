using System;
using UnityEngine;

namespace Features.PlayerAnimationModule {
    // A pose of a long flight: the clip and how it is turned to fly well. A flying body is turned with its up along its
    // speed, so the turned clip should have its head up.
    [Serializable]
    public struct FlightPose {
        public AnimationClip Clip;
        [Tooltip("How the whole clip is turned, degrees: x head over heels, y around the standing body, z sideways.")]
        public Vector3 Turn;
    }
}
