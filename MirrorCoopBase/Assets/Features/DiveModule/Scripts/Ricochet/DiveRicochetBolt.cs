using Features.VfxModule;
using UnityEngine;

namespace Features.DiveModule.Ricochet {
    // One run of the laser's hops: the bolt moves along the points at a steady speed, its trail draws the path, and it is
    // removed once the trail has faded. The points are the burned one, then by turns where the light leaves a rock and
    // where it strikes the next: it bursts at each of them, away from the rock.
    public sealed class DiveRicochetBolt : MonoBehaviour {
        [Tooltip("How fast the bolt runs from rock to rock, metres a second.")]
        [SerializeField, Min(1f)] private float _speed = 140f;
        [Tooltip("How long the bolt is kept after the last hop, seconds, for its trail to fade.")]
        [SerializeField, Min(0f)] private float _fadeSeconds = 0.5f;

        [Tooltip("The burst on a rock's surface, its up away from the rock. None: no burst.")]
        [SerializeField] private VfxDefinition _burst;
        [Tooltip("The burst's size where the light strikes a rock.")]
        [SerializeField, Min(0f)] private float _strikeScale = 1f;
        [Tooltip("The burst's size where the light leaves a rock.")]
        [SerializeField, Min(0f)] private float _leaveScale = 0.6f;

        private IVfxService _vfx;
        private Vector3[] _points;
        private int _next;

        public void Run(Vector3[] points, IVfxService vfx) {
            _vfx = vfx;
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
                Burst(_next);
                _next++;
            }

            Destroy(gameObject, _fadeSeconds);
        }

        private void Burst(int index) {
            if (_burst == null)
                return;

            bool isLeaving = index % 2 == 1;
            Vector3 away = isLeaving ? _points[index + 1] - _points[index] : _points[index - 1] - _points[index];
            _vfx.Play(_burst, _points[index], Quaternion.FromToRotation(Vector3.up, away), isLeaving ? _leaveScale : _strikeScale);
        }
    }
}
