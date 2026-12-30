using UnityEngine;

namespace Features.DioramaModule.Claw {
    // The controls on the front of the machine: the stick leans the way the claw goes, the button goes in when it is let
    // down or opened.
    public sealed class DioramaClawPanel : MonoBehaviour {
        private const float PRESS_SECONDS = 0.22f;

        [Tooltip("Stands out toward the watcher, along its own blue axis backwards.")]
        [SerializeField] private Transform _stick;
        [SerializeField] private Transform _button;
        [SerializeField] private float _leanPerSpeed = 0.2f;
        [SerializeField, Min(0.01f)] private float _leanSeconds = 0.07f;
        [SerializeField, Min(0f)] private float _pressDepth = 0.28f;

        private Vector2 _wished;
        private Vector2 _lean;
        private Vector2 _leanVelocity;
        private float _pressTime = float.NegativeInfinity;
        private DioramaClawState _last;

        private void Update() {
            _lean = Vector2.SmoothDamp(_lean, _wished, ref _leanVelocity, _leanSeconds);
            _stick.localRotation = Quaternion.FromToRotation(Vector3.back, new Vector3(_lean.x, _lean.y, -1f));
            float pressed = 1f - Mathf.Clamp01((Time.time - _pressTime) / PRESS_SECONDS);
            _button.localPosition = Vector3.forward * (Mathf.Sin(pressed * Mathf.PI) * _pressDepth);
        }

        public void Step(in DioramaClawState state, Vector2 velocity) {
            bool isLetDown = state.Phase == DioramaClawPhase.Lowering && _last.Phase == DioramaClawPhase.Free;
            bool isOpened = state.IsClosed == false && _last.IsClosed && _last.Phase == DioramaClawPhase.Free;
            if (isLetDown || isOpened)
                _pressTime = Time.time;
            _last = state;
            _wished = velocity * _leanPerSpeed;
        }
    }
}
