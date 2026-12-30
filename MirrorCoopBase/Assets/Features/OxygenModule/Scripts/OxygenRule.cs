using UnityEngine;

namespace Features.OxygenModule.Scripts {
    // The air in a tank, in seconds of breathing: without air around it runs down a second per second, with air an
    // empty tank fills up over the refill time.
    public static class OxygenRule {
        public static float Step(float oxygen, float tankSeconds, bool isWithoutAir, float refillSeconds, float deltaTime) {
            if (isWithoutAir)
                return Mathf.Max(0f, oxygen - deltaTime);

            return Mathf.Min(tankSeconds, oxygen + tankSeconds / refillSeconds * deltaTime);
        }

        public static float Share(float oxygen, float tankSeconds) =>
            tankSeconds > 0f ? Mathf.Clamp01(oxygen / tankSeconds) : 0f;

        // The HUD bar grows with the tank's extra seconds, never shorter than the first tank's bar nor longer than the maximum.
        public static float BarWidth(float firstTankWidth, float extraSeconds, float widthPerExtraSecond, float maxWidth) =>
            Mathf.Clamp(firstTankWidth + extraSeconds * widthPerExtraSecond, firstTankWidth, Mathf.Max(firstTankWidth, maxWidth));

        // What a helper gives away: a share of the air they have, no more than fits the other's tank.
        public static float SharedAir(float helperOxygen, float share, float tankSeconds) =>
            Mathf.Min(helperOxygen * share, tankSeconds);

        public static bool IsEmpty(float oxygen) =>
            oxygen <= 0f;
    }
}
