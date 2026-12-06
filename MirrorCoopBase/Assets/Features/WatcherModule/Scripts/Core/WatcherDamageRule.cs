using UnityEngine;

namespace Features.WatcherModule.Core {
    // Health after a hit: never below 0, a negative damage does nothing.
    public sealed class WatcherDamageRule : IWatcherDamageRule {
        public float ApplyDamage(float health, float damage) =>
            Mathf.Max(0f, health - Mathf.Max(0f, damage));
    }
}
