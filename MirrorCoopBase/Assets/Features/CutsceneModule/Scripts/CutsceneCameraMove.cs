using System;
using UnityEngine;

namespace Features.CutsceneModule {
    // A camera move as numbers: from one place to another while what it looks at moves too. All places are in the space
    // of something in the scene.
    [Serializable]
    public struct CutsceneCameraMove {
        public Vector3 From;
        public Vector3 To;
        public Vector3 LookFrom;
        public Vector3 LookTo;
        [Tooltip("How long the move takes, seconds.")]
        [Min(0.1f)] public float Seconds;
        [Range(10f, 100f)] public float FieldOfView;

        public Pose At(Pose space, float seconds) {
            float share = Mathf.SmoothStep(0f, 1f, seconds / Seconds);
            Vector3 position = Vector3.Lerp(From, To, share);
            Vector3 look = Vector3.Lerp(LookFrom, LookTo, share);
            return new Pose(space.position + space.rotation * position,
                space.rotation * Quaternion.LookRotation(look - position));
        }
    }
}
