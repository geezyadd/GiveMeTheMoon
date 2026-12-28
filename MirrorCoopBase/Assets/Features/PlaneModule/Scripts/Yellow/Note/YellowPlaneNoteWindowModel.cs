using System;

namespace Features.PlaneModule.Yellow.Note {
    // Whether the local player looks at the note's picture.
    public sealed class YellowPlaneNoteWindowModel {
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
