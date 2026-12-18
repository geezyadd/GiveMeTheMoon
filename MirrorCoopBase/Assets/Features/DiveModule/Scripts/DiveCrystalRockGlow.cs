using UnityEngine;

namespace Features.DiveModule {
    // How a crystal rock glows as it nears breaking: light rises out of the parts its emission map lights (the crystal
    // nests and the veins around them), those parts and the crystals burn brighter and a light inside the rock comes on;
    // close to the break all of it flickers. The shafts stand in a mesh baked from the emission map; their shader brings
    // them out one after another by the glow. Shown on every peer from the synced health.
    public sealed class DiveCrystalRockGlow : DiveRockGlow {
        private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");
        private static readonly int GLOW = Shader.PropertyToID("_Glow");
        private static readonly int BRIGHTNESS = Shader.PropertyToID("_Brightness");

        [Tooltip("The rock and its crystals: their emission brightens.")]
        [SerializeField] private Renderer[] _emissive = System.Array.Empty<Renderer>();
        [Tooltip("The light shafts' renderer (its mesh is baked by Tools/Dive/Bake crystal rock shafts).")]
        [SerializeField] private Renderer _shafts;
        [Tooltip("The light inside the rock, off until the rock glows.")]
        [SerializeField] private Light _innerLight;

        private DiveAsteroidFieldConfiguration _configuration;
        private MaterialPropertyBlock _block;
        private float _target;
        private float _shown;
        private float _damage;

        private void Awake() =>
            _block = new MaterialPropertyBlock();

        public override void Show(float damage, DiveAsteroidFieldConfiguration configuration) {
            _configuration = configuration;
            _damage = damage;
            _target = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(configuration.GlowStartDamage, 1f, damage));
            if (_target <= 0f)
                Apply(1f);
        }

        // The glow rises to what the damage gives over the shafts' fly time, so a hit never pops it up.
        private void Update() {
            if (_configuration == null)
                return;

            bool flickers = _target > 0f && _damage >= _configuration.GlowFlickerDamage;
            if (flickers == false && Mathf.Approximately(_shown, _target))
                return;

            _shown = Mathf.MoveTowards(_shown, _target, Time.deltaTime / _configuration.ShaftFlySeconds);
            float noise = flickers
                ? Mathf.PerlinNoise(Time.time * _configuration.GlowFlickerSpeed, transform.GetInstanceID() * 0.01f)
                : 0f;
            Apply(1f - _configuration.GlowFlickerAmount * noise);
        }

        private void Apply(float flicker) {
            if (_block == null)
                Awake();

            float glow = _shown * flicker;
            foreach (Renderer emissive in _emissive)
                ShowEmission(emissive, Mathf.Lerp(1f, _configuration.CrystalGlowEmissionBoost, glow));

            _shafts.enabled = _shown > 0f;
            _shafts.GetPropertyBlock(_block);
            _block.SetFloat(GLOW, _shown);
            _block.SetFloat(BRIGHTNESS, flicker);
            _shafts.SetPropertyBlock(_block);

            _innerLight.enabled = _shown > 0f && _configuration.InnerLightIntensity > 0f;
            _innerLight.color = _configuration.CrystalGlowLightColor;
            _innerLight.intensity = _configuration.InnerLightIntensity * glow;
            _innerLight.range = _configuration.InnerLightRangePerMeter * Mathf.Max(transform.lossyScale.x, 0.01f);
        }

        private void ShowEmission(Renderer emissive, float boost) {
            emissive.GetPropertyBlock(_block);
            _block.SetColor(EMISSION_COLOR, emissive.sharedMaterial.GetColor(EMISSION_COLOR) * boost);
            emissive.SetPropertyBlock(_block);
            _block.Clear();
        }
    }
}
