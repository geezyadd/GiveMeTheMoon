using System;

namespace Features.DiveModule {
    // How many crystals have gone into the local player in this dive, as this peer saw them arrive. Local: the
    // crystals are only a picture on every peer, so the count is not synced, not saved and starts again with the dive.
    public sealed class DiveCrystalCountModel {
        public int Count { get; private set; }

        public event Action Changed;

        public void Add(int crystals) {
            Count += crystals;
            Changed?.Invoke();
        }

        public void Reset() {
            if (Count == 0)
                return;

            Count = 0;
            Changed?.Invoke();
        }
    }
}
