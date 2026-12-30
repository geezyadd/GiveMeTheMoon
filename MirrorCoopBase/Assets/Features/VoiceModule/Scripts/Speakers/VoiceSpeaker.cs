using System;
using Features.AudioModule;
using Features.VoiceModule.Streams;
using UnityEngine;

namespace Features.VoiceModule.Speakers {
    // One player's voice playing on this peer: their stream through one FMOD event. Its owner disposes it.
    public sealed class VoiceSpeaker : IDisposable {
        private readonly PcmSoundInstance _sound;

        public VoiceSpeaker(VoiceStream stream, VoiceSpeakerKind kind, PcmSoundInstance sound) {
            Stream = stream;
            Kind = kind;
            _sound = sound;
        }

        public VoiceStream Stream { get; }

        public VoiceSpeakerKind Kind { get; }

        // Follows where the voice comes from, and starts the event: the first time, and again when it has ended or FMOD has stopped it.
        public void Play(Vector3 source) {
            if (Kind == VoiceSpeakerKind.Spatial)
                _sound.SetPosition(source);

            if (_sound.HasEvent && _sound.IsPlaying == false)
                _sound.Start();
        }

        public void SetParameter(string parameterName, float value) =>
            _sound.SetParameter(parameterName, value);

        public void SetVolume(float volume) =>
            _sound.SetVolume(volume);

        // 1 is unchanged; after Play, which starts the event.
        public void SetPitch(float pitch) =>
            _sound.SetVoicePitch(pitch);

        public void Dispose() =>
            _sound.Dispose();
    }
}
