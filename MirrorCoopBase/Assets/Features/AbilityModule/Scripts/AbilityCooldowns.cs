using System.Collections.Generic;

namespace Features.AbilityModule {
    // When each ability is ready again, by its index in the shop's hand weapons.
    public sealed class AbilityCooldowns {
        private readonly Dictionary<int, double> _readyAt = new();

        public double ReadyAt(int ability) =>
            _readyAt.TryGetValue(ability, out double readyAt) ? readyAt : double.NegativeInfinity;

        // early: how much before its time it may be used, seconds.
        public bool IsReady(int ability, double now, double early = 0d) =>
            now + early >= ReadyAt(ability);

        public void Start(int ability, double now, double seconds) =>
            _readyAt[ability] = now + seconds;

        public void Clear(int ability) =>
            _readyAt.Remove(ability);
    }
}
