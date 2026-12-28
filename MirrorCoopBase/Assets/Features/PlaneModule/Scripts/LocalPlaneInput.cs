using Features.CameraModule.Scripts.Models;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.PlaneModule {
    // The local player's plane key (the third ability's, which no bought ability takes yet): a press gets into the plane, the
    // next one, or the leave button, out of it. In the plane the right mouse button, held, launches the rockets; the left one
    // is the machine gun's trigger like any weapon's (WeaponSystem); left and right, held, spin the plane in a barrel roll,
    // sprint, held, speeds it up while there is boost left. Ignored while the controls are blocked, the actions locked, seated or
    // knocked down.
    public sealed class LocalPlaneInput : NetworkBehaviour {
        // A stick has to be pushed over halfway to a side.
        private const float ROLL_THRESHOLD = 0.5f;

        [SerializeField] private PlayerPlane _plane;
        [SerializeField] private PlaneRockets _rockets;
        [SerializeField] private CharacterMovableBase _movable;

        private IInputService _inputService;
        private PlayerControlBlockModel _controlBlock;
        private PlayerActionLockModel _actionLock;
        private CursorModel _cursor;
        private IGameCameraService _cameras;
        private bool _isRocketHeld;
        private bool _isBoostHeld;
        private float _side;

        [Inject]
        private void InjectDependencies(IInputService inputService, PlayerControlBlockModel controlBlock,
            PlayerActionLockModel actionLock, CursorModel cursor, IGameCameraService cameras) {
            _inputService = inputService;
            _controlBlock = controlBlock;
            _actionLock = actionLock;
            _cursor = cursor;
            _cameras = cameras;
        }

        public override void OnStartLocalPlayer() {
            _inputService.Ability3.Performed += OnPlanePressed;
            _inputService.Release.Performed += OnLeavePressed;
            _inputService.HandHold.Started += OnRocketPressed;
            _inputService.HandHold.Canceled += OnRocketReleased;
            _inputService.Sprint.Started += OnBoostPressed;
            _inputService.Sprint.Canceled += OnBoostReleased;
            _inputService.Movement.VectorChangedPerformed += OnMoveChanged;
            _inputService.Movement.VectorChangedCanceled += OnMoveChanged;
        }

        public override void OnStopLocalPlayer() {
            _inputService.Ability3.Performed -= OnPlanePressed;
            _inputService.Release.Performed -= OnLeavePressed;
            _inputService.HandHold.Started -= OnRocketPressed;
            _inputService.HandHold.Canceled -= OnRocketReleased;
            _inputService.Sprint.Started -= OnBoostPressed;
            _inputService.Sprint.Canceled -= OnBoostReleased;
            _inputService.Movement.VectorChangedPerformed -= OnMoveChanged;
            _inputService.Movement.VectorChangedCanceled -= OnMoveChanged;
        }

        private void Update() {
            _plane.OwnerRoll(IsBlocked() ? 0f : _side);
            _plane.OwnerBoost(_isBoostHeld && IsBlocked() == false);
            if (_isRocketHeld && _plane.IsInPlane && IsBlocked() == false)
                _rockets.OwnerFire();
        }

        private void OnPlanePressed() {
            if (_plane.IsInPlane) {
                OnLeavePressed();
                return;
            }

            if (_plane.IsReady == false || IsBlocked() || _actionLock.IsLocked || _movable.IsHeld || _movable.IsKnockedDown)
                return;

            _plane.OwnerCall(_cameras.OutputCamera.transform.forward);
        }

        private void OnLeavePressed() {
            if (_plane.IsInPlane && IsBlocked() == false)
                _plane.OwnerLeave();
        }

        // A button already down on getting in (the rope's) launches nothing until it is pressed again.
        private void OnRocketPressed() =>
            _isRocketHeld = _plane.IsInPlane;

        private void OnRocketReleased() =>
            _isRocketHeld = false;

        private void OnBoostPressed() =>
            _isBoostHeld = true;

        private void OnBoostReleased() =>
            _isBoostHeld = false;

        private void OnMoveChanged(Vector2 move) =>
            _side = Mathf.Abs(move.x) > ROLL_THRESHOLD ? Mathf.Sign(move.x) : 0f;

        private bool IsBlocked() =>
            _controlBlock.IsBlocked || _cursor.IsFreeCursorRequested;
    }
}
