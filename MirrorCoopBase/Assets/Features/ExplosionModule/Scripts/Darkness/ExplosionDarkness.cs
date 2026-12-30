using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Features.ExplosionModule.Darkness {
    // The sky and the whole view going dark round a huge explosion, as if an eye shut itself against it: white for a
    // moment, then dark and tinted, lit by the blast alone, then back. A global volume of its own over the scene's, so the
    // scene's sky and light are never touched; only its fog is thinned for the time (ExplosionFogThinner). Switches itself
    // off when it is over.
    public sealed class ExplosionDarkness : MonoBehaviour {
        [Tooltip("The global volume with the look of the dark; its profile's exposure is the darkest.")]
        [SerializeField] private Volume _volume;
        [Tooltip("The blast's own light; its intensity here is the one right at the blast.")]
        [SerializeField] private Light _light;
        [Tooltip("The white and the dark start this long after the blast, seconds: the impact frame is seen first.")]
        [SerializeField, Min(0f)] private float _delaySeconds = 0.25f;
        [Tooltip("How long it stays dark after the blast, seconds.")]
        [SerializeField, Min(0f)] private float _holdSeconds = 1.1f;
        [Tooltip("How long the view takes to come back after that, seconds.")]
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 3f;
        [Tooltip("How long the first white moment lasts, seconds.")]
        [SerializeField, Min(0.01f)] private float _whiteSeconds = 0.18f;
        [Tooltip("The exposure of that white moment.")]
        [SerializeField] private float _whiteExposure = 0.9f;
        [Tooltip("The scene's fog is thinned to this share of its density at the blast, so a far one is seen; 1: untouched.")]
        [SerializeField, Range(0f, 1f)] private float _fogShare = 0.2f;

        private readonly ExplosionFogThinner _fog = new();

        private ColorAdjustments _colors;
        private float _darkExposure;
        private float _lightIntensity;
        private float _lightShare = 1f;
        private float _startWeight;
        private float _seconds;

        private void Awake() {
            _lightIntensity = _light.intensity;
            // "profile" makes this volume's own copy: the asset is not written to.
            if (_volume.profile.TryGet(out _colors))
                _darkExposure = _colors.postExposure.value;
        }

        // lightShare: how bright the blast's light is against the prefab's. A blast while it is still dark keeps the dark
        // until its own white moment: a row of blasts does not strobe.
        public void Play(Vector3 center, float lightShare) {
            _startWeight = gameObject.activeSelf ? _volume.weight : 0f;
            _lightShare = lightShare;
            transform.position = center;
            gameObject.SetActive(true);
            _seconds = 0f;
            _fog.Begin();
            Apply();
        }

        private void Update() {
            _seconds += Time.deltaTime;
            if (_seconds >= _delaySeconds + _holdSeconds + _fadeSeconds) {
                gameObject.SetActive(false);
                return;
            }

            Apply();
        }

        private void OnDisable() =>
            _fog.End();

        private void Apply() {
            float darkSeconds = _seconds - _delaySeconds;
            float weight = ExplosionDarknessRule.Weight(darkSeconds, _holdSeconds, _fadeSeconds);
            _volume.weight = darkSeconds < 0f ? _startWeight : weight;
            _fog.Thin(weight, _fogShare);
            _light.intensity = _lightIntensity * _lightShare
                * ExplosionDarknessRule.Light(_seconds, _delaySeconds + _holdSeconds, _fadeSeconds);
            if (_colors != null)
                _colors.postExposure.value = Mathf.Lerp(_darkExposure, _whiteExposure,
                    darkSeconds < 0f ? 0f : ExplosionDarknessRule.White(darkSeconds, _whiteSeconds));
        }
    }
}
