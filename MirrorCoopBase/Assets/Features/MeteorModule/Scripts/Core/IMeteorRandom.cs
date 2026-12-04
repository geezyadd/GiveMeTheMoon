namespace Features.MeteorModule.Scripts.Core {
    public interface IMeteorRandom {
        // A roll in [0, 1).
        public float Value();

        // A value in [min, max].
        public float Range(float min, float max);
    }
}
