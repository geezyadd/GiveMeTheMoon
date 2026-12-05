using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts;
using Features.CharacterMovableModule.Scripts.Models;
using Features.GrabModule.Scripts;
using Features.InputModule.Realization.Scripts.Generated;
using UnityEngine;
using Zenject;

namespace Features.HandHoldModule {
    // On the owner's peer: the hand-hold button, held and allowed by HandHoldWishRule, is the player's wish to grip.
    // Checked every frame, so taking an item or sitting down while holding the button lets go too.
    public sealed class PlayerHandHoldInput : MonoBehaviour {
        [SerializeField] private PlayerHandHold _handHold;
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private GrabController _hand;

        private readonly HandHoldWishRule _wishRule = new();
        private IInputService _inputService;
        private PlayerControlBlockModel _playerControlBlockModel;
        private CursorModel _cursorModel;
        private bool _isButtonHeld;

        [Inject]
        private void InjectDependencies(IInputService inputService, PlayerControlBlockModel playerControlBlockModel,
            CursorModel cursorModel) {
            _inputService = inputService;
            _playerControlBlockModel = playerControlBlockModel;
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
            _handHold.SetOwnerWish(_wishRule.Allows(state));
        }

        private void OnHandHoldStarted() =>
            _isButtonHeld = true;

        private void OnHandHoldCanceled() =>
            _isButtonHeld = false;
    }
}
