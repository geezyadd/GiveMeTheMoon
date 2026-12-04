using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    // What a colour from outside (a client's command, a save file) may be: every channel in 0..1, always opaque; a
    // colour with a NaN or an infinite channel is replaced by the fallback.
    public sealed class AppearanceColorRule : IAppearanceColorRule {
        public Color Sanitize(Color color, Color fallback) {
            if (IsFinite(color) == false)
                color = fallback;

            return new Color(Mathf.Clamp01(color.r), Mathf.Clamp01(color.g), Mathf.Clamp01(color.b), 1f);
        }

        private static bool IsFinite(Color color) =>
            float.IsFinite(color.r) && float.IsFinite(color.g) && float.IsFinite(color.b);
    }
}
