using System;
using Features.NetworkModelModule.Scripts;
using Features.VoiceModule.Speakers;
using UnityEngine;
using Zenject;

namespace Features.VoiceModule.Volume {
    // Sets each player's volume (VoiceVolumesModel, else the default) on their speaker: a new speaker gets it before its
    // event starts, a playing one when the volume changes.
    public sealed class VoiceVolumeSystem : IInitializable, IDisposable {
        private readonly VoiceVolumesModel _voiceVolumesModel;
        private readonly VoiceSpeakersModel _voiceSpeakersModel;
        private readonly VoiceConfiguration _voiceConfiguration;

        public VoiceVolumeSystem(
            VoiceVolumesModel voiceVolumesModel,
            VoiceSpeakersModel voiceSpeakersModel,
            VoiceConfiguration voiceConfiguration) {
            _voiceVolumesModel = voiceVolumesModel;
            _voiceSpeakersModel = voiceSpeakersModel;
            _voiceConfiguration = voiceConfiguration;
        }

        public void Initialize() {
            _voiceSpeakersModel.OnSpeakerAdded += OnSpeakerAdded;
            _voiceVolumesModel.OnVolumeChanged += OnVolumeChanged;
        }

        public void Dispose() {
            _voiceSpeakersModel.OnSpeakerAdded -= OnSpeakerAdded;
            _voiceVolumesModel.OnVolumeChanged -= OnVolumeChanged;
        }

        public float GetVolume(PlayerKey player) =>
            _voiceVolumesModel.TryGet(player, out float volume) ? volume : _voiceConfiguration.DefaultVolume;

        private void OnSpeakerAdded(PlayerKey player, VoiceSpeaker speaker) =>
            Apply(speaker, GetVolume(player));

        private void OnVolumeChanged(PlayerKey player, float volume) {
            if (_voiceSpeakersModel.TryGet(player, out VoiceSpeaker speaker))
                Apply(speaker, volume);
        }

        private void Apply(VoiceSpeaker speaker, float volume) {
            string parameter = _voiceConfiguration.VolumeParameter;
            if (string.IsNullOrEmpty(parameter) == false)
                speaker.SetParameter(parameter, Mathf.Clamp01(volume));
        }
    }
}
