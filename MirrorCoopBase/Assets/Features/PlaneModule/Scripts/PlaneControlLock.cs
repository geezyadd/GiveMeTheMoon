using Features.CameraModule.Scripts.Models;
using Features.CharacterMovableModule.Scripts.Models;

namespace Features.PlaneModule {
    // The local player can do nothing while the plane comes for them and while they jump out of it.
    public sealed class PlaneControlLock {
        private readonly PlayerControlBlockModel _controlBlock;
        private readonly PlayerActionLockModel _actionLock;
        private readonly CameraLookLockModel _lookLock;

        public bool IsOn { get; private set; }

        public PlaneControlLock(PlayerControlBlockModel controlBlock, PlayerActionLockModel actionLock, CameraLookLockModel lookLock) {
            _controlBlock = controlBlock;
            _actionLock = actionLock;
            _lookLock = lookLock;
        }

        public void Set(bool isOn) {
            if (IsOn == isOn)
                return;

            IsOn = isOn;
            if (isOn) {
                _controlBlock.Request(this);
                _actionLock.Request(this);
                _lookLock.Request(this);
                return;
            }

            _controlBlock.Release(this);
            _actionLock.Release(this);
            _lookLock.Release(this);
        }
    }
}
