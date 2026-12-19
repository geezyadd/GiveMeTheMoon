using UnityEngine;

namespace Features.DiveModule {
    // Where the pieces of a broken rock go, in the break's own space: the smaller rocks spread evenly around its up
    // axis (two of them to opposite sides), the crystals in a ring across the line of two smaller rocks, so they come
    // out through the gap between them.
    public static class DiveAsteroidBreakupLayout {
        // A little over half: with no overlap the rocks' round hulls start clear of each other.
        private const float CLEARANCE = 0.55f;

        public static Vector3 ShardDirection(int index, int count) =>
            count <= 1 ? Vector3.zero : Quaternion.Euler(0f, 360f * index / count, 0f) * Vector3.right;

        // How far from the break a smaller rock starts; the overlap is the share of that way it is pushed back in, so
        // the rocks start inside each other and the physics pushes them apart.
        public static float ShardDistance(float shardSize, int count, float overlap) =>
            count <= 1 ? 0f : shardSize * CLEARANCE * (1f - overlap) / Mathf.Sin(Mathf.PI / count);

        // A piece is never wider than the given share of the rock it came out of, so it is always plainly smaller.
        public static float ShardSize(float pickedSize, float rockSize, float maxShare) =>
            Mathf.Min(pickedSize, rockSize * maxShare);

        public static Vector3 CrystalDirection(int index, int count) =>
            Quaternion.Euler(360f * index / Mathf.Max(count, 1), 0f, 0f) * Vector3.up;
    }
}
