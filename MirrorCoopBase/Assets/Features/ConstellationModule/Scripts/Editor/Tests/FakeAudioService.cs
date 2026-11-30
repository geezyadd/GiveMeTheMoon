using Features.AudioModule;
using FMODUnity;
using UnityEngine;

namespace Features.ConstellationModule.Editor.Tests {
    public sealed class FakeAudioService : IAudioService {
        public int Plays { get; private set; }

        public void PlayOneShot(EventReference sound, Vector3 position) =>
            Plays++;

        public void PlayOneShot2D(EventReference sound) =>
            Plays++;

        public SoundInstance CreateInstance(EventReference sound) =>
            null;

        public void SetBusVolume(string busPath, float volume) { }
    }
}
