using System;

namespace Features.GrappleModule {
    // Local: whether a press of the rope's button now would hook what the crosshair is on, for the mark on the crosshair.
    public sealed class GrappleReachModel {
        public bool IsInReach { get; private set; }

        public event Action OnChanged;

        public void Set(bool isInReach) {
            if (IsInReach == isInReach)
                return;

            IsInReach = isInReach;
            OnChanged?.Invoke();
        }
    }
}
