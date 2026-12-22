using UnityEngine;

namespace Features.DiveModule {
    // Darkens an asteroid's rock as it takes damage: multiplies the material's own base colour by the tint, through a
    // property block, so the shared material is never changed.
    public sealed class DiveAsteroidDamageTint : MonoBehaviour {
        private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Renderer _renderer;

        private MaterialPropertyBlock _block;
        private Color _baseColor = Color.white;

        // The rock's renderer (its bounds and material show the break).
        public Renderer Renderer => _renderer;

        private void Awake() {
            _block = new MaterialPropertyBlock();
            Material material = _renderer.sharedMaterial;
            if (material != null && material.HasProperty(BASE_COLOR))
                _baseColor = material.GetColor(BASE_COLOR);
        }

        public void Show(Color tint) =>
            Paint(_baseColor * tint);

        // Puts this colour in place of the material's own (an anchor rock's grey).
        public void Replace(Color color) =>
            Paint(color);

        private void Paint(Color color) {
            if (_block == null)
                Awake();

            _renderer.GetPropertyBlock(_block);
            _block.SetColor(BASE_COLOR, color);
            _renderer.SetPropertyBlock(_block);
        }
    }
}
