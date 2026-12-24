using UnityEngine;

namespace Features.DiveModule {
    // The random draws of the field's layouts.
    public static class DiveFieldRandom {
        // Every direction is as likely: the height is even over the sphere, not the angle up from its equator.
        public static Vector3 Direction(System.Random random) {
            float height = Range(random, -1f, 1f);
            float flat = Mathf.Sqrt(1f - height * height);
            float angle = Range(random, 0f, Mathf.PI * 2f);
            return new Vector3(Mathf.Cos(angle) * flat, height, Mathf.Sin(angle) * flat);
        }

        // The mean of two even draws: most often in the middle of the range, seldom at its ends.
        public static float MiddleOf(System.Random random, Vector2 range) =>
            (Range(random, range.x, range.y) + Range(random, range.x, range.y)) * 0.5f;

        public static float Size(System.Random random, DiveAsteroidSizeClass sizeClass) =>
            Range(random, sizeClass.MinSize, sizeClass.MaxSize);

        public static float Range(System.Random random, float min, float max) =>
            min + (float)random.NextDouble() * (max - min);
    }
}
