using UnityEngine;

namespace Features.TentacleModule.Scripts.Core {
    // Where a tentacle grabs and grows from. The grip: the bow (the front of the box around the hull, in its middle)
    // at the deck edge. The root: ahead of and below the grip as it will be when the ship has stopped, fixed in the
    // world, so the ship runs into the tentacle's hold instead of the tentacle being carried along.
    public static class TentacleGrabRule {
        public static Vector3 BowGrip(Vector3 hullCenter, Vector3 hullHalfExtents, float deckTopY, float grabHeight) =>
            new(hullCenter.x, deckTopY + grabHeight, hullCenter.z + hullHalfExtents.z);

        // How far the ship goes from now until it stands: at its speed until the hold starts, then braking to 0.
        public static float StopDistance(float speed, float holdDelaySeconds, float brakeAcceleration) {
            speed = Mathf.Max(0f, speed);
            return speed * Mathf.Max(0f, holdDelaySeconds) + speed * speed / (2f * Mathf.Max(0.1f, brakeAcceleration));
        }

        // shipPosition / shipRotation: the ship now; velocity: its horizontal travel.
        public static TentacleGrab Pick(Vector3 gripLocal, Vector3 shipPosition, Quaternion shipRotation, Vector3 velocity,
                                        float holdDelaySeconds, float brakeAcceleration, float rootOut, float rootDown) {
            velocity.y = 0f;
            Vector3 travel = velocity.sqrMagnitude > 0.0001f
                ? velocity.normalized * StopDistance(velocity.magnitude, holdDelaySeconds, brakeAcceleration)
                : Vector3.zero;
            Vector3 stopGrip = shipPosition + travel + shipRotation * gripLocal;
            Vector3 ahead = shipRotation * Vector3.forward;
            ahead.y = 0f;
            ahead = ahead.sqrMagnitude > 0.0001f ? ahead.normalized : Vector3.forward;
            Vector3 root = stopGrip + ahead * rootOut + Vector3.down * rootDown;
            return new TentacleGrab(gripLocal, root, Upright(stopGrip - root, shipRotation));
        }

        // The root's turn: upright (the chain grows along its up, out of the flat anchor effect), turned only about
        // the vertical to face the grip; the IK bends it over to the grip.
        public static Quaternion Upright(Vector3 towardsGrip, Quaternion fallback) {
            towardsGrip.y = 0f;
            return towardsGrip.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(towardsGrip, Vector3.up) : fallback;
        }
    }
}
