using Features.MeteorModule.Scripts.Core;

namespace Features.MeteorModule.Editor.Tests {
    internal sealed class SeededMeteorRandom : IMeteorRandom {
        private readonly System.Random _random;

        public SeededMeteorRandom(int seed) =>
            _random = new System.Random(seed);

        public float Value() =>
            (float)_random.NextDouble();

        public float Range(float min, float max) =>
            min + (float)_random.NextDouble() * (max - min);
    }
}
