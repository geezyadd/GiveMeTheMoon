using UnityEngine;

namespace Features.PlaneModule {
    // The glass over the cabin of a plane that has one: it swings up on its hinge and back down, on every peer by itself.
    public sealed class PlaneCanopy : MonoBehaviour {
        [Tooltip("The hinge: it turns around its own X.")]
        [SerializeField] private Transform _hinge;
        [SerializeField, Range(0f, 120f)] private float _openDegrees = 85f;
        [Tooltip("For the player who is on the way in, seconds.")]
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.5f;
        [Tooltip("Under the pilot who climbs out: they get up at once, seconds.")]
        [SerializeField, Min(0.01f)] private float _throwOpenSeconds = 0.2f;
        [SerializeField, Min(0.01f)] private float _closeSeconds = 0.45f;

        private Quaternion _closed;
        private float _share;
        private float _wanted;
        private float _seconds = 1f;

        // 0: closed, 1: all the way open.
        public float OpenShare => _share;

        private void Awake() =>
            _closed = _hinge.localRotation;

        private void Update() {
            if (Mathf.Approximately(_share, _wanted) == false)
                Step(Time.deltaTime);
        }

        public void Open() =>
            Turn(1f, _openSeconds);

        public void ThrowOpen() =>
            Turn(1f, _throwOpenSeconds);

        public void Close() =>
            Turn(0f, _closeSeconds);

        public void Step(float deltaTime) {
            _share = Mathf.MoveTowards(_share, _wanted, deltaTime / _seconds);
            _hinge.localRotation = _closed * Quaternion.Euler(_openDegrees * Mathf.SmoothStep(0f, 1f, _share), 0f, 0f);
        }

        private void Turn(float share, float seconds) {
            _wanted = share;
            _seconds = seconds;
        }
    }
}
