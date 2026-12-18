using UnityEngine;

namespace Features.DiveModule {
    // Shows the beat of a flying crystal (DiveCrystalBeat): its bounce in its scale and its pulse in its emission.
    public sealed class DiveCrystalLook : MonoBehaviour {
        private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private Renderer _crystal;

        private DiveAsteroidFieldConfiguration _configuration;
        private MaterialPropertyBlock _block;
        private Vector3 _size;

        public void Begin(DiveAsteroidFieldConfiguration configuration) {
            _configuration = configuration;
            _block = new MaterialPropertyBlock();
            _size = transform.localScale;
            Show(0f, 0f, 1f);
        }

        // Size share: 1 is the crystal's own size.
        public void Show(float age, float progress, float sizeShare) {
            float stretch = DiveCrystalBeat.Stretch(age, _configuration.CrystalBounceStretch,
                _configuration.CrystalBouncesPerSecond, _configuration.CrystalBounceSettleSeconds);
            transform.localScale = Vector3.Scale(_size, DiveCrystalBeat.Scale(stretch)) * sizeShare;

            float glow = DiveCrystalBeat.Glow(age, progress, _configuration.CrystalBouncesPerSecond,
                _configuration.CrystalBounceSettleSeconds);
            // Set as a vector: SetColor would convert the HDR colour from gamma once more.
            _block.SetVector(EMISSION_COLOR, _crystal.sharedMaterial.GetColor(EMISSION_COLOR) *
                Mathf.Lerp(1f, _configuration.CrystalGlowPeak, glow));
            _crystal.SetPropertyBlock(_block);
        }
    }
}
