using UnityEngine;

namespace Features.PirateModule.Core {
    // How much a pirate loses to a weapon hit or an explosion.
    public sealed class PirateDamageRule : IPirateDamageRule {
        public float ApplyDamage(float health, float damage) {
            if (health <= 0f || damage <= 0f)
                return Mathf.Max(0f, health);

            return Mathf.Max(0f, health - damage);
        }

        public float ExplosionDamage(float waveSpeed, float fullDamageSpeed, float fullDamage) {
            if (waveSpeed <= 0f || fullDamage <= 0f)
                return 0f;
            if (fullDamageSpeed <= 0f)
                return fullDamage;

            return fullDamage * Mathf.Clamp01(waveSpeed / fullDamageSpeed);
        }
    }
}
