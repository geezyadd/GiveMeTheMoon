namespace Features.DiveModule.Veins {
    // What a hit on a closed vein did.
    public readonly struct DiveRockVeinStrike {
        // The share of its health the vein still has; 0: the hit opened it.
        public readonly float HealthShare;
        public readonly float RockDamage;
        // The part of the hit the vein had no health left for.
        public readonly float DamageLeft;

        public DiveRockVeinStrike(float healthShare, float rockDamage, float damageLeft) {
            HealthShare = healthShare;
            RockDamage = rockDamage;
            DamageLeft = damageLeft;
        }
    }
}
