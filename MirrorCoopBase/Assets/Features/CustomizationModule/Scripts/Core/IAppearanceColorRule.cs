using UnityEngine;

namespace Features.CustomizationModule.Scripts.Core {
    public interface IAppearanceColorRule {
        public Color Sanitize(Color color, Color fallback);
    }
}
