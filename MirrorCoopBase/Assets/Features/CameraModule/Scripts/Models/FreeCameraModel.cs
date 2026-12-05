using UnityEngine;

namespace Features.CameraModule.Scripts.Models {
    // The free camera of this peer (for filming): IsEnabled is the debug window's toggle (DebugModule), IsActive is
    // true while the camera really flies (a local player exists). While active, the output camera stands on Position / Rotation.
    public sealed class FreeCameraModel {
        public bool IsEnabled { get; set; }
        public bool IsActive { get; set; }
        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; } = Quaternion.identity;
    }
}
