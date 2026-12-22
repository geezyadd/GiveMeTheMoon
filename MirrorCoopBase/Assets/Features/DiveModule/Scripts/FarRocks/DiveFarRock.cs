using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // A rock far from every player, kept as data only: it stands still, untouched, where it was left. Size 0 is an
    // empty place in the list.
    public readonly struct DiveFarRock {
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;
        public readonly float Size;
        public readonly byte SizeClassIndex;
        public readonly byte ShapeIndex;
        public readonly byte VeinVariant;

        public DiveFarRock(Vector3 position, Quaternion rotation, float size, int sizeClassIndex, int shapeIndex,
            int veinVariant) {
            Position = position;
            Rotation = rotation;
            Size = size;
            SizeClassIndex = (byte)sizeClassIndex;
            ShapeIndex = (byte)shapeIndex;
            VeinVariant = (byte)veinVariant;
        }

        public bool IsEmpty => Size <= 0f;
    }
}
