using System.Collections.Generic;
using UnityEngine;

namespace Features.PlayerBodyModule {
    // Tints every renderer slot that uses the suit or the body material through a per-slot property block, so the
    // shared materials stay untouched and no material instances are made. The materials' base map is a grayscale
    // ramp atlas: the tint multiplies it and keeps its halftones.
    public sealed class BodyColorPainter {
        private const string BASE_COLOR_PROPERTY = "_BaseColor";

        private static readonly int _baseColorId = Shader.PropertyToID(BASE_COLOR_PROPERTY);

        private readonly IReadOnlyList<Renderer> _renderers;
        private readonly Material _suitMaterial;
        private readonly Material _bodyMaterial;
        private readonly MaterialPropertyBlock _block = new();
        private readonly List<Material> _slots = new();

        public BodyColorPainter(IReadOnlyList<Renderer> renderers, Material suitMaterial, Material bodyMaterial) {
            _renderers = renderers;
            _suitMaterial = suitMaterial;
            _bodyMaterial = bodyMaterial;
        }

        public void Paint(Color suitColor, Color bodyColor) {
            foreach (Renderer modelRenderer in _renderers)
                PaintRenderer(modelRenderer, suitColor, bodyColor);
        }

        private void PaintRenderer(Renderer modelRenderer, Color suitColor, Color bodyColor) {
            modelRenderer.GetSharedMaterials(_slots);
            for (int i = 0; i < _slots.Count; i++) {
                if (_slots[i] == _suitMaterial)
                    PaintSlot(modelRenderer, i, suitColor);
                else if (_slots[i] == _bodyMaterial)
                    PaintSlot(modelRenderer, i, bodyColor);
            }
        }

        private void PaintSlot(Renderer modelRenderer, int slotIndex, Color color) {
            modelRenderer.GetPropertyBlock(_block, slotIndex);
            _block.SetColor(_baseColorId, color);
            modelRenderer.SetPropertyBlock(_block, slotIndex);
        }
    }
}
