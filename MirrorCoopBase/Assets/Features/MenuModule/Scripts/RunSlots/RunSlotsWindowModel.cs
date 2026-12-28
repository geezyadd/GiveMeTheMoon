using System;

namespace Features.MenuModule.Scripts.RunSlots {
    // Whether the slots window is open, and the word that a slot was chosen.
    public sealed class RunSlotsWindowModel {
        public bool IsOpen { get; private set; }

        public event Action OpenChanged;
        // The slot is in RunSaveSession: the session can be hosted.
        public event Action SlotChosen;

        public void Open() =>
            SetOpen(true);

        public void Close() =>
            SetOpen(false);

        public void Choose() {
            Close();
            SlotChosen?.Invoke();
        }

        private void SetOpen(bool isOpen) {
            if (IsOpen == isOpen)
                return;

            IsOpen = isOpen;
            OpenChanged?.Invoke();
        }
    }
}
