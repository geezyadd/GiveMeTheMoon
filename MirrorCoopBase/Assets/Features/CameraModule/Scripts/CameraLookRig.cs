using Features.CameraModule.Scripts.ViewMotion;
using UnityEngine;

namespace Features.CameraModule.Scripts {
    public sealed class CameraLookRig : MonoBehaviour {
        public Transform Anchor { get; set; }
        public float Yaw { get; set; }
        public float Pitch { get; set; }

        public void Apply() =>
            Apply(CameraViewMotionPose.None);

        // The view motion (CameraViewMotion) goes on top of the look: its turn after the look's, its offset in the
        // look's level frame, so a bob stays upright whatever the pitch.
        public void Apply(CameraViewMotionPose motion) {
            Transform anchor = Anchor;
            if (anchor == null)
                return;

            if (transform.parent != anchor) {
                transform.SetParent(anchor, false);
                transform.localScale = Vector3.one;
            }

            transform.localPosition = Quaternion.Euler(0f, Yaw, 0f) * motion.Offset;
            // Local to the rider, who is parented to the ship, so look does not counter-rotate when the ship turns.
            transform.localRotation = Quaternion.Euler(Pitch, Yaw, 0f) * Quaternion.Euler(motion.EulerDegrees);
        }
    }
}
