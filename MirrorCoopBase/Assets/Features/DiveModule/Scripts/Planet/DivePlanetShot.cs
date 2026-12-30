using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Planet {
    // One explosion of the planet's blast, rolled: when, where (from the centre, in planet radii), which way it faces.
    public readonly struct DivePlanetShot {
        public VfxDefinition Effect { get; }
        public float Scale { get; }
        public float Delay { get; }
        public Vector3 Offset { get; }
        public Vector3 Up { get; }

        public DivePlanetShot(VfxDefinition effect, float scale, float delay, Vector3 offset, Vector3 up) {
            Effect = effect;
            Scale = scale;
            Delay = delay;
            Offset = offset;
            Up = up;
        }
    }
}
