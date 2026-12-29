using UnityEngine;

namespace Features.DiveModule {
    // How much health an asteroid of a size has, what a hit leaves of it and how dark the damage shows it.
    public static class DiveAsteroidHealthRule {
        private const float ROUNDING = 0.05f;

        // How much a rock glows at this damage: 0 up to the start, then softly to 1 at the break. The light and the
        // shine sound both take it.
        public static float Glow(float damage, float startDamage) =>
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(startDamage, 1f, damage));

        public static float MaxHealth(float size, float healthPerMeter) =>
            Mathf.Max(size * healthPerMeter, 1f);

        // The size class's health (the same for every rock of the kind), or by width when the class gives none.
        public static float MaxHealth(in DiveAsteroidSizeClass sizeClass, float size, float healthPerMeter) =>
            sizeClass.Health > 0f ? sizeClass.Health : MaxHealth(size, healthPerMeter);

        // The same for a rock that may have come without the veins its kind has.
        public static float MaxHealth(in DiveAsteroidSizeClass sizeClass, float size, float healthPerMeter,
            bool isWithoutVeins) =>
            isWithoutVeins && sizeClass.HealthWithoutVeins > 0f
                ? sizeClass.HealthWithoutVeins
                : MaxHealth(sizeClass, size, healthPerMeter);

        // Less than ROUNDING left is only a rounding of many small hits: the rock is broken.
        public static float AfterHit(float health, float damage) {
            float left = health - Mathf.Max(damage, 0f);
            return left < ROUNDING ? 0f : left;
        }

        // 0 for a whole rock, 1 for one with no health left.
        public static float Damage(float health, float maxHealth) =>
            maxHealth <= 0f ? 1f : 1f - Mathf.Clamp01(health / maxHealth);

        public static Color Tint(float damage, Color brokenTint) =>
            Color.Lerp(Color.white, brokenTint, Mathf.Clamp01(damage));
    }
}
