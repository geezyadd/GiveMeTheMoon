using UnityEngine;

namespace Features.DiveModule.Progress {
    // The flying light itself: a round head, trails and sparks. It is as big as its flight is long, and once it has
    // arrived it thins out to nothing (a trail left to run out crumples up at its end).
    public sealed class DiveStockTrailLook : MonoBehaviour {
        [SerializeField] private TrailRenderer[] _trails;
        [SerializeField] private ParticleSystem _sparks;
        [SerializeField] private Transform _head;
        [SerializeField, Min(0.01f)] private float _thinOutSeconds = 0.4f;

        private float[] _widths;
        private Vector3 _headScale;
        private float _left = 1f;
        private bool _hasArrived;

        public void SetSize(float size) {
            _widths = new float[_trails.Length];
            for (int i = 0; i < _trails.Length; i++) {
                _widths[i] = _trails[i].widthMultiplier * size;
                _trails[i].widthMultiplier = _widths[i];
            }

            ParticleSystem.MainModule sparks = _sparks.main;
            sparks.startSizeMultiplier *= size;
            sparks.startSpeedMultiplier *= size;
            _headScale = _head.localScale * size;
            _head.localScale = _headScale;
        }

        public void Arrive() =>
            _hasArrived = true;

        private void Update() {
            if (_hasArrived == false || _left <= 0f)
                return;

            _left = Mathf.Max(0f, _left - Time.deltaTime / _thinOutSeconds);
            for (int i = 0; i < _trails.Length; i++)
                _trails[i].widthMultiplier = _widths[i] * _left;
            _head.localScale = _headScale * _left;
        }
    }
}
