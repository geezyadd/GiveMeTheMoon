using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The money box looks after the claw, but only along and up the machine: never how deep it is, the watcher sees it.
    public sealed class DioramaClawEyes : MonoBehaviour {
        [SerializeField] private Transform[] _pupils;
        [Tooltip("The place between the eyes, in the axes of the machine.")]
        [SerializeField] private Vector2 _middle;
        [SerializeField, Min(0f)] private float _reach = 0.2f;
        [SerializeField, Min(0.1f)] private float _fullReachMeters = 5f;
        [SerializeField, Min(0.01f)] private float _smoothSeconds = 0.12f;

        private Vector3[] _homes;
        private Vector2 _wished;
        private Vector2 _look;
        private Vector2 _lookVelocity;

        private void Awake() {
            _homes = new Vector3[_pupils.Length];
            for (int i = 0; i < _pupils.Length; i++)
                _homes[i] = _pupils[i].localPosition;
        }

        private void Update() {
            _look = Vector2.SmoothDamp(_look, _wished, ref _lookVelocity, _smoothSeconds);
            for (int i = 0; i < _pupils.Length; i++)
                _pupils[i].localPosition = _homes[i] + (Vector3)_look;
        }

        public void Look(Vector3 place) =>
            _wished = Vector2.ClampMagnitude((new Vector2(place.x, place.y) - _middle) / _fullReachMeters, 1f) * _reach;
    }
}
