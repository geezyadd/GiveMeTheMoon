using UnityEngine;

namespace Features.DiveModule {
    // One dive rock bursting, as a peer sees it: the middle of the rock, its widest size in metres, its kind, the
    // speed it had, who gets its crystals (a net id, 0 for nobody) and how many of them fit in their pocket.
    public readonly struct DiveRockBreak {
        public Vector3 Point { get; }
        public float Size { get; }
        public DiveAsteroidSizeClass SizeClass { get; }
        public Vector3 Velocity { get; }
        public uint CollectorNetId { get; }
        public int CollectedCount { get; }

        public DiveRockBreak(Vector3 point, float size, in DiveAsteroidSizeClass sizeClass, Vector3 velocity,
            uint collectorNetId, int collectedCount) {
            CollectedCount = collectedCount;
            Point = point;
            Size = size;
            SizeClass = sizeClass;
            Velocity = velocity;
            CollectorNetId = collectorNetId;
        }
    }
}
