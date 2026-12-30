using UnityEngine;

namespace Features.DiveModule {
    // The random draws of the field's layouts.
    public static class DiveFieldRandom {
        // Every direction is as likely: the height is even over the sphere, not the angle up from its equator.
        public static Vector3 Direction(System.Random random) =>
            Direction(random, new Vector2(-90f, 90f));

        // elevation: how far below and above the horizon it may point, degrees.
        public static Vector3 Direction(System.Random random, Vector2 elevation) {
            float height = Range(random, Mathf.Sin(elevation.x * Mathf.Deg2Rad), Mathf.Sin(elevation.y * Mathf.Deg2Rad));
            float flat = Mathf.Sqrt(Mathf.Max(1f - height * height, 0f));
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
