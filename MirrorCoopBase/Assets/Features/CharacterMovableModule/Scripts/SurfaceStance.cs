using Features.CharacterMovableModule.Scripts.Landing;
using Features.FloatingControllerModule;
using UnityEngine;

namespace Features.CharacterMovableModule.Scripts {
    // A body standing on a surface that is not a floor (the side of a rock): Tilt is the world rotation laid over the
    // body's upright frame, the floor's up turned to the surface's normal, smoothed by whoever stands it there, and
    // easing back to none after. IsActive while its feet are bound for the surface or on it, IsStanding once it has
    // landed there. Walk is where it walks on the surface, in the upright frame, flat, at most one long. The pose, the eye, the camera and the look read it.
    public sealed class SurfaceStance {
        public bool IsActive { get; private set; }
        public bool IsStanding { get; private set; }
        public Vector3 Walk { get; private set; }
        public Quaternion Tilt { get; private set; } = Quaternion.identity;
        // Still far from the surface: the pose flies head first and takes the tilt only for the landing.
        public bool IsFlyingIn { get; private set; }
        // How fast the pose goes head first on the way and then turns to the tilt: the time constant, seconds.
        public float PoseTurnSeconds { get; private set; }

        // The moving carrier the surface is on: the owner's body rides it for as long as it is set. Null for a surface that only
        // drifts (a rock).
        public ICarrier Carrier { get; set; }

        // The somersault onto the surface and the landing on the feet after it, seen in the surface's own frame (Tilt). The
        // floor's landing, but nothing slides here. Set by whoever stands the body there.
        public FloorLanding Landing { get; } = new();
        // A short jump over to the surface: tucked in, no somersault.
        public bool IsHopping => IsActive && Landing.IsHopping;

        // Hopping off the surface toward another one: it keeps the tilt until it is pulled away. Set by whoever stands the body there.
        public bool IsPushingOff { get; set; }

        public void Set(bool isActive, bool isStanding, Quaternion tilt) {
            IsActive = isActive;
            IsStanding = isStanding;
            Tilt = tilt;
        }

        public void SetFlyingIn(bool isFlyingIn, float poseTurnSeconds) {
            IsFlyingIn = isFlyingIn;
            PoseTurnSeconds = poseTurnSeconds;
        }

        public void SetWalk(Vector3 walk) =>
            Walk = walk;

        public void Clear() {
            Set(false, false, Quaternion.identity);
            SetFlyingIn(false, 0f);
            Walk = Vector3.zero;
            Carrier = null;
            IsPushingOff = false;
            Landing.Clear();
        }
    }
}
