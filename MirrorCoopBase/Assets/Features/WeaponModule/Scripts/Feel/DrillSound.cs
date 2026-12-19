using Features.AudioModule;
using FMODUnity;
using UnityEngine;

namespace Features.WeaponModule.Scripts.Feel {
    // The looped sound of one drill while it runs, at the drill. Its start and end fades are the FMOD event's own.
    public sealed class DrillSound {
        private readonly SoundInstance _loop;

        private bool _isRunning;

        public DrillSound(IAudioService audioService, EventReference sound) {
            _loop = audioService.CreateInstance(sound);
        }

        public void Show(bool isRunning, Vector3 position) {
            if (isRunning || _isRunning)
                _loop.SetPosition(position);
            if (isRunning == _isRunning)
                return;

            _isRunning = isRunning;
            if (isRunning)
                _loop.Start();
            else
                _loop.Stop();
        }

        public void Dispose() =>
            _loop.Dispose();
    }
}
