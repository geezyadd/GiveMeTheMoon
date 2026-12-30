using UnityEngine;

namespace Features.DiveModule {
    // Where an asteroid goes, how wide it is, how it is turned, its shape and its size class (an index into the
    // configuration's size classes). A rock with veins has them in one of a few layouts; ANY_VEINS leaves the choice to the
    // spawner, NO_VEINS makes it a rock without them: a piece of a broken one.
    public readonly struct DiveAsteroidPlacement {
        public const int ANY_VEINS = -1;
        // Fits a byte: a far rock and a saved one keep it as that.
        public const int NO_VEINS = byte.MaxValue;

        public readonly Vector3 Position;
        public readonly float Size;
        public readonly Quaternion Rotation;
        public readonly int ShapeIndex;
        public readonly int SizeClassIndex;
        public readonly int VeinVariant;

        public DiveAsteroidPlacement(Vector3 position, float size, Quaternion rotation, int shapeIndex,
            int sizeClassIndex, int veinVariant = ANY_VEINS) {
            Position = position;
            Size = size;
            Rotation = rotation;
            ShapeIndex = shapeIndex;
            SizeClassIndex = sizeClassIndex;
            VeinVariant = veinVariant;
        }
    }
}
