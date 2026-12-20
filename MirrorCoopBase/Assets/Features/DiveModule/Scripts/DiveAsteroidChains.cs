using UnityEngine;

namespace Features.DiveModule {
    // The axes of the rock chains that lead out of the platform (DiveAsteroidSpiral winds round them): spread evenly
    // round it, every next one turned by the golden angle and at another height, so some lead up, some down and no two
    // lie close.
    public static class DiveAsteroidChains {
        public const float GOLDEN_ANGLE = 2.39996323f;

        public static Vector3 Direction(int chain, int count, float maxHeight, float turn) {
            float height = count > 1 ? Mathf.Lerp(-maxHeight, maxHeight, chain / (count - 1f)) : 0f;
            float flat = Mathf.Sqrt(1f - height * height);
            float angle = turn + GOLDEN_ANGLE * chain;
            return new Vector3(Mathf.Cos(angle) * flat, height, Mathf.Sin(angle) * flat);
        }
    }
}
