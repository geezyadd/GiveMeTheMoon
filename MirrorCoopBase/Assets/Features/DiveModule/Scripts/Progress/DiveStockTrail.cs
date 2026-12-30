using UnityEngine;
using Zenject;

namespace Features.DiveModule.Progress {
    // The light that flies from what opened new stock (a rock, a won blueprint) to the shop, along an arc: the break and the new stock
    // read as one thing.
    public sealed class DiveStockTrail : MonoBehaviour {
        [Tooltip("A trail object (a DiveStockTrailLook) that is moved along the arc and left to fade out.")]
        [SerializeField] private GameObject _trailPrefab;
        [Tooltip("Where the light goes: the shop.")]
        [SerializeField] private Transform _target;
        [Tooltip("Over the target's foot: into the shop's window, not the ground under it, metres.")]
        [SerializeField] private Vector3 _targetOffset = new(0f, 1.8f, 0f);
        [Tooltip("How long the trail is kept after it arrived, seconds, for its tail to fade.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 1.5f;

        private DiveProgressConfiguration _configuration;
        private DiveStockTrailLook _flying;
        private Vector3 _from;
        private Vector3 _to;
        private float _arcShare;
        private float _time = -1f;

        [Inject]
        private void InjectDependencies(DiveProgressConfiguration configuration) =>
            _configuration = configuration;

        public void Fly(Vector3 from) {
            if (_flying != null)
                Destroy(_flying.gameObject);

            _from = from;
            _time = 0f;
            _to = _target.position + _targetOffset;
            float distance = Vector3.Distance(from, _to);
            _arcShare = Mathf.Max(_configuration.TrailArcShare, _configuration.TrailLeastRise / Mathf.Max(distance, 1f));
            _flying = Instantiate(_trailPrefab, from, Quaternion.identity).GetComponent<DiveStockTrailLook>();
            _flying.SetSize(Mathf.Clamp(distance / _configuration.TrailFullSizeDistance, _configuration.TrailLeastSize, 1f));
        }

        private void Update() {
            if (_flying == null || _time < 0f)
                return;

            _time += Time.deltaTime;
            float share = Mathf.Clamp01(_time / _configuration.TrailSeconds);
            _flying.transform.position = DiveStockTrailArc.PointAt(_from, _to, _arcShare, share);
            if (share < 1f)
                return;

            _flying.Arrive();
            Destroy(_flying.gameObject, _fadeSeconds);
            _flying = null;
            _time = -1f;
        }
    }
}
