namespace Features.PirateModule.Core {
    // Whether an island's pirates are there: they wake when someone comes within the wake distance and sleep only past
    // the sleep distance, so they do not flicker at the edge.
    public static class PirateWakeRule {
        public static bool ShouldBeAwake(bool isAwake, float nearestSqrDistance, float wakeDistance, float sleepDistance) {
            float distance = isAwake ? sleepDistance : wakeDistance;
            return nearestSqrDistance <= distance * distance;
        }
    }
}
