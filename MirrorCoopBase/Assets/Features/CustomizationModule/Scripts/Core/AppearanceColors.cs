using System;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    // A player's pick: the hero's skin and suit colours.
    public readonly struct AppearanceColors : IEquatable<AppearanceColors> {
        public AppearanceColors(Color skin, Color suit) {
            Skin = skin;
            Suit = suit;
        }

        public Color Skin { get; }
        public Color Suit { get; }

        public AppearanceColors WithSkin(Color skin) =>
            new(skin, Suit);

        public AppearanceColors WithSuit(Color suit) =>
            new(Skin, suit);

        public bool Equals(AppearanceColors other) =>
            Skin == other.Skin && Suit == other.Suit;

        public override bool Equals(object obj) =>
            obj is AppearanceColors other && Equals(other);

        public override int GetHashCode() =>
            HashCode.Combine(Skin, Suit);
    }
}
