using Features.CameraModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;

namespace Features.TurretModule.Scripts {
    // The seated owner's controls of a turret: look turns it, the fire button is the trigger. Standing up is the seat's
    // leave button (Q, ShipRider), as at every seat. A window with a free cursor takes the controls away.
    public sealed class TurretOwnerInput {
        private readonly IInputService _inputService;
        private readonly CursorModel _cursorModel;

        private Vector2 _pendingLook;
        private bool _isFirePressed;
        private bool _isListening;

        public bool IsFireHeld => _isFirePressed && IsControlFree();

        public TurretOwnerInput(IInputService inputService, CursorModel cursorModel) {
            _inputService = inputService;
            _cursorModel = cursorModel;
        }

        public void Listen() {
            if (_isListening)
                return;

            _isListening = true;
            _pendingLook = Vector2.zero;
            _isFirePressed = false;
            _inputService.Look.VectorChangedPerformed += HandleLook;
            _inputService.Fire.Started += HandleFireStarted;
            _inputService.Fire.Canceled += HandleFireCanceled;
        }

        public void StopListening() {
            if (_isListening == false)
                return;

            _isListening = false;
            _isFirePressed = false;
            _inputService.Look.VectorChangedPerformed -= HandleLook;
            _inputService.Fire.Started -= HandleFireStarted;
            _inputService.Fire.Canceled -= HandleFireCanceled;
        }

        public Vector2 ConsumeLook() {
            Vector2 look = IsControlFree() ? _pendingLook : Vector2.zero;
            _pendingLook = Vector2.zero;
            return look;
        }

        private bool IsControlFree() =>
            _cursorModel.IsFreeCursorRequested == false && Cursor.lockState == CursorLockMode.Locked;

        private void HandleLook(Vector2 delta) =>
            _pendingLook += delta;

        private void HandleFireStarted() =>
            _isFirePressed = true;

        private void HandleFireCanceled() =>
            _isFirePressed = false;
    }
}
