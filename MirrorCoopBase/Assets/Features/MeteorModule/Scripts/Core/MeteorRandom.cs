namespace Features.MeteorModule.Scripts.Core {
    public sealed class MeteorRandom : IMeteorRandom {
        private const float BELOW_ONE = 0.9999f;

        public float Value() =>
            UnityEngine.Random.value * BELOW_ONE;

        public float Range(float min, float max) =>
            UnityEngine.Random.Range(min, max);
    }
}
