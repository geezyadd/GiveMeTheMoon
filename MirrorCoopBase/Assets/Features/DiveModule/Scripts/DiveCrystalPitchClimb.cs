using UnityEngine;

namespace Features.DiveModule {
    // The pitch of the collect sound: every crystal soon after the last one sounds a step higher, up to a limit; after
    // a pause the next one starts from the sound's own pitch again.
    public sealed class DiveCrystalPitchClimb {
        private const float SEMITONES_PER_OCTAVE = 12f;

        private int _streak;
        private float _lastTime = float.NegativeInfinity;

        // The pitch of the crystal collected now, as a multiplier (1 is the sound's own, 2 an octave higher).
        public float Next(float time, float stepSemitones, float maxSemitones, float resetSeconds) {
            _streak = time - _lastTime > resetSeconds ? 0 : _streak + 1;
            _lastTime = time;
            return Mathf.Pow(2f, Mathf.Min(_streak * stepSemitones, maxSemitones) / SEMITONES_PER_OCTAVE);
        }
    }
}
