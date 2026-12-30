using Features.CameraModule.Scripts.ViewMotion;
using UnityEngine;

namespace Features.CameraModule.Scripts {
    public sealed class CameraLookRig : MonoBehaviour {
        public Transform Anchor { get; set; }
        public float Yaw { get; set; }
        public float Pitch { get; set; }
        // Around the look's own forward, plus to the left.
        public float Roll { get; set; }
        // A world rotation laid over the look (CameraTiltModel): the look's level frame turns with it.
        public Quaternion Tilt { get; set; } = Quaternion.identity;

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

            // The tilt is a world rotation: turned into the anchor's frame, it goes before the look.
            Quaternion level = Quaternion.Inverse(anchor.rotation) * Tilt * anchor.rotation;
            transform.localPosition = level * (Quaternion.Euler(0f, Yaw, 0f) * motion.Offset);
            // Local to the rider, who is parented to the ship, so look does not counter-rotate when the ship turns.
            transform.localRotation = level * Quaternion.Euler(Pitch, Yaw, Roll) * Quaternion.Euler(motion.EulerDegrees);
        }
    }
}
