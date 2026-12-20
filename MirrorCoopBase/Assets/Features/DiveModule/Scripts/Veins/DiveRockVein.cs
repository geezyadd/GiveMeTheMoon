using UnityEngine;

namespace Features.DiveModule.Veins {
    // One vein of a big rock, as the server keeps it: where it lies on the surface, in the rock's own space, and the
    // share of its health it still has (1 untouched, 0 open). Synced, so every peer, a late one too, sees the same.
    public struct DiveRockVein {
        public Vector3 LocalPoint;
        public Vector3 LocalNormal;
        public float HealthShare;

        public DiveRockVein(Vector3 localPoint, Vector3 localNormal, float healthShare) {
            LocalPoint = localPoint;
            LocalNormal = localNormal;
            HealthShare = healthShare;
        }

        public bool IsOpen => HealthShare <= 0f;
    }
}
