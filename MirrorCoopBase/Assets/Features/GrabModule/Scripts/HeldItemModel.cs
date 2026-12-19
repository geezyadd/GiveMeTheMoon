using System;

namespace Features.GrabModule.Scripts {
    // The item in the local player's hand while the hand can use it; null while the hand is empty or the player cannot
    // use it (a window, a seat, knocked down).
    public sealed class HeldItemModel {
        public Grabbable Item { get; private set; }

        public event Action OnItemChanged;

        // Compares references: a destroyed item equals null through ==, so it leaving the hand would go unnoticed.
        public void SetItem(Grabbable item) {
            if (ReferenceEquals(Item, item))
                return;

            Item = item;
            OnItemChanged?.Invoke();
        }
    }
}
