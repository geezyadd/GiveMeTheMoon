using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.MvpModule {
    // Whether the HUD windows (HudWindowBehaviour: the game HUD with the crosshair, the contract line) are on this
    // peer's screen. Anyone may hide them for a reason of its own (the telescope's view, the debug window's "Hide UI");
    // they come back once no reason is left. While the view itself goes dark the HUD fades with it (Darkness).
    public sealed class HudVisibilityModel {
        private readonly HashSet<object> _hiders = new();
        private float _darkness;

        public bool IsHidden => _hiders.Count > 0;

        // How dark the player's view is, 0 to 1: at 1, black, nothing of the HUD is seen.
        public float Darkness {
            get => _darkness;
            set {
                value = Mathf.Clamp01(value);
                if (value == _darkness)
                    return;

                _darkness = value;
                OnChanged?.Invoke();
            }
        }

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
