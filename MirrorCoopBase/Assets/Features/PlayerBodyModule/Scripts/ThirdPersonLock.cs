using Features.ActiveRagdollModule;
using Features.CameraModule.Scripts.Services;
using Features.CharacterMovableModule.Scripts;
using Features.EmoteModule.Contracts;
using UnityEngine;
using Zenject;

namespace Features.PlayerBodyModule {
    // Keeps the local player's view third person while the body is out of the player's hands: lying limp (a knockdown
    // and the getting up after it), playing an emote, or flying weightless in open space (drifting; a jump or a fall
    // under gravity is not a flight). Meanwhile the camera switch does nothing; a first-person view it left comes back
    // after.
    public sealed class ThirdPersonLock : MonoBehaviour {
        [SerializeField] private CharacterMovableBase _movable;
        [SerializeField] private RagdollKnockdown _knockdown;
        [Tooltip("The player's emote plays: a component that implements IEmotePlays.")]
        [SerializeField] private MonoBehaviour _emotePlays;

        private IGameCameraService _cameras;
        private IEmotePlays _emotes;
        private bool _isLocked;

        [Inject]
        private void Construct(IGameCameraService cameras) =>
            _cameras = cameras;

        private void Awake() =>
            _emotes = _emotePlays as IEmotePlays;

        private void LateUpdate() {
            if (_movable == null || _movable.isLocalPlayer == false || _cameras == null)
                return;

            SetLocked(IsOutOfHands());
        }

        private void OnDisable() {
            if (_movable != null && _movable.isLocalPlayer)
                SetLocked(false);
        }

        private bool IsOutOfHands() =>
            (_knockdown != null && _knockdown.isActiveAndEnabled && _knockdown.IsKnockedDown)
            || (_emotes != null && _emotes.IsEmoting)
            || _movable.IsDrifting;

        private void SetLocked(bool isLocked) {
            if (_isLocked == isLocked || _cameras == null)
                return;

            _isLocked = isLocked;
            _cameras.SetThirdPersonLock(isLocked);
        }
    }
}
