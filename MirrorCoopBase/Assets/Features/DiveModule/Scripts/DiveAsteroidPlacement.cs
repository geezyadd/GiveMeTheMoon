using UnityEngine;

namespace Features.DiveModule {
    // Where an asteroid goes, how wide it is, how it is turned, its shape and its size class (an index into the
    // configuration's size classes).
    public readonly struct DiveAsteroidPlacement {
        public readonly Vector3 Position;
        public readonly float Size;
        public readonly Quaternion Rotation;
        public readonly int ShapeIndex;
        public readonly int SizeClassIndex;

        public DiveAsteroidPlacement(Vector3 position, float size, Quaternion rotation, int shapeIndex,
            int sizeClassIndex) {
            Position = position;
            Size = size;
            Rotation = rotation;
            ShapeIndex = shapeIndex;
            SizeClassIndex = sizeClassIndex;
        }
    }
}
