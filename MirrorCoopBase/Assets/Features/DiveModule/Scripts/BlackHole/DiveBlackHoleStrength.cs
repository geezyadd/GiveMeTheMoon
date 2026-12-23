namespace Features.DiveModule.BlackHole {
    // How strong one black hole is.
    public readonly struct DiveBlackHoleStrength {
        // How far it pulls rocks in from, metres; its look and its core grow with it.
        public float Reach { get; }
        // The damage its core does to each rock in it every tick.
        public float Damage { get; }

        public DiveBlackHoleStrength(float reach, float damage) {
            Reach = reach;
            Damage = damage;
        }
    }
}
