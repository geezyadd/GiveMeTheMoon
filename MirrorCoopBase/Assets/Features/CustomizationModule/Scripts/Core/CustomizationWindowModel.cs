using System;

namespace Features.CustomizationModule.Scripts.Core {
    // Whether the local player has the customization window open.
    public sealed class CustomizationWindowModel {
        public bool IsOpen { get; private set; }

        public event Action OnOpenChanged;

        public void Open() =>
            SetOpen(true);

        public void Close() =>
            SetOpen(false);

        private void SetOpen(bool isOpen) {
            if (IsOpen == isOpen)
                return;

            IsOpen = isOpen;
            OnOpenChanged?.Invoke();
        }
    }
}
