using UnityEngine;

namespace Features.PlayerBodyModule {
    // The hero's suit and body (skin) colours, painted over the model's suit and body material slots. The defaults
    // are the materials' own base colour (the artist's 0.8 linear grey), so the hero looks as authored until a colour
    // is picked.
    public sealed class PlayerBodyColors : MonoBehaviour {
        private const float AUTHORED_GREY = 0.9063317f;

        [SerializeField] private Renderer[] _renderers = new Renderer[0];
        [SerializeField] private Material _suitMaterial;
        [SerializeField] private Material _bodyMaterial;
        [SerializeField] private Color _suitColor = new(AUTHORED_GREY, AUTHORED_GREY, AUTHORED_GREY, 1f);
        [SerializeField] private Color _bodyColor = new(AUTHORED_GREY, AUTHORED_GREY, AUTHORED_GREY, 1f);

        private BodyColorPainter _painter;

        private void Awake() {
            _painter = new BodyColorPainter(_renderers, _suitMaterial, _bodyMaterial);
            Paint();
        }

        // Only after Awake: lets the colours be tried in the inspector in Play mode without touching edit-time renderers.
        private void OnValidate() {
            if (_painter != null)
                Paint();
        }

        public void SetSuitColor(Color color) {
            _suitColor = color;
            Paint();
        }

        public void SetBodyColor(Color color) {
            _bodyColor = color;
            Paint();
        }

        private void Paint() =>
            _painter.Paint(_suitColor, _bodyColor);
    }
}
