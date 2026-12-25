using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.InventoryModule.Scripts {
    // The local player's release button: a tap drops the item in the hand, a hold throws it along the view. Ignored for an
    // item that stays in the hand (the drill), while
    // the controls are blocked (a window, death), seated or knocked down, and while something else claims the button (a
    // rope the player looks at).
    public sealed class LocalInventoryInput : NetworkBehaviour {
        [SerializeField] private PlayerInventory _inventory;
        [SerializeField] private GrabController _grab;
        [SerializeField] private LocalPlayerInteraction _interaction;
        [SerializeField] private CharacterMovableBase _movable;

        private IInputService _inputService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private IGameCameraService _gameCameraService;
        private ReleasePress _releasePress;

        [Inject]
        private void InjectDependencies(
            IInputService inputService,
            PlayerControlBlockModel playerControlBlockModel,
            IGameCameraService gameCameraService,
            InventoryConfiguration inventoryConfiguration) {
            _inputService = inputService;
            _playerControlBlockModel = playerControlBlockModel;
            _gameCameraService = gameCameraService;
            _releasePress = new ReleasePress(inventoryConfiguration.ThrowHoldSeconds);
        }

        public override void OnStartLocalPlayer() {
            _inputService.Release.Started += BeginRelease;
            _inputService.Release.Canceled += EndRelease;
        }

        public override void OnStopLocalPlayer() {
            _inputService.Release.Started -= BeginRelease;
            _inputService.Release.Canceled -= EndRelease;
            _releasePress.Cancel();
        }

        private void Update() {
            if (isLocalPlayer == false || _releasePress.IsPressed == false)
                return;

            if (IsInputAllowed() == false || _grab.CanDropHeld == false) {
                _releasePress.Cancel();
                return;
            }

            if (_releasePress.TryCompleteHold(Time.time))
                _inventory.RequestThrow(_gameCameraService.OutputCamera.transform.forward);
        }

        private bool IsInputAllowed() =>
            _playerControlBlockModel.IsBlocked == false && _movable.IsHeld == false && _movable.IsKnockedDown == false;

        private void BeginRelease() {
            if (IsInputAllowed() && _grab.CanDropHeld)
                _releasePress.Press(Time.time);
        }

        private void EndRelease() {
            if (_releasePress.TryEndAsTap())
                _interaction.ReleaseHeld();
        }
    }
}
