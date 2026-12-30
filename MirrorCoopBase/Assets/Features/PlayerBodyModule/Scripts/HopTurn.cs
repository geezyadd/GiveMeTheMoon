using Features.CharacterMovableModule.Scripts.Landing;
using UnityEngine;

namespace Features.PlayerBodyModule {
    // The turn of a body hopping over to a near rock, with the leap's clip: from however it stood it swings chest first along
    // the way, so that the back leg pushes the old rock off and the front leg reaches for the new one, then its feet come down
    // onto the new rock's surface and it lands on the front foot.
    public sealed class HopTurn {
        // The leap clip's own times: the back leg is stretched out by the first, the front leg reaches out until the second and
        // is down at the third.
        private const float LeapShare = 0.3f;
        private const float ReachShare = 0.45f;
        private const float FootDownShare = 0.85f;
        // How much leaning back, legs first, counts when the two rocks face each other and nothing else tells where up is.
        private const float LeanBack = 0.2f;

        private Quaternion _start = Quaternion.identity;
        private Vector3 _direction;
        private int _hopCount = -1;

        // The tilt to show: shown and surface are tilts too, facing is the turn around the up axis under them.
        public Quaternion Tilt(Quaternion shown, Quaternion surface, Quaternion facing, FloorLanding landing) {
            Quaternion landed = surface * facing;
            if (landing.HopCount != _hopCount) {
                _hopCount = landing.HopCount;
                _start = shown * facing;
                _direction = landing.HopDirection;
            }

            // The surface's tilt itself still turns from the old rock's at the start.
            Quaternion leap = Leap(_start, landed, _direction);
            float share = landing.FlipShare;
            Quaternion body = share < ReachShare
                ? Quaternion.Slerp(_start, leap, Eased(0f, LeapShare, share))
                : Quaternion.Slerp(leap, landed, Eased(ReachShare, FootDownShare, share));
            return body * Quaternion.Inverse(facing);
        }

        // Chest along the way, the head between where it was and where it will be.
        private static Quaternion Leap(Quaternion start, Quaternion landed, Vector3 direction) {
            if (direction == Vector3.zero)
                return Quaternion.Slerp(start, landed, 0.5f);

            Vector3 up = Vector3.ProjectOnPlane(
                start * Vector3.up + landed * Vector3.up + start * Vector3.back * LeanBack, direction);
            return up.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(direction, up) : Quaternion.Slerp(start, landed, 0.5f);
        }

        private static float Eased(float from, float to, float share) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, share));
    }
}
