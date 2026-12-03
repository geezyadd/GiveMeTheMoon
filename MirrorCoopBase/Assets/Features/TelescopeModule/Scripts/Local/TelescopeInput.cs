using Features.CameraModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;

namespace Features.TelescopeModule.Local {
    // The observer's controls: the mouse turns the telescope with the player's own look settings, the interact button
    // leaves it (or, at a locked telescope, is held to give up). A window with a free cursor takes the mouse away.
    public sealed class TelescopeInput {
        private readonly IInputService _inputService;
        private readonly CursorModel _cursorModel;
        private readonly CameraLookSettingsModel _cameraLookSettingsModel;

        private Vector2 _pendingLook;
        private bool _isLeaveRequested;
        private bool _isInteractHeld;

        // Whether the interact button is down now; only a press made while listening counts.
        public bool IsInteractHeld =>
            _isInteractHeld;

        public TelescopeInput(IInputService inputService, CursorModel cursorModel, CameraLookSettingsModel cameraLookSettingsModel) {
            _inputService = inputService;
            _cursorModel = cursorModel;
            _cameraLookSettingsModel = cameraLookSettingsModel;
        }

        public void Listen() {
            _pendingLook = Vector2.zero;
            _isLeaveRequested = false;
            _isInteractHeld = false;
            _inputService.Look.VectorChangedPerformed += OnLook;
            _inputService.Grab.Performed += OnInteract;
            _inputService.Grab.Started += OnInteractStarted;
            _inputService.Grab.Canceled += OnInteractCanceled;
        }

        public void StopListening() {
            _inputService.Look.VectorChangedPerformed -= OnLook;
            _inputService.Grab.Performed -= OnInteract;
            _inputService.Grab.Started -= OnInteractStarted;
            _inputService.Grab.Canceled -= OnInteractCanceled;
            _isInteractHeld = false;
        }

        // The turn since the last call: yaw (x) and pitch up (y), degrees.
        public Vector2 ConsumeLookDegrees() {
            Vector2 look = IsMouseFree() ? _pendingLook : Vector2.zero;
            _pendingLook = Vector2.zero;
            float pitchSign = _cameraLookSettingsModel.InvertY ? -1f : 1f;
            return new Vector2(look.x, look.y * pitchSign) * _cameraLookSettingsModel.LookSensitivity;
        }

        public bool ConsumeLeaveRequest() {
            bool isRequested = _isLeaveRequested;
            _isLeaveRequested = false;
            return isRequested;
        }

        private bool IsMouseFree() =>
            _cursorModel.IsFreeCursorRequested == false && Cursor.lockState == CursorLockMode.Locked;

        private void OnLook(Vector2 delta) =>
            _pendingLook += delta;

        private void OnInteract() =>
            _isLeaveRequested = true;

        private void OnInteractStarted() =>
            _isInteractHeld = true;

        private void OnInteractCanceled() =>
            _isInteractHeld = false;
    }
}
