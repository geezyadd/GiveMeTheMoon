using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // The black hole as a peer sees it: space caves in and the hole grows out of a point, it turns for as long as it is
    // open, then the disc is swallowed, the hole falls in on itself and the view removes itself.
    public sealed class DiveBlackHoleView : MonoBehaviour {
        private static readonly int _coreId = Shader.PropertyToID("_Core");
        private static readonly int _discId = Shader.PropertyToID("_Disc");
        private static readonly int _lensId = Shader.PropertyToID("_Lens");
        private static readonly int _flashId = Shader.PropertyToID("_Flash");
        private static readonly int _ringId = Shader.PropertyToID("_Ring");
        private static readonly int _ringLightId = Shader.PropertyToID("_RingLight");
        private static readonly int _phaseId = Shader.PropertyToID("_Phase");

        [SerializeField] private Renderer _hole;
        [Tooltip("Sparks that fall into the hole; they stop when it starts to close.")]
        [SerializeField] private ParticleSystem _infall;
        [Tooltip("The hole's light on what is round it.")]
        [SerializeField] private Light _glow;
        [Tooltip("The light's intensity with the disc fully out; the flash adds as much again.")]
        [SerializeField, Min(0f)] private float _glowIntensity = 60f;
        [Tooltip("How much faster the disc turns by the end of the closing, times.")]
        [SerializeField, Min(1f)] private float _closingSpinUp = 5f;
        [SerializeField] private DiveBlackHoleStage _opening;
        [SerializeField] private DiveBlackHoleStage _closing;

        private MaterialPropertyBlock _properties;
        private float _openSeconds;
        private float _age;

        public float ClosingSeconds => _closing.Seconds;

        // The hole pulls for openSeconds; it closes after that. Size: times the prefab's.
        public void Open(float openSeconds, float size) {
            transform.localScale *= size;
            _glow.range *= size;
            _openSeconds = openSeconds;
            _age = 0f;
            ShowAt(0f);
        }

        public DiveBlackHoleLook LookAt(float age, float openSeconds) =>
            age < openSeconds ? _opening.LookAt(age) : _closing.LookAt(age - openSeconds);

        private void Update() {
            _age += Time.deltaTime;
            if (_age >= _openSeconds + _closing.Seconds) {
                Destroy(gameObject);
                return;
            }

            if (_age >= _openSeconds && _infall.isEmitting)
                _infall.Stop(true, ParticleSystemStopBehavior.StopEmitting);

            ShowAt(_age);
        }

        private void ShowAt(float age) {
            DiveBlackHoleLook look = LookAt(age, _openSeconds);
            _properties ??= new MaterialPropertyBlock();
            _properties.SetFloat(_coreId, look.Core);
            _properties.SetFloat(_discId, look.Disc);
            _properties.SetFloat(_lensId, look.Lens);
            _properties.SetFloat(_flashId, look.Flash);
            _properties.SetFloat(_ringId, look.Ring);
            _properties.SetFloat(_ringLightId, look.RingLight);
            _properties.SetFloat(_phaseId, PhaseAt(age));
            _hole.SetPropertyBlock(_properties);
            _glow.intensity = _glowIntensity * (look.Disc + look.Flash);
        }

        // The disc's own time: it runs ahead smoothly while the hole closes.
        private float PhaseAt(float age) {
            float closing = Mathf.Max(0f, age - _openSeconds);
            return age + (_closingSpinUp - 1f) * closing * closing / (2f * _closing.Seconds);
        }
    }
}
