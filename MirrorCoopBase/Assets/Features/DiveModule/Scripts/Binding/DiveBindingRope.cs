using UnityEngine;

namespace Features.DiveModule.Binding {
    // One rope of the binding bomb: a line from the centre to a gripped rock that follows the rock as it is dragged in,
    // thins out at the end and is removed.
    [RequireComponent(typeof(LineRenderer))]
    public sealed class DiveBindingRope : MonoBehaviour {
        [SerializeField] private LineRenderer _line;

        private Vector3 _center;
        private Transform _rock;
        private float _seconds;
        private float _age;
        private float _width;

        public void Hold(Vector3 center, Transform rock, float seconds) {
            _center = center;
            _rock = rock;
            _seconds = seconds;
            _width = _line.widthMultiplier;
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
            _line.SetPosition(1, _rock.position);
            _line.widthMultiplier = _width * (1f - _age / Mathf.Max(_seconds, 0.01f));
        }
    }
}
