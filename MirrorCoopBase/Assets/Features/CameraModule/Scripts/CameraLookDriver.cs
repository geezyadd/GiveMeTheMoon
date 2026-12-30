using System;
using Features.CameraModule.Scripts.Models;
using Features.GameCoreModule.Contracts;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Features.CameraModule.Scripts {
    public sealed class CameraLookDriver : ITickable, IInitializable, IDisposable, IGameplaySession {
        private readonly IInputService _input;
        private readonly GameCameraModel _model;
        private readonly CameraCatalog _catalog;
        private readonly CursorModel _cursorModel;
        private readonly CameraLookLockModel _cameraLookLockModel;
        private readonly CameraCarryTurnModel _cameraCarryTurnModel;
        private readonly CameraLookSettingsModel _lookSettingsModel;
        private readonly CameraTiltModel _cameraTiltModel;
        private readonly CinematicCameraModel _cinematicCameraModel;
        private readonly CameraLookTarget _cameraLookTarget;

        public static bool DebugPitchOverride;
        public static float DebugPitch;

        private CameraLookRig _rig;
        private Transform _orbitFollow;
        private readonly LookInput _lookInput = new();
        private float _yaw;
        private float _pitch;
        private float _shipYaw;
        private float _shipPitch;
        private bool _wasShipView;
        private bool _synced;
        private bool _cursorLocked;
        private bool _cursorWantedLocked = true;

        public CameraLookDriver(
            IInputService input,
            GameCameraModel model,
            CameraCatalog catalog,
            CursorModel cursorModel,
            CameraLookLockModel cameraLookLockModel,
            CameraCarryTurnModel cameraCarryTurnModel,
            CameraLookSettingsModel lookSettingsModel,
            CameraTiltModel cameraTiltModel,
            CinematicCameraModel cinematicCameraModel,
            CameraLookTarget cameraLookTarget) {
            _input = input;
            _model = model;
            _catalog = catalog;
            _cursorModel = cursorModel;
            _cameraLookLockModel = cameraLookLockModel;
            _cameraCarryTurnModel = cameraCarryTurnModel;
            _lookSettingsModel = lookSettingsModel;
            _cameraTiltModel = cameraTiltModel;
            _cinematicCameraModel = cinematicCameraModel;
            _cameraLookTarget = cameraLookTarget;
        }

        public void Initialize() {
            _input.Look.VectorChangedPerformed += OnLook;
            _input.Look.VectorChangedCanceled += OnLook;
            _input.ToggleCursor.Performed += OnToggleCursor;
        }

        public void Dispose() {
            _input.Look.VectorChangedPerformed -= OnLook;
            _input.Look.VectorChangedCanceled -= OnLook;
            _input.ToggleCursor.Performed -= OnToggleCursor;
            ResetLook();
        }

        public void CleanupGameplay() {
            ResetLook();
        }

        public void RestartGameplay() {
            ResetLook();
        }

        public void Tick() {
            CameraLookRig rig = EnsureRig();
            Transform follow = _model.Follow;
            if (follow == null) {
                _synced = false;
                _orbitFollow = null;
                _cursorWantedLocked = true;
                if (rig != null)
                    rig.Anchor = null;

                UnlockCursor();
                _lookInput.Drop();
                return;
            }

            if (_synced == false || follow != _orbitFollow) {
                // Rig yaw is local to the anchor (see CameraLookRig), so a new target starts looking along it.
                _yaw = 0f;
                _pitch = 0f;
                _synced = true;
                _lookInput.Drop();
                _orbitFollow = follow;
            }

            // The rig's yaw is local to the player, who does not turn: the carrier's turn is added to it, so the view
            // turns with the platform the player stands on.
            _yaw = Mathf.Repeat(_yaw + _cameraCarryTurnModel.TakeTurn() + 180f, 360f) - 180f;

            // A shot holds the look: the player comes back to the view it glides to.
            if (_cinematicCameraModel.IsActive) {
                if (_cinematicCameraModel.KeepsLook == false) {
                    _yaw = _cinematicCameraModel.LookYaw;
                    _pitch = _cinematicCameraModel.LookPitch;
                }

                _lookInput.Drop();
            }

            if (_model.FixedViewEye != null) {
                _lookInput.Drop();
                ApplyFixedView(rig);
                return;
            }

            BeginShipViewLook();

            if (_cameraLookTarget.IsOn && _model.IsShipView == false) {
                _cameraLookTarget.Turn(_model.Eye != null ? _model.Eye : follow, ref _yaw, ref _pitch);
                _pitch = Mathf.Clamp(_pitch, _catalog.MinPitch, _catalog.MaxPitch);
                _lookInput.Drop();
            }

            if (_cursorWantedLocked == false || _cursorModel.IsFreeCursorRequested) {
                UnlockCursor();
                _lookInput.Drop();
                ApplyRig(rig, follow);
                return;
            }

            Vector2 pendingLook = _lookInput.Take();
            Vector2 look = _cameraLookLockModel.IsLocked ? Vector2.zero : pendingLook;
            if (look.sqrMagnitude > 0.000001f) {
                if (_model.IsShipView)
                    Turn(look, ref _shipYaw, ref _shipPitch);
                else
                    Turn(look, ref _yaw, ref _pitch);
            }

            if (_model.IsShipView && _model.IsShipViewOverTheTop)
                FollowShipLook();

            ApplyRig(rig, follow);
            LockCursor();
        }

        // The player's own look goes where this view looks, so that the camera only moves over as the view ends and does not
        // turn between the two.
        private void FollowShipLook() {
            Transform anchor = _model.Eye != null ? _model.Eye : _model.Follow;
            Vector3 forward = _model.ShipViewAnchor.rotation * Quaternion.Euler(_shipPitch, _shipYaw, 0f) * Vector3.forward;
            PlayerLookToward.Find(Quaternion.Inverse(anchor.rotation) * forward, ref _yaw, ref _pitch);
            _pitch = Mathf.Clamp(_pitch, _catalog.MinPitch, _catalog.MaxPitch);
        }

        private void Turn(Vector2 look, ref float yaw, ref float pitch) {
            float sensitivity = _lookSettingsModel.LookSensitivity;
            float invert = _lookSettingsModel.InvertY ? 1f : -1f;
            if (_model.IsShipView && _model.IsShipViewOverTheTop) {
                OverTheTopLook.Turn(look.x * sensitivity, look.y * sensitivity * invert, ref yaw, ref pitch);
                return;
            }

            yaw += look.x * sensitivity;
            pitch += look.y * sensitivity * invert;

            float minPitch = _catalog != null ? _catalog.MinPitch : -89f;
            float maxPitch = _catalog != null ? _catalog.MaxPitch : 89f;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            if (yaw > 180f || yaw < -180f)
                yaw = Mathf.Repeat(yaw + 180f, 360f) - 180f;
        }

        // Every ship view begins behind the ship, a little from above.
        private void BeginShipViewLook() {
            if (_model.IsShipView && _wasShipView == false) {
                _shipYaw = 0f;
                _shipPitch = _model.ShipViewStartPitch;
            }

            _wasShipView = _model.IsShipView;
        }

        private void ApplyRig(CameraLookRig rig, Transform follow) {
            ApplyShipRig();
            if (rig == null)
                return;

            if (DebugPitchOverride)
                _pitch = DebugPitch;

            rig.Anchor = _model.Eye != null ? _model.Eye : follow;
            rig.Yaw = _yaw;
            rig.Pitch = _pitch;
            rig.Tilt = _cameraTiltModel.Tilt;
        }

        private void ApplyShipRig() {
            if (_model.IsShipView == false || _model.ShipViewPivot == null
                || _model.ShipViewPivot.TryGetComponent(out CameraLookRig shipRig) == false)
                return;

            shipRig.Anchor = _model.ShipViewAnchor;
            shipRig.Yaw = _shipYaw;
            shipRig.Pitch = _shipPitch;
            shipRig.Roll = _model.ShipViewRoll;
        }

        // The station turns its eye itself; the free cursor of a window still wins, as in the normal look.
        private void ApplyFixedView(CameraLookRig rig) {
            if (rig != null) {
                rig.Anchor = _model.FixedViewEye;
                rig.Yaw = 0f;
                rig.Pitch = 0f;
            }

            if (_cursorWantedLocked == false || _cursorModel.IsFreeCursorRequested)
                UnlockCursor();
            else
                LockCursor();
        }

        private CameraLookRig EnsureRig() {
            if (_rig != null)
                return _rig;

            Transform pivot = _model.LookPivot;
            if (pivot == null)
                return null;

            _rig = pivot.GetComponent<CameraLookRig>();
            return _rig;
        }

        private void ResetLook() {
            _rig = null;
            _orbitFollow = null;
            _lookInput.Drop();
            _yaw = 0f;
            _pitch = 0f;
            _synced = false;
            _cursorWantedLocked = true;
            UnlockCursor(true);
        }

        private void OnLook(Vector2 value) {
            if (_cursorWantedLocked == false)
                return;

            _lookInput.Add(value, Time.frameCount);
        }

        private void OnToggleCursor() {
            _cursorWantedLocked = !_cursorWantedLocked;
            if (_cursorWantedLocked)
                LockCursor();
            else
                UnlockCursor();
        }

        private void LockCursor() {
            if (_cursorLocked)
                return;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            _cursorLocked = true;
        }

        private void UnlockCursor(bool force = false) {
            if (force == false && _cursorLocked == false)
                return;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            _cursorLocked = false;
        }
    }
}
