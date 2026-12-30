using Features.WeaponModule.Scripts.Definitions;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Projectiles {
    // The flight of a straight projectile that has to go off at a chosen distance: about its definition's speed, trimmed so
    // that a whole number of physics steps ends exactly there.
    public readonly struct ProjectileFlight {
        public float Speed { get; }
        public float LifetimeSeconds { get; }

        private ProjectileFlight(float speed, float lifetimeSeconds) {
            Speed = speed;
            LifetimeSeconds = lifetimeSeconds;
        }

        // Never farther than the definition's own range.
        public static ProjectileFlight To(ProjectileDefinition definition, float distance, float stepSeconds) =>
            To(Mathf.Clamp(distance, 0f, definition.RangeMeters), definition.Speed, stepSeconds);

        public static ProjectileFlight To(float distance, float speed, float stepSeconds) {
            int steps = Mathf.Max(1, Mathf.RoundToInt(distance / (speed * stepSeconds)));
            // The lifetime is counted before a step moves the projectile, so it runs out in the step after the last one.
            return new ProjectileFlight(distance / (steps * stepSeconds), (steps + 0.5f) * stepSeconds);
        }
    }
}
