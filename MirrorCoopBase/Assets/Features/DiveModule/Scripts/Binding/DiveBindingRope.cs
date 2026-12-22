using UnityEngine;

namespace Features.DiveModule.Binding {
    // One rope of the binding bomb: a line that shoots from the centre to a gripped rock, follows the rock as it is
    // jerked in and is removed when the rocks have slammed.
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DiveBindingRope : MonoBehaviour {
        [SerializeField] private LineRenderer _line;

        private Vector3 _center;
        private Transform _rock;
        private float _seconds;
        private float _age;
        private float _reachSeconds;

        public void Hold(Vector3 center, Transform rock, float reachSeconds, float seconds) {
            _center = center;
            _rock = rock;
            _reachSeconds = reachSeconds;
            _seconds = seconds;
            Draw();
        }

        private void Update() {
            _age += Time.deltaTime;
            if (_rock == null || _age >= _seconds) {
                Destroy(gameObject);
                return;
            }

            Draw();
        }

        private void Draw() {
            _line.SetPosition(0, _center);
            float reached = _reachSeconds > 0f ? Mathf.Clamp01(_age / _reachSeconds) : 1f;
            _line.SetPosition(1, Vector3.Lerp(_center, _rock.position, reached));
        }
    }
}
