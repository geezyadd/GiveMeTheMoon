using Features.WeaponModule.Scripts.Definitions;

namespace Features.WeaponModule.Scripts.Hits {
    // The numbers of one weapon the server checks a reported hit against.
    public readonly struct WeaponHitLimits {
        public float ShotsPerSecond { get; }
        public float RangeMeters { get; }
        public int MaxHitsPerShot { get; }

        public WeaponHitLimits(float shotsPerSecond, float rangeMeters, int maxHitsPerShot) {
            ShotsPerSecond = shotsPerSecond;
            RangeMeters = rangeMeters;
            MaxHitsPerShot = maxHitsPerShot;
        }

        public static WeaponHitLimits CreateFor(WeaponDefinition weapon, float rangeMeters) =>
            new WeaponHitLimits(weapon.ShotsPerSecond, rangeMeters, weapon.Delivery.MaxHitsPerShot);
    }
}
