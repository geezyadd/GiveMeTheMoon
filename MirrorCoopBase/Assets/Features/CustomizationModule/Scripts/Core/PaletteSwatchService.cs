using System.Collections.Generic;
using Features.CustomizationModule.Scripts.Configurations;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    // Which palette swatch a colour is, so the window marks it; a colour off the palette is a custom one.
    public sealed class PaletteSwatchService : IPaletteSwatchService {
        private readonly CustomizationPaletteConfiguration _customizationPaletteConfiguration;

        public PaletteSwatchService(CustomizationPaletteConfiguration customizationPaletteConfiguration) =>
            _customizationPaletteConfiguration = customizationPaletteConfiguration;

        public bool TryFindSwatchIndex(IReadOnlyList<Color> palette, Color color, out int index) {
            index = -1;
            for (int i = 0; i < palette.Count; i++) {
                if (IsClose(palette[i], color) == false)
                    continue;

                index = i;
                return true;
            }

            return false;
        }

        private bool IsClose(Color swatch, Color color) {
            float tolerance = _customizationPaletteConfiguration.SwatchMatchTolerance;
            return Mathf.Abs(swatch.r - color.r) <= tolerance
                   && Mathf.Abs(swatch.g - color.g) <= tolerance
                   && Mathf.Abs(swatch.b - color.b) <= tolerance;
        }
    }
}
