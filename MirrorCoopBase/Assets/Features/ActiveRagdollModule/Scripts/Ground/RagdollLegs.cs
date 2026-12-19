using UnityEngine;

namespace Features.ActiveRagdollModule {
    // The legs of a body: the limbs off the trunk, that is neither hovered nor the root.
    public static class RagdollLegs {
        public static bool IsLeg(RagdollLimb limb) =>
            limb.IsHovered == false && limb.IsRoot == false;

        // The lowest point of the legs' colliders, world height; positive infinity for a body with no legs.
        public static float LowestPoint(RagdollBody body) {
            float lowest = float.PositiveInfinity;
            foreach (RagdollLimb limb in body.Limbs) {
                if (IsLeg(limb) == false)
                    continue;

                foreach (Collider limbCollider in limb.Colliders)
                    if (limbCollider != null && limbCollider.enabled)
                        lowest = Mathf.Min(lowest, limbCollider.bounds.min.y);
            }

            return lowest;
        }

        // Whether a leg is over the point: the point lies inside a leg collider's bounds seen from above.
        public static bool IsOver(RagdollBody body, Vector3 point) {
            foreach (RagdollLimb limb in body.Limbs) {
                if (IsLeg(limb) == false)
                    continue;

                foreach (Collider limbCollider in limb.Colliders) {
                    if (limbCollider == null || limbCollider.enabled == false)
                        continue;

                    Bounds bounds = limbCollider.bounds;
                    if (point.x >= bounds.min.x && point.x <= bounds.max.x
                                                && point.z >= bounds.min.z && point.z <= bounds.max.z)
                        return true;
                }
            }

            return false;
        }
    }
}
