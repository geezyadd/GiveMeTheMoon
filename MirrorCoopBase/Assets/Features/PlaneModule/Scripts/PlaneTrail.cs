using UnityEngine;

namespace Features.PlaneModule {
    // A thin trail in the air that comes and goes smoothly: each point keeps the strength it was left with.
    public sealed class PlaneTrail : MonoBehaviour {
        [Tooltip("Its particles are the points of one ribbon.")]
        [SerializeField] private ParticleSystem _points;
        [SerializeField, Min(0.01f)] private float _easeSeconds = 0.12f;

        private Color _full;
        private float _strength;

        private void Awake() =>
            _full = _points.main.startColor.color;

        // Every frame, 0 to 1.
        public void Show(float strength) {
            _strength = Mathf.Lerp(_strength, strength, 1f - Mathf.Exp(-Time.deltaTime / _easeSeconds));
            ParticleSystem.MainModule main = _points.main;
            main.startColor = new Color(_full.r, _full.g, _full.b, _full.a * _strength);
        }
    }
}
