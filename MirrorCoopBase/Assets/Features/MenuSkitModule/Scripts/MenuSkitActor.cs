using Features.PlayerBodyModule;
using UnityEngine;

namespace Features.MenuSkitModule {
    // A hero in a menu skit: only the model, so its colours can be changed.
    public sealed class MenuSkitActor : MonoBehaviour {
        [SerializeField] private Renderer[] _renderers = new Renderer[0];
        [SerializeField] private Material _suitMaterial;
        [SerializeField] private Material _skinMaterial;
        [Tooltip("The same hero shown by a second model (on the television's screen and out of it): wears the same colours.")]
        [SerializeField] private MenuSkitActor _twin;

        public void Paint(Color suitColor, Color skinColor) {
            new BodyColorPainter(_renderers, _suitMaterial, _skinMaterial).Paint(suitColor, skinColor);
            if (_twin != null)
                _twin.Paint(suitColor, skinColor);
        }
    }
}
