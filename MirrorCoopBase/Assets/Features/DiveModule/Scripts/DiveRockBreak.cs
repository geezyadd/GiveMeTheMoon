using UnityEngine;

namespace Features.DiveModule {
    // One dive rock bursting, as a peer sees it: the middle of the rock, its widest size in metres, its kind, the
    // speed it had and who gets its crystals (a net id, 0 for nobody).
    public readonly struct DiveRockBreak {
        public Vector3 Point { get; }
        public float Size { get; }
        public DiveAsteroidSizeClass SizeClass { get; }
        public Vector3 Velocity { get; }
        public uint CollectorNetId { get; }

        public DiveRockBreak(Vector3 point, float size, in DiveAsteroidSizeClass sizeClass, Vector3 velocity,
            uint collectorNetId) {
            Point = point;
            Size = size;
            SizeClass = sizeClass;
            Velocity = velocity;
            CollectorNetId = collectorNetId;
        }
    }
}
