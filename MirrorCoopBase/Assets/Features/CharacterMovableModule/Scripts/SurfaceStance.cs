using UnityEngine;

namespace Features.CharacterMovableModule.Scripts {
    // A body standing on a surface that is not a floor (the side of a rock): Tilt is the world rotation laid over the
    // body's upright frame, the floor's up turned to the surface's normal, smoothed by whoever stands it there, and
    // easing back to none after. IsActive while it stands. The pose, the eye, the camera and the look read it.
    public sealed class SurfaceStance {
        public bool IsActive { get; private set; }
        public Quaternion Tilt { get; private set; } = Quaternion.identity;

        public void Set(bool isActive, Quaternion tilt) {
            IsActive = isActive;
            Tilt = tilt;
        }

        public void Clear() =>
            Set(false, Quaternion.identity);
    }
}
