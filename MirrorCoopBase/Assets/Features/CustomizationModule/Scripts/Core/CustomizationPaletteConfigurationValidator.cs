using System;
using System.Collections.Generic;
using Features.CustomizationModule.Scripts.Configurations;
using UnityEngine;
using Zenject;

namespace Features.CustomizationModule.Scripts.Core {
    // Fails the startup on a palette the window cannot show: an empty list or a see-through colour (the hero is
    // always painted opaque, so such a swatch would never look like what it paints).
    public sealed class CustomizationPaletteConfigurationValidator : IInitializable {
        private const string EMPTY_PALETTE_ERROR = "{0}: the {1} palette is empty.";
        private const string TRANSPARENT_COLOR_ERROR = "{0}: {1} colour {2} is not opaque ({3}).";
        private const string SKIN_NAME = "skin";
        private const string SUIT_NAME = "suit";
        private const string DEFAULT_NAME = "default";

        private readonly CustomizationPaletteConfiguration _customizationPaletteConfiguration;

        public CustomizationPaletteConfigurationValidator(CustomizationPaletteConfiguration customizationPaletteConfiguration) =>
            _customizationPaletteConfiguration = customizationPaletteConfiguration;

        public void Initialize() {
            ValidatePalette(_customizationPaletteConfiguration.SkinColors, SKIN_NAME);
            ValidatePalette(_customizationPaletteConfiguration.SuitColors, SUIT_NAME);
            ValidateOpaque(_customizationPaletteConfiguration.DefaultSkinColor, SKIN_NAME, DEFAULT_NAME);
            ValidateOpaque(_customizationPaletteConfiguration.DefaultSuitColor, SUIT_NAME, DEFAULT_NAME);
        }

        private void ValidatePalette(IReadOnlyList<Color> palette, string paletteName) {
            if (palette.Count == 0)
                throw new InvalidOperationException(string.Format(EMPTY_PALETTE_ERROR, _customizationPaletteConfiguration.name, paletteName));

            for (int i = 0; i < palette.Count; i++)
                ValidateOpaque(palette[i], paletteName, i.ToString());
        }

        private void ValidateOpaque(Color color, string paletteName, string colorName) {
            if (Mathf.Approximately(color.a, 1f) == false)
                throw new InvalidOperationException(string.Format(
                    TRANSPARENT_COLOR_ERROR, _customizationPaletteConfiguration.name, paletteName, colorName, color));
        }
    }
}
