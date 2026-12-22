using UnityEngine;
using Zenject;

namespace Features.DiveModule.Progress {
    // The light that flies from a rock that opened a new tier to the shop, along an arc: the break and the new stock
    // read as one thing.
    public sealed class DiveStockTrail : MonoBehaviour {
        [Tooltip("A trail object (a TrailRenderer) that is moved along the arc and left to fade out.")]
        [SerializeField] private GameObject _trailPrefab;
        [Tooltip("Where the light goes: the shop.")]
        [SerializeField] private Transform _target;
        [Tooltip("How long the trail is kept after it arrived, seconds, for its tail to fade.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 1.5f;

        private DiveProgressConfiguration _configuration;
        private Transform _flying;
        private Vector3 _from;
        private float _time = -1f;

        [Inject]
        private void InjectDependencies(DiveProgressConfiguration configuration) =>
            _configuration = configuration;

        public void Fly(Vector3 from) {
            if (_flying != null)
                Destroy(_flying.gameObject);

            _from = from;
            _time = 0f;
            _flying = Instantiate(_trailPrefab, from, Quaternion.identity).transform;
        }

        private void Update() {
            if (_flying == null || _time < 0f)
                return;

            _time += Time.deltaTime;
            float share = Mathf.Clamp01(_time / _configuration.TrailSeconds);
            _flying.position = DiveStockTrailArc.PointAt(_from, _target.position, _configuration.TrailArcShare, share);
            if (share < 1f)
                return;

            Destroy(_flying.gameObject, _fadeSeconds);
            _flying = null;
            _time = -1f;
        }
    }
}
