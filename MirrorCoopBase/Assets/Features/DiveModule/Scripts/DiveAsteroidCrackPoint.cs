using UnityEngine;

namespace Features.DiveModule {
    // A point of a crack's line on the surface, and how far along the crack's growth it opens (0 at the crack's start,
    // 1 at the end of its longest arm; a branch's points carry on from where it leaves its arm).
    public readonly struct DiveAsteroidCrackPoint {
        public Vector3 Point { get; }
        public Vector3 Normal { get; }
        public float Share { get; }

        public DiveAsteroidCrackPoint(Vector3 point, Vector3 normal, float share) {
            Point = point;
            Normal = normal;
            Share = share;
        }
    }
}
