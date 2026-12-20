namespace Features.PlayerAnimationModule {
    // Whether a flight shows a flight pose and which one: random by the flight's seed, so every peer that shows the body
    // picks the same with nothing sent for it; never the pose shown last.
    public static class FlightPosePick {
        public const int NONE = -1;

        private const int CHANCE_SALT = 0x5BD1E995;
        private const uint CHANCE_STEPS = 10000;

        // Chance: the share of flights that show a pose, 0 to 1.
        public static bool IsShown(int seed, float chance) =>
            Scramble(seed ^ CHANCE_SALT) % CHANCE_STEPS < chance * CHANCE_STEPS;

        public static int Next(int seed, int count, int last) {
            if (count <= 0)
                return NONE;

            bool skipsLast = count > 1 && last >= 0 && last < count;
            int choices = skipsLast ? count - 1 : count;
            int pick = (int)(Scramble(seed) % (uint)choices);
            return skipsLast && pick >= last ? pick + 1 : pick;
        }

        // Seeds close to each other (moments of time) give picks that have nothing to do with each other.
        private static uint Scramble(int seed) {
            unchecked {
                uint bits = (uint)seed;
                bits = (bits ^ (bits >> 16)) * 0x85EBCA6B;
                bits = (bits ^ (bits >> 13)) * 0xC2B2AE35;
                return bits ^ (bits >> 16);
            }
        }
    }
}
