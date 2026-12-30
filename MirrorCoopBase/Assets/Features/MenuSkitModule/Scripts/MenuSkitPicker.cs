using System.Collections.Generic;

namespace Features.MenuSkitModule {
    // Picks the next skit by weight, never the one that has just played.
    public static class MenuSkitPicker {
        public const int None = -1;

        // Roll: 0 to 1.
        public static int Pick(IReadOnlyList<float> weights, int last, float roll) {
            float total = 0f;
            for (int i = 0; i < weights.Count; i++)
                total += WeightOf(weights, i, last);

            float left = roll * total;
            int picked = None;
            for (int i = 0; i < weights.Count; i++) {
                float weight = WeightOf(weights, i, last);
                if (weight <= 0f)
                    continue;

                picked = i;
                left -= weight;
                if (left < 0f)
                    break;
            }

            return picked;
        }

        private static float WeightOf(IReadOnlyList<float> weights, int index, int last) =>
            index == last ? 0f : weights[index];
    }
}
