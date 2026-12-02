using System.Collections.Generic;
using Features.NetworkModelModule.Scripts;

namespace Features.VoiceModule.Effects {
    // The voice effects that are on, by player, whether the player is heard right now or not.
    public sealed class VoiceEffectsModel {
        private static readonly IReadOnlyDictionary<VoiceEffect, float> NoEffects = new Dictionary<VoiceEffect, float>();

        private readonly Dictionary<PlayerKey, Dictionary<VoiceEffect, float>> _effects = new();

        public IReadOnlyCollection<PlayerKey> Players => _effects.Keys;

        public IReadOnlyDictionary<VoiceEffect, float> GetEffects(PlayerKey player) =>
            _effects.TryGetValue(player, out Dictionary<VoiceEffect, float> effects) ? effects : NoEffects;

        public void Set(PlayerKey player, VoiceEffect effect, float value) {
            if (_effects.TryGetValue(player, out Dictionary<VoiceEffect, float> effects) == false) {
                effects = new Dictionary<VoiceEffect, float>();
                _effects.Add(player, effects);
            }

            effects[effect] = value;
        }

        public void Remove(PlayerKey player, VoiceEffect effect) {
            if (_effects.TryGetValue(player, out Dictionary<VoiceEffect, float> effects) == false)
                return;

            effects.Remove(effect);
            if (effects.Count == 0)
                _effects.Remove(player);
        }
    }
}
