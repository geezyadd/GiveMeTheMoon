using Features.AudioModule;
using FMODUnity;

namespace Features.OxygenModule.Scripts {
    // The local player's heartbeat as the air runs out: a looped 2D sound nobody else hears, louder the less air is left.
    public sealed class AirLossHeart {
        private readonly IAudioService _audioService;
        private readonly EventReference _sound;

        private SoundInstance _loop;
        private bool _isPlaying;

        public AirLossHeart(IAudioService audioService, EventReference sound) {
            _audioService = audioService;
            _sound = sound;
        }

        // 0 to 1; 0 ends the sound.
        public void Show(float volume) {
            if (volume <= 0f) {
                Silence();
                return;
            }

            _loop ??= _audioService.CreateInstance(_sound);
            _loop.SetVolume(volume);
            if (_isPlaying)
                return;

            _isPlaying = true;
            _loop.Start();
        }

        public void Dispose() {
            _isPlaying = false;
            _loop?.Dispose();
            _loop = null;
        }

        private void Silence() {
            if (_isPlaying == false)
                return;

            _isPlaying = false;
            _loop.Stop();
        }
    }
}
