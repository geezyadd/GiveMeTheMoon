using System;
using UnityEngine;

namespace Features.ContractModule.Data {
    // This peer's contract board window: whether it is open and the board it was opened at.
    public sealed class ContractBoardWindowModel {
        public bool IsOpen { get; private set; }
        public Transform Board { get; private set; }

        public event Action OnOpenChanged;

        public void Open(Transform board) {
            Board = board;
            SetOpen(true);
        }

        public void Close() {
            Board = null;
            SetOpen(false);
        }

        private void SetOpen(bool isOpen) {
            if (IsOpen == isOpen)
                return;

            IsOpen = isOpen;
            OnOpenChanged?.Invoke();
        }
    }
}
