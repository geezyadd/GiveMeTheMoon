using UnityEngine;

namespace Features.DiveModule {
    // One dive rock bursting, as a peer sees it: the middle of the rock, its widest size in metres, its kind and the
    // speed it had.
    public readonly struct DiveRockBreak {
        public Vector3 Point { get; }
        public float Size { get; }
        public DiveAsteroidSizeClass SizeClass { get; }
        public Vector3 Velocity { get; }

        public DiveRockBreak(Vector3 point, float size, in DiveAsteroidSizeClass sizeClass, Vector3 velocity) {
            Point = point;
            Size = size;
            SizeClass = sizeClass;
            Velocity = velocity;
        }
    }
}
