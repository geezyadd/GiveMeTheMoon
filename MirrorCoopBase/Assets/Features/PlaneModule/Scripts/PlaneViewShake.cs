using Features.ScreenShakeModule;
using UnityEngine;

namespace Features.PlaneModule {
    // The screen shake in the pilot's far view, whose camera has no noise of its own: the view rolls and jolts. Under the
    // common shakes there is a steady one (the boost); the stronger of the two is seen.
    public sealed class PlaneViewShake : ICameraShaker {
        private const float JoltsPerSecond = 11f;
        private const float DegreesPerAmplitude = 0.7f;
        private const float MetresPerAmplitude = 0.09f;

        private float _amplitude;
        private float _frequency;
        private float _steadyAmplitude;
        private float _steadyFrequency;
        // Counted up, so a change of the frequency does not make the view jump.
        private float _jolts;

        public float Degrees => Amplitude * DegreesPerAmplitude * Noise(0f);
        // In the view's own axes, metres.
        public Vector3 Offset => Amplitude * MetresPerAmplitude * new Vector3(Noise(10f), Noise(20f), 0f);
        private float Amplitude => Mathf.Max(_amplitude, _steadyAmplitude);

        public void Apply(float amplitude, float frequency) {
            _amplitude = amplitude;
            _frequency = frequency;
        }

        // Goes on until it is set to 0.
        public void Hold(float amplitude, float frequency) {
            _steadyAmplitude = amplitude;
            _steadyFrequency = frequency;
        }

        // Every frame.
        public void Step(float deltaTime) =>
            _jolts += JoltsPerSecond * (_steadyAmplitude > _amplitude ? _steadyFrequency : _frequency) * deltaTime;

        private float Noise(float row) =>
            Mathf.PerlinNoise(_jolts, row + 0.5f) * 2f - 1f;
    }
}
