using UnityEngine;

namespace Features.CameraModule.Scripts.ViewMotion {
    // A small move of the first-person view on top of the look: an offset in the look's level frame (x right, y up,
    // z forward; meters) and a turn (pitch, yaw, roll; degrees).
    public readonly struct CameraViewMotionPose {
        public static readonly CameraViewMotionPose None = new(Vector3.zero, Vector3.zero);

        public readonly Vector3 Offset;
        public readonly Vector3 EulerDegrees;

        public CameraViewMotionPose(Vector3 offset, Vector3 eulerDegrees) {
            Offset = offset;
            EulerDegrees = eulerDegrees;
        }

        public static CameraViewMotionPose operator +(CameraViewMotionPose a, CameraViewMotionPose b) =>
            new(a.Offset + b.Offset, a.EulerDegrees + b.EulerDegrees);

        public static CameraViewMotionPose operator *(CameraViewMotionPose pose, float weight) =>
            new(pose.Offset * weight, pose.EulerDegrees * weight);
    }
}
