using UnityEngine;

namespace Features.ShopModule.Scripts.Core {
    // How the trader throws a bought item out of the window: in an arc into the buyer's head, or, with no head to
    // hit, to a point just in front of where the buyer stood.
    public static class ShopThrowPath {
        // Where the item comes down: this far short of the buyer, always in front of the window (its forward), however
        // near or far to the side the buyer stands.
        public static Vector3 Target(Vector3 window, Vector3 forward, Vector3 buyer, float shortOfBuyer, float leastDistance,
            float mostDegrees) {
            Vector3 ahead = Vector3.ProjectOnPlane(forward, Vector3.up).normalized;
            Vector3 toBuyer = Vector3.ProjectOnPlane(buyer - window, Vector3.up);
            float degrees = Mathf.Clamp(Vector3.SignedAngle(ahead, toBuyer, Vector3.up), -mostDegrees, mostDegrees);
            float distance = Mathf.Max(toBuyer.magnitude - shortOfBuyer, leastDistance);
            Vector3 target = window + Quaternion.AngleAxis(degrees, Vector3.up) * ahead * distance;
            target.y = buyer.y;
            return target;
        }

        // The speed that brings it from one point to the other in this time.
        public static Vector3 Velocity(Vector3 from, Vector3 to, float seconds, Vector3 gravity) =>
            (to - from) / seconds - gravity * (seconds * 0.5f);

        // Off the buyer's head: back the way it came, and up as fast.
        public static Vector3 Bounce(Vector3 flown, float speed) =>
            (Vector3.up - Vector3.ProjectOnPlane(flown, Vector3.up).normalized) * speed;
    }
}
