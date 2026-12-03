using System;
using System.Collections.Generic;

namespace Features.MvpModule {
    // Whether the HUD windows (HudWindowBehaviour: the game HUD with the crosshair, the contract line) are on this
    // peer's screen. Anyone may hide them for a reason of its own (the telescope's view, the debug window's "Hide UI");
    // they come back once no reason is left.
    public sealed class HudVisibilityModel {
        private readonly HashSet<object> _hiders = new();

        public bool IsHidden => _hiders.Count > 0;

        public event Action OnChanged;

        public void SetHidden(object hider, bool hidden) {
            bool wasHidden = IsHidden;
            if (hidden)
                _hiders.Add(hider);
            else
                _hiders.Remove(hider);

            if (IsHidden != wasHidden)
                OnChanged?.Invoke();
        }
    }
}
