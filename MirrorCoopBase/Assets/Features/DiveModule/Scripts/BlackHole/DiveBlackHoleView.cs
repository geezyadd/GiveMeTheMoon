using UnityEngine;

namespace Features.DiveModule.BlackHole {
    // The black hole as a peer sees it: space caves in and the hole grows out of a point, it turns for as long as it is
    // open, then the disc is swallowed, the hole falls in on itself and the view removes itself.
    public sealed class DiveBlackHoleView : MonoBehaviour {
        private static readonly int _holeIndexId = Shader.PropertyToID("_HoleIndex");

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

        // What DiveBlackHoleShaderFeed tells the shader about this hole.
        public Transform Hole => _hole.transform;
        public DiveBlackHoleLook Look { get; private set; }
        public float Phase { get; private set; }
        // The wave falls into an opening hole and runs out of a closing one.
        public bool IsClosing => _age >= _openSeconds;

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

        // Its place among the open holes the shader knows.
        public void SetHoleIndex(int index) {
            _properties ??= new MaterialPropertyBlock();
            _properties.SetFloat(_holeIndexId, index);
            _hole.SetPropertyBlock(_properties);
        }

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
            Look = LookAt(age, _openSeconds);
            Phase = PhaseAt(age);
            _glow.intensity = _glowIntensity * (Look.Disc + Look.Flash);
        }

        // The disc's own time: it runs ahead smoothly while the hole closes.
        private float PhaseAt(float age) {
            float closing = Mathf.Max(0f, age - _openSeconds);
            return age + (_closingSpinUp - 1f) * closing * closing / (2f * _closing.Seconds);
        }
    }
}
