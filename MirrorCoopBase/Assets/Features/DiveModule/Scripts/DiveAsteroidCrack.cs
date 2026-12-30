using UnityEngine;

namespace Features.DiveModule {
    // One crack on an asteroid, as the server keeps it: where it started, in the asteroid's own space, and how much
    // damage went into it. Synced, so every peer, a late one too, draws the same cracks.
    public struct DiveAsteroidCrack {
        public Vector3 LocalPoint;
        public float Damage;

        public DiveAsteroidCrack(Vector3 localPoint, float damage) {
            LocalPoint = localPoint;
            Damage = damage;
        }
    }
}
