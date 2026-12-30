using Features.DiveModule.FarRocks;

namespace Features.DiveModule.Continuation {
    // A rock of a saved field: where and what it is, and the health it had left.
    public readonly struct DiveSavedRock {
        public const float WHOLE = -1f;

        public readonly DiveFarRock Rock;
        public readonly float Health;

        public DiveSavedRock(DiveFarRock rock, float health = WHOLE) {
            Rock = rock;
            Health = health;
        }

        public bool IsWhole => Health < 0f;
    }
}
