using System;
using FMODUnity;
using UnityEngine;

namespace Features.AudioModule {
    // Plays FMOD events on this peer. Local, never over the network: each peer plays a sound where it sees its cause.
    public interface IAudioService {
        // A fire-and-forget event at a world point (an explosion, an impact). volume: 1 is the event as made.
        public void PlayOneShot(EventReference sound, Vector3 position, float volume = 1f);

        // A fire-and-forget event with no position (UI, stingers). Its event should have no spatializer in FMOD
        // Studio: a 3D event played this way sounds from the world origin.
        // pitch: 1 is the event as made, 2 an octave higher.
        public void PlayOneShot2D(EventReference sound, float pitch = 1f);

        // A long sound its caller starts and stops itself; the caller disposes it to release the FMOD instance.
        public SoundInstance CreateInstance(EventReference sound);

        // The sample rate FMOD mixes at.
        public int MixerSampleRate { get; }

        // An event with a programmer instrument that plays live samples from the source (a voice). The caller starts
        // it and disposes it.
        public PcmSoundInstance CreatePcmInstance(EventReference sound, IPcmSource source);

        // Calls back on FMOD's mixer thread for every mixed block with its length in samples per channel. onMix must
        // not block or touch Unity objects. The caller disposes it.
        public MixerPump CreateMixerPump(Action<int> onMix);

        // The volume of an FMOD Studio bus (a group of the mixer, e.g. "bus:/All/Music"): 0 is silent, 1 is as
        // mixed. A bus the loaded banks do not have is reported once and skipped.
        public void SetBusVolume(string busPath, float volume);
    }
}
