namespace Features.PlaneModule {
    // What comes of an armoured plane flying into something.
    public static class PlaneRamRule {
        // The health: of a rock that can be broken; null for anything else (an unbreakable rock, a platform). Loose: it cannot
        // be broken but can be knocked away.
        public static PlaneRamResult Of(float? health, bool isSmall, bool isLoose, float directSpeed, float damage, PlaneDamageSettings settings) {
            if (health.HasValue && isSmall)
                return PlaneRamResult.Break;
            if (isLoose)
                return PlaneRamResult.Knock;

            return IsHit(directSpeed, settings) && health <= damage ? PlaneRamResult.Break : PlaneRamResult.Slide;
        }

        // Slower than this it only touches the surface: that does no damage.
        public static bool IsHit(float directSpeed, PlaneDamageSettings settings) =>
            directSpeed >= settings.DirectHitSpeed;
    }
}
