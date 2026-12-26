using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Features.DioramaModule.Level {
    // The mouse of the player who looks into the level: takes the crate, carries it, and drops it on release.
    public sealed class DioramaHand : DioramaWatchHand {
        [SerializeField] private DioramaCrate _crate;
        [Tooltip("The crate's outline: opaque, so the toy look blurs it no more than the crate.")]
        [SerializeField] private GameObject _outline;

        private IGameCameraService _cameras;
        private IInputService _input;
        private CursorModel _cursor;
        private bool _isOn;
        private bool _isCarrying;

        [Inject]
        private void InjectDependencies(IGameCameraService cameras, IInputService input, CursorModel cursor) {
            _cameras = cameras;
            _input = input;
            _cursor = cursor;
        }

        private void Update() {
            if (_isOn == false)
                return;

            Ray ray = GetPointerRay();
            _outline.SetActive(_isCarrying || _crate.IsUnder(ray));
            if (_isCarrying)
                _crate.Carry(ray);
        }

        private void OnDisable() =>
            End();

        public override void Begin() {
            _isOn = true;
            _cursor.RequestFreeCursor();
            _input.Fire.Started += Take;
            _input.Fire.Canceled += Drop;
        }

        public override void End() {
            if (_isOn == false)
                return;

            Drop();
            _isOn = false;
            _outline.SetActive(false);
            _cursor.ReleaseFreeCursor();
            _input.Fire.Started -= Take;
            _input.Fire.Canceled -= Drop;
        }

        private void Take() {
            Ray ray = GetPointerRay();
            if (_isCarrying || _crate.IsUnder(ray) == false)
                return;

            _isCarrying = true;
            _crate.Take(ray);
        }

        private void Drop() {
            if (_isCarrying == false)
                return;

            _isCarrying = false;
            _crate.Drop();
        }

        private Ray GetPointerRay() =>
            _cameras.OutputCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
    }
}
