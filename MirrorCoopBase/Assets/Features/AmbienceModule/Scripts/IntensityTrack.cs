using System;
using Features.AudioModule;
using UnityEngine;

namespace Features.AmbienceModule {
    // One FMOD event or snapshot and its "Intensity", which moves smoothly and never jumps while it runs. It starts at 0.
    public sealed class IntensityTrack : IDisposable {
        private readonly SoundInstance _sound;

        public float Intensity { get; private set; }
        public bool IsStarted { get; private set; }

        public IntensityTrack(SoundInstance sound) =>
            _sound = sound;

        // From the beginning, at intensity 0; nothing when it is already started.
        public void Start() {
            if (IsStarted)
                return;

            IsStarted = true;
            SetIntensity(0f);
            _sound.Start();
        }

        public void Stop(bool fadeOut = true) {
            if (IsStarted == false)
                return;

            IsStarted = false;
            _sound.Stop(fadeOut);
        }

        // Moves the intensity toward the target by at most this much.
        public void MoveIntensity(float target, float maxDelta) {
            if (IsStarted && Intensity != target)
                SetIntensity(Mathf.MoveTowards(Intensity, target, maxDelta));
        }

        public void Dispose() =>
            _sound.Dispose();

        private void SetIntensity(float intensity) {
            Intensity = intensity;
            _sound.SetIntensity(intensity);
        }
    }
}
