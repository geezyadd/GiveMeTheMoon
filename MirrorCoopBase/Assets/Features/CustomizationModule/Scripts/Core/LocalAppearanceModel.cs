using System;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    // This peer's own pick (the window edits it, the save keeps it, the local player wears it and sends it). Not
    // synced: everyone else sees the server's PlayerAppearance model.
    public sealed class LocalAppearanceModel {
        public AppearanceColors Colors { get; private set; }

        public event Action OnChanged;

        public void SetColors(AppearanceColors colors) {
            if (Colors.Equals(colors))
                return;

            Colors = colors;
            OnChanged?.Invoke();
        }

        public void SetSkinColor(Color skin) =>
            SetColors(Colors.WithSkin(skin));

        public void SetSuitColor(Color suit) =>
            SetColors(Colors.WithSuit(suit));
    }
}
