using System;
using UnityEngine;

namespace Features.DiveModule.Opening {
    // The opening shot as numbers: a long lens low behind the crew that creeps in on them, the planet over their heads.
    [Serializable]
    public struct DiveOpeningShotShape {
        [Tooltip("How far behind the crew the camera starts, metres.")]
        [Min(0f)] public float StartDistance;
        [Tooltip("How far behind the crew it has crept by the time the player gets the view back, metres.")]
        [Min(0f)] public float EndDistance;
        [Tooltip("How long the creep takes, seconds.")]
        [Min(0.1f)] public float CreepSeconds;
        [Tooltip("Over the crew's feet, metres.")]
        public float Height;
        [Tooltip("To the right of the crew, metres.")]
        public float Side;
        [Tooltip("How far up the camera looks, degrees.")]
        public float LookUpDegrees;
        [Range(10f, 100f)] public float FieldOfView;

        public Pose At(Vector3 crew, Quaternion facing, float seconds) {
            float distance = Mathf.Lerp(StartDistance, EndDistance, Mathf.Clamp01(seconds / CreepSeconds));
            Vector3 position = crew + facing * new Vector3(Side, Height, -distance);
            return new Pose(position, facing * Quaternion.Euler(-LookUpDegrees, 0f, 0f));
        }
    }
}
