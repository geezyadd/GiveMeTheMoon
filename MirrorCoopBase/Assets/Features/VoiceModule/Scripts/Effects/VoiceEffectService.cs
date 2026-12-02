using System;
using System.Collections.Generic;
using System.Linq;
using Features.GameCoreModule.Contracts;
using Features.NetworkModelModule.Scripts;
using Features.VoiceModule.Speakers;
using Zenject;

namespace Features.VoiceModule.Effects {
    // Keeps the effects in VoiceEffectsModel and sets them on the player's registered speaker; a new speaker gets the
    // player's effects before it starts.
    public sealed class VoiceEffectService : IVoiceEffectService, IInitializable, IDisposable, IGameplaySession {
        private readonly VoiceEffectsModel _voiceEffectsModel;
        private readonly VoiceSpeakersModel _voiceSpeakersModel;

        public VoiceEffectService(VoiceEffectsModel voiceEffectsModel, VoiceSpeakersModel voiceSpeakersModel) {
            _voiceEffectsModel = voiceEffectsModel;
            _voiceSpeakersModel = voiceSpeakersModel;
        }

        public void Initialize() =>
            _voiceSpeakersModel.OnSpeakerAdded += OnSpeakerAdded;

        public void Dispose() =>
            _voiceSpeakersModel.OnSpeakerAdded -= OnSpeakerAdded;

        public void SetEffect(PlayerKey player, VoiceEffect effect, float value) {
            _voiceEffectsModel.Set(player, effect, value);
            ApplyToSpeaker(player, effect, value);
        }

        public void ClearEffect(PlayerKey player, VoiceEffect effect) {
            _voiceEffectsModel.Remove(player, effect);
            ApplyToSpeaker(player, effect, effect.NeutralValue);
        }

        public void ClearEffects(PlayerKey player) {
            foreach (VoiceEffect effect in _voiceEffectsModel.GetEffects(player).Keys.ToList())
                ClearEffect(player, effect);
        }

        public void CleanupGameplay() {
            foreach (PlayerKey player in _voiceEffectsModel.Players.ToList())
                ClearEffects(player);
        }

        public void RestartGameplay() {
        }

        private void ApplyToSpeaker(PlayerKey player, VoiceEffect effect, float value) {
            if (_voiceSpeakersModel.TryGet(player, out VoiceSpeaker speaker))
                speaker.SetParameter(effect.ParameterName, value);
        }

        private void OnSpeakerAdded(PlayerKey player, VoiceSpeaker speaker) {
            foreach (KeyValuePair<VoiceEffect, float> effect in _voiceEffectsModel.GetEffects(player))
                speaker.SetParameter(effect.Key.ParameterName, effect.Value);
        }
    }
}
