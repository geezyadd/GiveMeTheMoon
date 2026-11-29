namespace Features.PirateModule.Core {
    public interface IPirateDamageRule {
        // The health left after a hit: never below 0; a hit on a pirate with no health left changes nothing.
        float ApplyDamage(float health, float damage);

        // The damage an explosion's wave does at the pirate: the full damage at the full-damage speed and above, less in
        // proportion to a slower wave (farther from the centre, a smaller explosion).
        float ExplosionDamage(float waveSpeed, float fullDamageSpeed, float fullDamage);
    }
}
