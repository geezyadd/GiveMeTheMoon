using System;

namespace Features.GameCoreModule.Contracts {
    // Set by a map that can be joined at any moment (the dive). A map without it is joined by the ship's rule.
    public sealed class MapJoinModel {
        public IMapJoinPlace Place { get; private set; }

        public bool IsOpen => Place != null;

        public event Action OnChanged;

        public void Set(IMapJoinPlace place) {
            Place = place;
            OnChanged?.Invoke();
        }

        // Only the set one may clear: a closing old map must not clear a new one's.
        public void Clear(IMapJoinPlace place) {
            if (Place != place)
                return;

            Place = null;
            OnChanged?.Invoke();
        }
    }
}
