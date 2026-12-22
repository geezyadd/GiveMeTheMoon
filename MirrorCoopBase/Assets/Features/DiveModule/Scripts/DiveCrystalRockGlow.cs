using UnityEngine;

namespace Features.DiveModule {
    // How a crystal rock glows as it nears breaking: light rises out of the parts its emission map lights (the crystal
    // nests and the veins around them), those parts and the crystals burn brighter and a light inside the rock comes on;
    // close to the break all of it flickers. The shafts stand in a mesh baked from the emission map; their shader brings
    // them out one after another by the glow. The bigger the rock, the smaller the share of it the shafts' length and the light
    // take (DiveRockGlowSize). Shown on every peer from the synced health.
    public sealed class DiveCrystalRockGlow : DiveRockGlow {
        private static readonly int EMISSION_COLOR = Shader.PropertyToID("_EmissionColor");
        private static readonly int GLOW = Shader.PropertyToID("_Glow");
        private static readonly int BRIGHTNESS = Shader.PropertyToID("_Brightness");
        private static readonly int LENGTH_SHARE = Shader.PropertyToID("_LengthShare");

        [Tooltip("The rock: the veins its emission map lights brighten.")]
        [SerializeField] private Renderer _rock;
        [Tooltip("The crystals on the rock: they brighten too.")]
        [SerializeField] private Renderer _crystals;
        [Tooltip("The light shafts' renderer (its mesh is baked by Tools/Dive/Bake crystal rock shafts).")]
        [SerializeField] private Renderer _shafts;
        [Tooltip("The rock has veins: its shafts shine out of them all the time (DiveRockVeinLight).")]
        [SerializeField] private bool _hasVeins;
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
            _target = DiveAsteroidHealthRule.Glow(damage, configuration.GlowStartDamage);
            if (_target <= 0f)
                Apply(1f);
            enabled = true;
        }

        // The glow rises to what the damage gives over the shafts' fly time, so a hit never pops it up. Off once there is
        // nothing left to change, until the next Show.
        private void Update() {
            if (_configuration == null)
                return;

            bool flickers = _target > 0f && _damage >= _configuration.GlowFlickerDamage;
            if (flickers == false && Mathf.Approximately(_shown, _target)) {
                enabled = false;
                return;
            }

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
            float rockSize = Mathf.Max(transform.lossyScale.x, 0.01f);
            float sizeShare = DiveRockGlowSize.Share(rockSize, _configuration.GlowReferenceSize, _configuration.GlowSizeFalloff);
            ShowEmission(_rock, _configuration.VeinEmission, glow);
            ShowEmission(_crystals, _configuration.CrystalEmission, glow);

            _shafts.enabled = _shown > 0f || _hasVeins;
            _shafts.GetPropertyBlock(_block);
            _block.SetFloat(GLOW, _shown);
            _block.SetFloat(BRIGHTNESS, flicker);
            _block.SetFloat(LENGTH_SHARE, sizeShare);
            _shafts.SetPropertyBlock(_block);

            _innerLight.enabled = _shown > 0f && _configuration.InnerLightIntensity > 0f;
            _innerLight.color = _configuration.CrystalGlowLightColor;
            _innerLight.intensity = _configuration.InnerLightIntensity * glow;
            _innerLight.range = _configuration.InnerLightRangePerMeter * rockSize * sizeShare;
        }

        // The boost goes from x on a whole rock to y at full glow. Set as a vector: SetColor would convert the HDR colour
        // from gamma once more and blow its brightness up.
        private void ShowEmission(Renderer emissive, Vector2 boost, float glow) {
            emissive.GetPropertyBlock(_block);
            _block.SetVector(EMISSION_COLOR,
                emissive.sharedMaterial.GetColor(EMISSION_COLOR) * Mathf.Lerp(boost.x, boost.y, glow));
            emissive.SetPropertyBlock(_block);
            _block.Clear();
        }
    }
}
