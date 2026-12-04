using System.Collections.Generic;
using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    public interface IPaletteSwatchService {
        public bool TryFindSwatchIndex(IReadOnlyList<Color> palette, Color color, out int index);
    }
}
