using UnityEngine;

namespace Features.DiveModule.FarRocks {
    // One mesh of a rock's look, with the material an untouched rock wears.
    public readonly struct DiveFarRockPart {
        public readonly Mesh Mesh;
        public readonly Matrix4x4 Place;
        public readonly bool IsPlaced;
        public readonly RenderParams Settings;

        public DiveFarRockPart(Mesh mesh, Matrix4x4 place, in RenderParams settings) {
            Mesh = mesh;
            Place = place;
            IsPlaced = place != Matrix4x4.identity;
            Settings = settings;
        }
    }
}
