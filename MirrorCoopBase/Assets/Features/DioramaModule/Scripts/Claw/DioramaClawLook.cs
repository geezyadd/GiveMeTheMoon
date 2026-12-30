using System;
using Features.DioramaModule.Level;
using Mirror;
using UnityEngine;

namespace Features.DioramaModule.Claw {
    // What is seen of the claw: the fingers, the cable, the swing, and the lamp whose spot on the floor only those inside
    // the machine see, so the watcher has to ask how deep the claw is.
    public sealed class DioramaClawLook : MonoBehaviour {
        private const float REFUSE_SECONDS = 0.5f;

        [Tooltip("Swings; the fingers hang on it.")]
        [SerializeField] private Transform _head;
        [Tooltip("Each turns about its own red axis and hangs off along its blue one, an axis of the level.")]
        [SerializeField] private Transform[] _fingers;
        [SerializeField] private float _openDegrees = -19f;
        [SerializeField] private float _closedDegrees = 8f;
        [Tooltip("Closed round a toy: the fingers lie against its sides.")]
        [SerializeField] private float _toyDegrees = -12f;
        [Tooltip("Round a runner, and on the way down to one.")]
        [SerializeField] private float _runnerDegrees = -2f;
        [Tooltip("How far a finger that hangs straight reaches from the middle, and what each degree adds.")]
        [SerializeField] private float _straightReach = 1.36f;
        [SerializeField, Min(0.001f)] private float _reachPerDegree = 0.034f;
        [Tooltip("How much nearer to a wall each degree of the swing brings the fingers, metres.")]
        [SerializeField, Min(0f)] private float _reachPerSwing = 0.07f;
        [SerializeField, Min(1f)] private float _degreesPerSecond = 160f;
        [Tooltip("One metre high, from the head up.")]
        [SerializeField] private Transform _cable;
        [Tooltip("Where the cable ends, in the level's axes.")]
        [SerializeField] private float _ceiling = 14f;
        [SerializeField] private float _swingDegreesPerSpeed = 3f;
        [SerializeField, Min(0.01f)] private float _swingSeconds = 0.25f;
        [SerializeField] private Light _lamp;
        [SerializeField] private DioramaWater _level;

        private float[] _degrees;
        private Vector2 _swing;
        private Vector2 _swingVelocity;
        private float _refuseSeconds;
        private Transform _held;

        private void Awake() {
            _degrees = new float[_fingers.Length];
            Array.Fill(_degrees, _openDegrees);
            _lamp.enabled = false;
        }

        private void Update() {
            NetworkIdentity local = NetworkClient.localPlayer;
            _lamp.enabled = local != null && _level.IsInLevel(local);

            _refuseSeconds = Mathf.Max(0f, _refuseSeconds - Time.deltaTime);
            float shake = Mathf.Sin(_refuseSeconds * 40f) * 25f * _refuseSeconds / REFUSE_SECONDS;
            _head.localRotation = Quaternion.Euler(-_swing.y, shake, _swing.x);
            // The toy turns with the fingers that hold it.
            if (_held != null)
                _held.localRotation = Quaternion.Euler(0f, shake, 0f);
            for (int i = 0; i < _fingers.Length; i++)
                _fingers[i].localRotation = Quaternion.Euler(_degrees[i], _fingers[i].localEulerAngles.y, 0f);

            float length = _ceiling - _level.transform.InverseTransformPoint(_cable.position).y;
            _cable.localScale = new Vector3(1f, Mathf.Max(0.1f, length), 1f);
        }

        // Every physics step. With something in it the claw hangs still, so that it is held firmly.
        public void Step(in DioramaClawState state, Vector3 place, DioramaClawArea area, Vector2 velocity) {
            Vector2 swing = state.Load != DioramaClawState.EMPTY ? Vector2.zero : velocity * _swingDegreesPerSpeed;
            _swing = Vector2.SmoothDamp(_swing, swing, ref _swingVelocity, _swingSeconds);

            float target = GetDegrees(state);
            bool isDown = state.Phase != DioramaClawPhase.Free;
            for (int i = 0; i < _fingers.Length; i++) {
                Vector3 side = Quaternion.Euler(0f, _fingers[i].localEulerAngles.y, 0f) * Vector3.forward;
                // It opens no further than the wall lets it.
                var direction = new Vector2(side.x, side.z);
                float room = area.GetRoom(new Vector2(place.x, place.z), direction, isDown) - Vector2.Dot(_swing, direction) * _reachPerSwing;
                float widest = Mathf.Min(_closedDegrees, (_straightReach - room) / _reachPerDegree);
                _degrees[i] = Mathf.MoveTowards(_degrees[i], Mathf.Max(target, widest), _degreesPerSecond * Time.fixedDeltaTime);
            }
        }

        private float GetDegrees(in DioramaClawState state) {
            if (state.HasRunner || (state.IsNarrow && state.IsClosed == false))
                return _runnerDegrees;
            if (state.IsClosed)
                return state.HasToy ? _toyDegrees : _closedDegrees;
            return _openDegrees;
        }

        // What is seen of the held toy, or null.
        public void Hold(Transform toy) {
            if (_held == toy)
                return;

            if (_held != null)
                _held.localRotation = Quaternion.identity;
            _held = toy;
        }

        // It will not open there.
        public void Refuse() =>
            _refuseSeconds = REFUSE_SECONDS;
    }
}
