using System;

namespace Features.DiveModule {
    // What the HUD counter shows of the local player's crystals and of the pocket they are in. The server pays for a broken
    // rock at once, but its crystals are still flying: the counter grows as each one arrives and agrees with the synced
    // pocket once none is on the way. Local.
    public sealed class DiveCrystalCountModel {
        private int _owned;
        private int _flying;

        public int Count { get; private set; }
        public int Capacity { get; private set; }

        public event Action Changed;

        // One more crystal is on its way to the local player.
        public void Expect() =>
            _flying++;

        public void Arrive() {
            _flying = Math.Max(_flying - 1, 0);
            Show(_flying == 0 ? _owned : Math.Min(Count + 1, _owned));
        }

        // The synced pocket. More than shown waits for the crystals on their way, less (a sale) shows at once.
        public void SetOwned(int crystals, int capacity) {
            _owned = crystals;
            if (Capacity != capacity) {
                Capacity = capacity;
                Changed?.Invoke();
            }

            if (_flying == 0 || Count > crystals)
                Show(crystals);
        }

        // The crystals on their way are gone with the dive scene.
        public void ForgetFlying() {
            _flying = 0;
            Show(_owned);
        }

        private void Show(int count) {
            if (Count == count)
                return;

            Count = count;
            Changed?.Invoke();
        }
    }
}
