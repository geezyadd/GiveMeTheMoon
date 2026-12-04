using Features.CameraModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;

namespace Features.TelescopeModule.Local {
    // The observer's controls: the mouse turns the telescope with the player's own look settings, the leave button (Q,
    // the Release action, as at every seat) leaves it (or, at a locked telescope, is held to give up). A window with a free cursor takes the mouse away.
    public sealed class TelescopeInput {
        private readonly IInputService _inputService;
        private readonly CursorModel _cursorModel;
        private readonly CameraLookSettingsModel _cameraLookSettingsModel;

        private Vector2 _pendingLook;
        private bool _isLeaveRequested;
        private bool _isLeaveHeld;

        // Whether the leave button is down now; only a press made while listening counts.
        public bool IsLeaveHeld =>
            _isLeaveHeld;

        public TelescopeInput(IInputService inputService, CursorModel cursorModel, CameraLookSettingsModel cameraLookSettingsModel) {
            _inputService = inputService;
            _cursorModel = cursorModel;
            _cameraLookSettingsModel = cameraLookSettingsModel;
        }

        public void Listen() {
            _pendingLook = Vector2.zero;
            _isLeaveRequested = false;
            _isLeaveHeld = false;
            _inputService.Look.VectorChangedPerformed += OnLook;
            _inputService.Release.Performed += OnLeave;
            _inputService.Release.Started += OnLeaveStarted;
            _inputService.Release.Canceled += OnLeaveCanceled;
        }

        public void StopListening() {
            _inputService.Look.VectorChangedPerformed -= OnLook;
            _inputService.Release.Performed -= OnLeave;
            _inputService.Release.Started -= OnLeaveStarted;
            _inputService.Release.Canceled -= OnLeaveCanceled;
            _isLeaveHeld = false;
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

        private void OnLeave() =>
            _isLeaveRequested = true;

        private void OnLeaveStarted() =>
            _isLeaveHeld = true;

        private void OnLeaveCanceled() =>
            _isLeaveHeld = false;
    }
}
