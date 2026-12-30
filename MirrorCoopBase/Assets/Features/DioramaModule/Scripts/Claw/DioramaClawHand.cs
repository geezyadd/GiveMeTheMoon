using Features.DioramaModule.Level;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Features.DioramaModule.Claw {
    // The controls of the player who looks into the toy machine: the move keys drive the claw, a click lets it down or opens it.
    public sealed class DioramaClawHand : DioramaWatchHand {
        // Repeated while a key is held: the server stops the claw of a watcher it no longer hears.
        private const float SEND_SECONDS = 0.1f;

        [SerializeField] private DioramaClaw _claw;
        [Tooltip("Shown only to who looks: the marks over the runners.")]
        [SerializeField] private GameObject _signs;

        private IInputService _input;
        private Vector2 _direction;
        private float _nextSendTime;
        private bool _isOn;

        [Inject]
        private void InjectDependencies(IInputService input) =>
            _input = input;

        private void Awake() =>
            _signs.SetActive(false);

        private void Update() {
            if (_isOn == false || _direction == Vector2.zero || Time.unscaledTime < _nextSendTime)
                return;

            Send(_direction);
        }

        private void OnDisable() =>
            End();

        public override void Begin() {
            _isOn = true;
            _signs.SetActive(true);
            _input.Movement.VectorChangedPerformed += Send;
            _input.Movement.VectorChangedCanceled += Send;
            _input.Fire.Started += _claw.Press;
        }

        public override void End() {
            if (_isOn == false)
                return;

            _isOn = false;
            _signs.SetActive(false);
            _input.Movement.VectorChangedPerformed -= Send;
            _input.Movement.VectorChangedCanceled -= Send;
            _input.Fire.Started -= _claw.Press;
            if (_direction != Vector2.zero && Mirror.NetworkClient.active)
                Send(Vector2.zero);
            _direction = Vector2.zero;
        }

        private void Send(Vector2 direction) {
            _direction = direction;
            _nextSendTime = Time.unscaledTime + SEND_SECONDS;
            _claw.Drive(direction);
        }
    }
}
