using System;
using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using Features.MvpModule;
using UnityEngine;
using Zenject;

namespace Features.CameraModule.Scripts {
    // The free camera for filming (local, nothing is networked). While the debug window's toggle is on and a local player exists, the
    // output camera flies on its own: WASD along the view, E up, Q down, Shift faster, the wheel changes the speed, the
    // mouse turns it; movement and turning are smoothed. The player's controls are blocked, the mouse does not turn the
    // player's view and the HUD is hidden. GameCameraService puts the output camera on the model's pose each frame.
    public sealed class FreeCameraSystem : IInitializable, IDisposable, ITickable {
        private const float SCROLL_DEAD_ZONE = 0.01f;

        private readonly IInputService _input;
        private readonly IGameCameraService _gameCameraService;
        private readonly GameCameraModel _gameCameraModel;
        private readonly FreeCameraModel _freeCameraModel;
        private readonly CameraCatalog _catalog;
        private readonly CameraLookSettingsModel _lookSettingsModel;
        private readonly CameraLookLockModel _lookLockModel;
        private readonly PlayerControlBlockModel _controlBlockModel;
        private readonly HudVisibilityModel _hudVisibilityModel;

        private Vector2 _move;
        private Vector2 _pendingLook;
        private bool _up;
        private bool _down;
        private bool _boost;
        private float _speed;
        private float _targetYaw;
        private float _targetPitch;
        private float _yaw;
        private float _pitch;
        private Vector3 _velocity;

        public FreeCameraSystem(
            IInputService input,
            IGameCameraService gameCameraService,
            GameCameraModel gameCameraModel,
            FreeCameraModel freeCameraModel,
            CameraCatalog catalog,
            CameraLookSettingsModel lookSettingsModel,
            CameraLookLockModel lookLockModel,
            PlayerControlBlockModel controlBlockModel,
            HudVisibilityModel hudVisibilityModel) {
            _input = input;
            _gameCameraService = gameCameraService;
            _gameCameraModel = gameCameraModel;
            _freeCameraModel = freeCameraModel;
            _catalog = catalog;
            _lookSettingsModel = lookSettingsModel;
            _lookLockModel = lookLockModel;
            _controlBlockModel = controlBlockModel;
            _hudVisibilityModel = hudVisibilityModel;
        }

        public void Initialize() {
            _speed = _catalog.FreeCameraSpeed;
            _input.Movement.VectorChangedPerformed += OnMove;
            _input.Movement.VectorChangedCanceled += OnMove;
            _input.Look.VectorChangedPerformed += OnLook;
            _input.Grab.Started += OnUpStarted;
            _input.Grab.Canceled += OnUpCanceled;
            _input.Release.Started += OnDownStarted;
            _input.Release.Canceled += OnDownCanceled;
            _input.Sprint.Started += OnBoostStarted;
            _input.Sprint.Canceled += OnBoostCanceled;
            _input.SelectSlotScroll.VectorChangedPerformed += OnScroll;
        }

        public void Dispose() {
            _input.Movement.VectorChangedPerformed -= OnMove;
            _input.Movement.VectorChangedCanceled -= OnMove;
            _input.Look.VectorChangedPerformed -= OnLook;
            _input.Grab.Started -= OnUpStarted;
            _input.Grab.Canceled -= OnUpCanceled;
            _input.Release.Started -= OnDownStarted;
            _input.Release.Canceled -= OnDownCanceled;
            _input.Sprint.Started -= OnBoostStarted;
            _input.Sprint.Canceled -= OnBoostCanceled;
            _input.SelectSlotScroll.VectorChangedPerformed -= OnScroll;
            End();
        }

        public void Tick() {
            bool shouldFly = _freeCameraModel.IsEnabled && _gameCameraModel.Follow != null;
            if (shouldFly && _freeCameraModel.IsActive == false)
                Begin();
            else if (shouldFly == false && _freeCameraModel.IsActive)
                End();

            if (_freeCameraModel.IsActive == false) {
                _pendingLook = Vector2.zero;
                return;
            }

            float deltaTime = Time.unscaledDeltaTime;
            bool hasControl = Cursor.lockState == CursorLockMode.Locked;
            Turn(hasControl ? _pendingLook : Vector2.zero, deltaTime);
            _pendingLook = Vector2.zero;
            Move(hasControl, deltaTime);
        }

