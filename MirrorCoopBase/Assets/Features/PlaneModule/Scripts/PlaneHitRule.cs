namespace Features.PlaneModule {
    // What a hit does to the plane.
    public static class PlaneHitRule {
        // A rock small enough to fly through. An unbreakable one is only shoved aside, so it has to be smaller.
        public static bool IsSmall(float rockSize, bool isUnbreakable, PlaneDamageSettings settings) =>
            rockSize <= (isUnbreakable ? settings.SmallUnbreakableSize : settings.SmallRockSize);

        // The direct speed is how fast the plane flies straight at the surface: along a wall it is nothing.
        public static PlaneHitKind KindOf(bool isSmall, bool isWing, float directSpeed, PlaneDamageSettings settings) {
            if (isSmall)
                return PlaneHitKind.Smash;
            if (directSpeed < settings.DirectHitSpeed)
                return PlaneHitKind.Scrape;

            return isWing ? PlaneHitKind.BreakWing : PlaneHitKind.Crash;
        }
    }
}
