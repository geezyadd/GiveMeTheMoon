using System;
using System.Collections.Generic;
using FMODUnity;
using Mirror;
using Features.NetworkModelModule.Scripts;
using Features.UpgradeModule;
using Features.VoiceModule.Network;
using Features.VoiceModule.Passages;
using Features.VoiceModule.Speakers;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Distance {
    // Sets the distance parameters (VoiceDistanceSettings) of every living player's 3D voice by the distance from the
    // FMOD listener to their mouth, each frame and smoothed. A new speaker gets them before its event starts. The 2D
    // voices of the dead are left alone. The players' radios make the distance shorter (VoiceRadioRule), except for the
    // near fade (VoiceNearFade), which goes by the real one. A voice a passage carries (VoicePassage) is not faded by the
    // way.
    public sealed class VoiceDistanceSystem : IInitializable, IDisposable, ILateTickable {
        private readonly VoiceBodiesModel _voiceBodiesModel;
        private readonly VoiceSpeakersModel _voiceSpeakersModel;
        private readonly VoiceConfiguration _voiceConfiguration;
        private readonly IUpgradeLevelsService _upgrades;
        private readonly OwnUpgradesModel _ownUpgrades;
        private readonly VoiceSourceService _voiceSourceService;
        // The values last set on each player's speaker; a different speaker starts again from its target.
        private readonly Dictionary<PlayerKey, SpeakerValues> _setValues = new();

        public VoiceDistanceSystem(
            VoiceBodiesModel voiceBodiesModel,
            VoiceSpeakersModel voiceSpeakersModel,
            VoiceConfiguration voiceConfiguration,
            IUpgradeLevelsService upgrades,
            OwnUpgradesModel ownUpgrades,
            VoiceSourceService voiceSourceService) {
            _voiceSourceService = voiceSourceService;
            _upgrades = upgrades;
            _ownUpgrades = ownUpgrades;
            _voiceBodiesModel = voiceBodiesModel;
            _voiceSpeakersModel = voiceSpeakersModel;
            _voiceConfiguration = voiceConfiguration;
        }

        private VoiceDistanceSettings DistanceSettings =>
            _voiceConfiguration.Distance;

        public void Initialize() {
            _voiceSpeakersModel.OnSpeakerAdded += OnSpeakerAdded;
            _voiceBodiesModel.OnBodyRemoved += OnBodyRemoved;
        }

        public void Dispose() {
            _voiceSpeakersModel.OnSpeakerAdded -= OnSpeakerAdded;
            _voiceBodiesModel.OnBodyRemoved -= OnBodyRemoved;
            _setValues.Clear();
        }

        public void LateTick() {
            IReadOnlyList<PlayerVoice> bodies = _voiceBodiesModel.Bodies;
            float deltaTime = Time.unscaledDeltaTime;
            for (int i = 0; i < bodies.Count; i++)
                UpdateSpeaker(bodies[i], deltaTime);
        }

        private void UpdateSpeaker(PlayerVoice body, float deltaTime) {
            PlayerKey player = body.Key;
            if (_voiceSpeakersModel.TryGet(player, out VoiceSpeaker speaker) == false
                || speaker.Kind != VoiceSpeakerKind.Spatial)
                return;

            VoiceDistanceValues target = Evaluate(body);
            VoiceDistanceValues values = _setValues.TryGetValue(player, out SpeakerValues last) && last.Speaker == speaker
                ? VoiceDistanceValues.Smooth(last.Values, target, deltaTime, DistanceSettings.SmoothingSeconds)
                : target;

            Apply(player, speaker, values);
        }

        // Raised before the speaker's event starts: it starts at the right volume, not at full.
        private void OnSpeakerAdded(PlayerKey player, VoiceSpeaker speaker) {
            if (speaker.Kind != VoiceSpeakerKind.Spatial || TryGetBody(player, out PlayerVoice body) == false)
                return;

            Apply(player, speaker, Evaluate(body));
        }

        private void OnBodyRemoved(PlayerVoice body) =>
            _setValues.Remove(body.Key);

        private void Apply(PlayerKey player, VoiceSpeaker speaker, VoiceDistanceValues values) {
            VoiceDistanceSettings settings = DistanceSettings;
            SetParameter(speaker, settings.Attenuation, values.Attenuation);
            SetParameter(speaker, settings.Reverb, values.Reverb);
            SetParameter(speaker, settings.Delay, values.Delay);
            speaker.SetVolume(values.NearVolume);
            _setValues[player] = new SpeakerValues(speaker, values);
        }

        // An event without the parameter is reported once by the speaker and plays on unchanged.
        private static void SetParameter(VoiceSpeaker speaker, VoiceDistanceParameter parameter, float value) {
            if (parameter.IsSet)
                speaker.SetParameter(parameter.ParameterName, value);
        }

        private VoiceDistanceValues Evaluate(PlayerVoice body) {
            VoiceSource source = _voiceSourceService.Locate(body);
            float distance = DistanceToListener(source.Position);
            VoiceDistanceValues values = DistanceSettings
                .Evaluate(source.IsCarried ? 0f : HeardDistance(body, distance))
                .WithNearVolume(_voiceConfiguration.NearFade.Evaluate(distance));
            return source.Size == VoiceSize.Big ? values.WithReverbFrom(_voiceConfiguration.GiantReverb) : values;
        }

        private float HeardDistance(PlayerVoice body, float distance) {
            UpgradeDefinition radio = _voiceConfiguration.RadioUpgrade;
            return VoiceRadioRule.HeardDistance(distance,
                _upgrades.Of(body.Key).ValueOf(radio), _ownUpgrades.Levels.ValueOf(radio));
        }

        // From where the 3D sound is heard (the nearest FMOD listener, its attenuation object if it has one). Without a
        // listener a voice is treated as next to it.
        private static float DistanceToListener(Vector3 source) =>
            StudioListener.ListenerCount > 0 ? StudioListener.DistanceToNearestListener(source) : 0f;

        private bool TryGetBody(PlayerKey player, out PlayerVoice body) {
            IReadOnlyList<PlayerVoice> bodies = _voiceBodiesModel.Bodies;
            for (int i = 0; i < bodies.Count; i++) {
                if (bodies[i].Key.Equals(player)) {
                    body = bodies[i];
                    return true;
                }
            }

            body = null;
            return false;
        }

        private readonly struct SpeakerValues {
            public SpeakerValues(VoiceSpeaker speaker, VoiceDistanceValues values) {
                Speaker = speaker;
                Values = values;
            }

            public VoiceSpeaker Speaker { get; }

            public VoiceDistanceValues Values { get; }
        }
    }
}
