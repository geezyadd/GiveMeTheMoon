using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.InputModule.Realization.Scripts.Generated;
using Mirror;
using UnityEngine;
using Zenject;

namespace Features.AbilityModule {
    // The local player's ability keys: a press uses the ability of its slot at once. Ignored while the controls are
    // blocked (a window, death), the actions locked, seated or knocked down.
    public sealed class LocalAbilityInput : NetworkBehaviour {
        [SerializeField] private PlayerAbilities _abilities;
        [SerializeField] private CharacterMovableBase _movable;

        private IInputService _inputService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private PlayerActionLockModel _actionLock;
        private IGameCameraService _gameCameraService;

        [Inject]
        private void InjectDependencies(IInputService inputService, PlayerControlBlockModel playerControlBlockModel,
            PlayerActionLockModel actionLock, IGameCameraService gameCameraService) {
            _actionLock = actionLock;
            _inputService = inputService;
            _playerControlBlockModel = playerControlBlockModel;
            _gameCameraService = gameCameraService;
        }

        public override void OnStartLocalPlayer() {
            _inputService.Ability1.Performed += UseFirst;
            _inputService.Ability2.Performed += UseSecond;
            _inputService.Ability3.Performed += UseThird;
        }

        public override void OnStopLocalPlayer() {
            _inputService.Ability1.Performed -= UseFirst;
            _inputService.Ability2.Performed -= UseSecond;
            _inputService.Ability3.Performed -= UseThird;
        }

        private void UseFirst() =>
            Use(0);

        private void UseSecond() =>
            Use(1);

        private void UseThird() =>
            Use(2);

        private void Use(int slot) {
            if (_playerControlBlockModel.IsBlocked || _actionLock.IsLocked || _movable.IsHeld || _movable.IsKnockedDown)
                return;

            _abilities.OwnerUse(slot, _gameCameraService.OutputCamera.transform);
        }
    }
}
