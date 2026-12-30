using Features.AudioModule;
using FMODUnity;
using UnityEngine;

namespace Features.DiveModule {
    // The looped sound of one rock that glows, at the rock, as loud as it is told: the volume its owner gives
    // follows the glow and the rock's size. Off when the rock does not glow or is gone.
    public sealed class DiveRockShineSound {
        private readonly IAudioService _audioService;
        private readonly EventReference _sound;

        private SoundInstance _loop;
        private float _target;
        private float _volume;

        public DiveRockShineSound(IAudioService audioService, EventReference sound) {
            _audioService = audioService;
            _sound = sound;
        }

        // It sounds or is about to: it needs Advance.
        public bool IsPlaying => _target > 0f || _volume > 0f;

        // The volume to go to, 0 to 1; 0 ends the sound.
        public void Show(float volume) =>
            _target = volume;

        // Every frame: the volume goes to the one shown by at most maxStep, so a hit never pops it up.
        public void Advance(Vector3 position, float maxStep) {
            if (_target <= 0f) {
                Silence();
                return;
            }

            bool isStarting = _volume <= 0f;
            // Made by the first glow: most rocks of the field are never touched.
            _loop ??= _audioService.CreateInstance(_sound);
            _volume = Mathf.MoveTowards(_volume, _target, maxStep);
            _loop.SetPosition(position);
            _loop.SetVolume(_volume);
            if (isStarting && _volume > 0f)
                _loop.Start();
        }

        public void Dispose() {
            _target = 0f;
            _volume = 0f;
            _loop?.Dispose();
            _loop = null;
        }

        private void Silence() {
            if (_volume <= 0f)
                return;

            _volume = 0f;
            _loop.Stop();
        }
    }
}
