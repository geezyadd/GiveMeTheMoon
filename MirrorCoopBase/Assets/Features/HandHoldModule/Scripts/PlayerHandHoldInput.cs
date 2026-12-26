using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Features.HandHoldModule {
    // On the owner's peer: the hand-hold button, held and allowed by HandHoldWishRule, is the player's wish to grip.
    // Checked every frame. An item, a seat, a control block or a free cursor refuse a new grip; a grip is kept
    // for as long as the button is held.
    public sealed class PlayerHandHoldInput : MonoBehaviour {
        [SerializeField] private PlayerHandHold _handHold;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrabController _hand;

        private readonly HandHoldWishRule _wishRule = new();
        private IInputService _inputService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private PlayerActionLockModel _actionLock;
        private CursorModel _cursorModel;
        private bool _isButtonHeld;

        [Inject]
        private void InjectDependencies(IInputService inputService, PlayerControlBlockModel playerControlBlockModel,
            PlayerActionLockModel actionLock, CursorModel cursorModel) {
            _inputService = inputService;
            _playerControlBlockModel = playerControlBlockModel;
            _actionLock = actionLock;
            _cursorModel = cursorModel;
        }

        private void Start() {
            _inputService.HandHold.Started += OnHandHoldStarted;
            _inputService.HandHold.Canceled += OnHandHoldCanceled;
        }

        private void OnDestroy() {
            _inputService.HandHold.Started -= OnHandHoldStarted;
            _inputService.HandHold.Canceled -= OnHandHoldCanceled;
        }

        private void Update() {
            if (_movable.isOwned == false)
                return;

            HandHoldWishState state = new HandHoldWishState(
                isButtonHeld: _isButtonHeld,
                isHoldingItem: _hand.IsHolding,
                isSeated: _movable.IsHeld,
                isControlBlocked: _playerControlBlockModel.IsBlocked,
                isCursorFree: _cursorModel.IsFreeCursorRequested);
            // Once gripped, only letting go of the button or an action lock lets go; the gating only refuses a new grip.
            bool keepsGrip = _isButtonHeld && _handHold.IsPaired;
            _handHold.SetOwnerWish(_actionLock.IsLocked == false && (keepsGrip || _wishRule.Allows(state)));
        }

        private void OnHandHoldStarted() =>
            _isButtonHeld = true;

        private void OnHandHoldCanceled() =>
            _isButtonHeld = false;
    }
}
