using System;
using Features.AudioModule;
using FMODUnity;
using UnityEngine;

namespace Features.ConstellationModule.Editor.Tests {
    public sealed class FakeAudioService : IAudioService {
        public int Plays { get; private set; }

        public int MixerSampleRate => 0;

        public void PlayOneShot(EventReference sound, Vector3 position, float volume = 1f) =>
            Plays++;

        public void PlayOneShot2D(EventReference sound, float pitch = 1f) =>
            Plays++;

        public SoundInstance CreateInstance(EventReference sound) =>
            null;

        public PcmSoundInstance CreatePcmInstance(EventReference sound, IPcmSource source) =>
            null;

        public MixerPump CreateMixerPump(Action<int> onMix) =>
            null;

        public void SetBusVolume(string busPath, float volume) { }
    }
}
