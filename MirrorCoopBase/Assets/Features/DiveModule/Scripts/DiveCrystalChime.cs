using Features.AudioModule;

namespace Features.DiveModule {
    // The sound of crystals going in one after another, a step higher each (DiveCrystalPitchClimb). Those that come almost
    // together share one: a big rock used to play hundreds of them at once, which nobody hears apart and which took the whole
    // sound mixer, and the game waited for it.
    public sealed class DiveCrystalChime {
        private readonly DiveCrystalPitchClimb _pitch = new();
        private readonly IAudioService _audio;
        private readonly DiveAsteroidFieldConfiguration _configuration;
        private float _lastTime = float.NegativeInfinity;

        public DiveCrystalChime(IAudioService audio, DiveAsteroidFieldConfiguration configuration) {
            _audio = audio;
            _configuration = configuration;
        }

        public void Play(float time) {
            // A crystal that is not heard still counts for the climb.
            float pitch = _pitch.Next(time, _configuration.CollectPitchStepSemitones, _configuration.CollectPitchMaxSemitones,
                _configuration.CollectPitchResetSeconds);
            if (time - _lastTime < _configuration.CollectSoundGapSeconds)
                return;

            _lastTime = time;
            _audio.PlayOneShot2D(_configuration.CollectSound, pitch);
        }
    }
}
