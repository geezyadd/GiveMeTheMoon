using System;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using Features.AudioModule;
using Features.NetworkModelModule.Scripts;
using Features.PlayerLifeModule.Scripts;
using Features.PlayerLifeModule.Scripts.Generated;
using Features.VoiceModule.Network;
using Features.VoiceModule.Passages;
using Features.VoiceModule.Streams;
using Zenject;
using PlayerLifeState = Features.PlayerLifeModule.Scripts.PlayerLifeState;

namespace Features.VoiceModule.Speakers {
    // Gives every other player the speaker their voice needs now: the 3D or the 2D event, or none. A player whose life
    // state (or the local player's) changes or whose stream is replaced gets a new speaker.
    public sealed class VoiceSpeakerSystem : IInitializable, IDisposable, ILateTickable {
        private readonly VoiceBodiesModel _voiceBodiesModel;
        private readonly VoiceSpeakersModel _voiceSpeakersModel;
        private readonly IVoiceStreamService _voiceStreamService;
        private readonly IPlayerLifeQuery _playerLifeQuery;
        private readonly IReadOnlyPlayerLifeRegistry _playerLifeRegistry;
        private readonly IAudioService _audioService;
        private readonly VoiceConfiguration _voiceConfiguration;
        private readonly VoiceSourceService _voiceSourceService;

        public VoiceSpeakerSystem(
            VoiceBodiesModel voiceBodiesModel,
            VoiceSpeakersModel voiceSpeakersModel,
            IVoiceStreamService voiceStreamService,
            IPlayerLifeQuery playerLifeQuery,
            IReadOnlyPlayerLifeRegistry playerLifeRegistry,
            IAudioService audioService,
            VoiceConfiguration voiceConfiguration,
            VoiceSourceService voiceSourceService) {
            _voiceSourceService = voiceSourceService;
            _voiceBodiesModel = voiceBodiesModel;
            _voiceSpeakersModel = voiceSpeakersModel;
            _voiceStreamService = voiceStreamService;
            _playerLifeQuery = playerLifeQuery;
            _playerLifeRegistry = playerLifeRegistry;
            _audioService = audioService;
            _voiceConfiguration = voiceConfiguration;
        }

        public void Initialize() =>
            _voiceBodiesModel.OnBodyRemoved += OnBodyRemoved;

        public void Dispose() {
            _voiceBodiesModel.OnBodyRemoved -= OnBodyRemoved;
            foreach (PlayerKey player in _voiceSpeakersModel.Speakers.Keys.ToList())
                RemoveSpeaker(player);
        }

        // Late, after the bodies have moved this frame.
        public void LateTick() {
            IReadOnlyList<PlayerVoice> bodies = _voiceBodiesModel.Bodies;
            for (int i = 0; i < bodies.Count; i++)
                UpdateSpeaker(bodies[i]);
        }

        private void UpdateSpeaker(PlayerVoice body) {
            PlayerKey player = body.Key;
            VoiceSpeakerKind kind = VoiceLifeRule.GetSpeakerKind(_playerLifeQuery.LocalState, ReadLifeState(player));
            if (_voiceStreamService.TryGetStream(player, out VoiceStream stream) == false)
                kind = VoiceSpeakerKind.None;

            if (_voiceSpeakersModel.TryGet(player, out VoiceSpeaker speaker)
                && (speaker.Kind != kind || speaker.Stream != stream)) {
                RemoveSpeaker(player);
                speaker = null;
            }

            if (speaker == null && kind != VoiceSpeakerKind.None) {
                speaker = CreateSpeaker(stream, kind);
                _voiceSpeakersModel.Add(player, speaker);
            }

            if (speaker == null)
                return;

            VoiceSource source = _voiceSourceService.Locate(body);
            speaker.Play(source.Position);
            speaker.SetPitch(_voiceConfiguration.PassagePitch.Of(source.Size));
        }

        private VoiceSpeaker CreateSpeaker(VoiceStream stream, VoiceSpeakerKind kind) {
            EventReference sound = kind == VoiceSpeakerKind.Spatial
                ? _voiceConfiguration.SpatialVoice
                : _voiceConfiguration.FlatVoice;

            VoiceStreamReader reader = stream.CreateReader(_voiceConfiguration.SpeakerDelaySeconds);
            return new VoiceSpeaker(stream, kind, _audioService.CreatePcmInstance(sound, reader));
        }

        private PlayerLifeState ReadLifeState(PlayerKey player) =>
            _playerLifeRegistry.TryGet(player, out IReadOnlyPlayerLifeModel life) ? life.LifeState : PlayerLifeState.Alive;

        private void RemoveSpeaker(PlayerKey player) {
            if (_voiceSpeakersModel.TryGet(player, out VoiceSpeaker speaker) == false)
                return;

            _voiceSpeakersModel.Remove(player);
            speaker.Dispose();
        }

        private void OnBodyRemoved(PlayerVoice body) =>
            RemoveSpeaker(body.Key);
    }
}
