using System;

namespace Features.AbilityModule {
    // Local: the cooldowns of this peer's own player (by Time.timeAsDouble), for the HUD slots and the key presses.
    public sealed class LocalAbilitiesModel {
        private AbilityCooldowns _cooldowns = new();

        public event Action OnChanged;

        public double ReadyAt(int ability) =>
            _cooldowns.ReadyAt(ability);

        public bool IsReady(int ability, double now) =>
            _cooldowns.IsReady(ability, now);

        public void StartCooldown(int ability, double now, double seconds) {
            _cooldowns.Start(ability, now, seconds);
            OnChanged?.Invoke();
        }

        // The server did not take the use.
        public void EndCooldown(int ability) {
            _cooldowns.Clear(ability);
            OnChanged?.Invoke();
        }

        public void Reset() {
            _cooldowns = new AbilityCooldowns();
            OnChanged?.Invoke();
        }
    }
}