        // Starts where the player's camera looks now, so the cut is invisible.
        private void Begin() {
            Transform output = _gameCameraService.OutputCamera != null
                ? _gameCameraService.OutputCamera.transform
                : null;
            Vector3 position = output != null ? output.position : _gameCameraModel.Follow.position;
            Vector3 euler = output != null ? output.rotation.eulerAngles : Vector3.zero;
            _targetPitch = _pitch = Mathf.DeltaAngle(0f, euler.x);
            _targetYaw = _yaw = euler.y;
            _velocity = Vector3.zero;

            _freeCameraModel.Position = position;
            _freeCameraModel.Rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            _freeCameraModel.IsActive = true;
            _controlBlockModel.Request(this);
            _lookLockModel.Request(this);
            _hudVisibilityModel.SetHidden(this, true);
        }

        private void End() {
            if (_freeCameraModel.IsActive == false)
                return;

            _freeCameraModel.IsActive = false;
            _velocity = Vector3.zero;
            _controlBlockModel.Release(this);
            _lookLockModel.Release(this);
            _hudVisibilityModel.SetHidden(this, false);
        }

        private void Turn(Vector2 look, float deltaTime) {
            float sensitivity = _lookSettingsModel.LookSensitivity;
            float invert = _lookSettingsModel.InvertY ? 1f : -1f;
            float pitchLimit = _catalog.FreeCameraPitchLimit;
            _targetYaw += look.x * sensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch + look.y * sensitivity * invert, -pitchLimit, pitchLimit);

            float blend = Sharpness(_catalog.FreeCameraTurnSharpness, deltaTime);
            _yaw = Mathf.Lerp(_yaw, _targetYaw, blend);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, blend);
            _freeCameraModel.Rotation = Quaternion.Euler(_pitch, _yaw, 0f);
        }

        private void Move(bool hasControl, float deltaTime) {
            Vector3 wanted = Vector3.zero;
            if (hasControl) {
                float vertical = (_up ? 1f : 0f) - (_down ? 1f : 0f);
                Vector3 direction = _freeCameraModel.Rotation * new Vector3(_move.x, 0f, _move.y) + Vector3.up * vertical;
                float boost = _boost ? _catalog.FreeCameraBoost : 1f;
                wanted = Vector3.ClampMagnitude(direction, 1f) * (_speed * boost);
            }

            _velocity = Vector3.Lerp(_velocity, wanted, Sharpness(_catalog.FreeCameraMoveSharpness, deltaTime));
            _freeCameraModel.Position += _velocity * deltaTime;
        }

        private static float Sharpness(float sharpness, float deltaTime) =>
            1f - Mathf.Exp(-sharpness * deltaTime);

        private void OnMove(Vector2 value) =>
            _move = value;

        private void OnLook(Vector2 value) {
            if (_freeCameraModel.IsActive)
                _pendingLook += value;
        }

        private void OnScroll(Vector2 value) {
            if (_freeCameraModel.IsActive == false || Mathf.Abs(value.y) < SCROLL_DEAD_ZONE)
                return;

            float step = value.y > 0f ? _catalog.FreeCameraScrollStep : 1f / _catalog.FreeCameraScrollStep;
            _speed = Mathf.Clamp(_speed * step, _catalog.FreeCameraMinSpeed, _catalog.FreeCameraMaxSpeed);
        }

        private void OnUpStarted() => _up = true;
        private void OnUpCanceled() => _up = false;
        private void OnDownStarted() => _down = true;
        private void OnDownCanceled() => _down = false;
        private void OnBoostStarted() => _boost = true;
        private void OnBoostCanceled() => _boost = false;
    }
}
