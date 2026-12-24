using UnityEngine;

namespace Features.DiveModule.Places {
    // A rock of a place, from the place's middle.
    public readonly struct DivePlaceRock {
        public readonly Vector3 Offset;
        public readonly float Size;
        public readonly int ClassIndex;

        public DivePlaceRock(Vector3 offset, float size, int classIndex) {
            Offset = offset;
            Size = size;
            ClassIndex = classIndex;
        }

        public DivePlaceRock At(Vector3 offset) =>
            new(offset, Size, ClassIndex);
    }
}
