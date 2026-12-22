using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // One run of the laser's hops: the bolt moves along the points at a steady speed, its trail draws the path, and it is
    // removed once the trail has faded.
    public sealed class DiveRicochetBolt : MonoBehaviour {
        [Tooltip("How fast the bolt runs from rock to rock, metres a second.")]
        [SerializeField, Min(1f)] private float _speed = 140f;
        [Tooltip("How long the bolt is kept after the last hop, seconds, for its trail to fade.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 0.5f;

        private Vector3[] _points;
        private int _next;

        public void Run(Vector3[] points) {
            _points = points;
            _next = 1;
            transform.position = points[0];
        }

        private void Update() {
            if (_points == null || _next >= _points.Length)
                return;

            float step = _speed * Time.deltaTime;
            while (step > 0f && _next < _points.Length) {
                Vector3 toNext = _points[_next] - transform.position;
                if (toNext.magnitude > step) {
                    transform.position += toNext.normalized * step;
                    return;
                }

                transform.position = _points[_next];
                step -= toNext.magnitude;
                _next++;
            }

            Destroy(gameObject, _fadeSeconds);
        }
    }
}
