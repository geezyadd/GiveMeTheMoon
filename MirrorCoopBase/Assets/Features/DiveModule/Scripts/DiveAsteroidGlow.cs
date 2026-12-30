using UnityEngine;

namespace Features.DiveModule {
    // How an asteroid glows from inside as it nears breaking: past the glow's start damage its cracks turn from dark to
    // the hot glow colour, the light shafts out of them brighten and a light inside the rock comes on; close to the
    // break all of it flickers. Shown on every peer from the synced health (DiveAsteroidHealth); the light and the
    // shafts stay off on an untouched rock.
    public sealed class DiveAsteroidGlow : DiveRockGlow {
        private static readonly int BASE_COLOR = Shader.PropertyToID("_BaseColor");
        private static readonly int INTENSITY = Shader.PropertyToID("_Intensity");
        private static readonly int FLY_SECONDS = Shader.PropertyToID("_FlySeconds");

        [Tooltip("The cracks' renderer: its colour goes from dark to the glow colour.")]
        [SerializeField] private Renderer _cracks;
        [Tooltip("The light shafts' renderer (DiveAsteroidCracks builds their mesh).")]
        [SerializeField] private Renderer _shafts;
        [Tooltip("The light inside the rock, off until the rock glows.")]
        [SerializeField] private Light _innerLight;

        private DiveAsteroidFieldConfiguration _configuration;
        private MaterialPropertyBlock _crackBlock;
        private MaterialPropertyBlock _shaftBlock;
        private Color _darkCrackColor = Color.black;
        private float _glow;
        private float _damage;
        private float _flash;

        private void Awake() {
            _crackBlock = new MaterialPropertyBlock();
            _shaftBlock = new MaterialPropertyBlock();
            Material crackMaterial = _cracks != null ? _cracks.sharedMaterial : null;
            if (crackMaterial != null && crackMaterial.HasProperty(BASE_COLOR))
                _darkCrackColor = crackMaterial.GetColor(BASE_COLOR);
            if (_innerLight != null)
                _innerLight.enabled = false;
        }

        public override void ResetToNew() {
            _damage = 0f;
            _glow = 0f;
            _flash = 0f;
        }

        public override void Show(float damage, DiveAsteroidFieldConfiguration configuration) {
            _configuration = configuration;
            _damage = damage;
            _glow = DiveAsteroidHealthRule.Glow(damage, configuration.GlowStartDamage);
            Apply(1f);
            enabled = Flickers || _flash > 0f;
        }

        private bool Flickers =>
            _glow > 0f && _damage >= _configuration.GlowFlickerDamage;

        public override void Flash() {
            if (_configuration == null)
                return;

            _flash = _configuration.CrackJumpFlash;
            enabled = true;
        }

        // Runs only while the rock flickers or a flash fades.
        private void Update() {
            if (_configuration == null)
                return;

            _flash = Mathf.Max(0f, _flash - _configuration.CrackJumpFlash * Time.deltaTime / _configuration.CrackJumpFlashSeconds);
            float noise = Flickers
                ? Mathf.PerlinNoise(Time.time * _configuration.GlowFlickerSpeed, transform.GetInstanceID() * 0.01f)
                : 0f;
            Apply((1f - _configuration.GlowFlickerAmount * noise) * (1f + _flash));
            enabled = Flickers || _flash > 0f;
        }

        private void Apply(float flicker) {
            if (_crackBlock == null)
                Awake();
            float glow = _glow * flicker;

            if (_cracks != null) {
                _cracks.GetPropertyBlock(_crackBlock);
                _crackBlock.SetColor(BASE_COLOR, Color.Lerp(_darkCrackColor, _configuration.CrackGlowColor, glow));
                _cracks.SetPropertyBlock(_crackBlock);
            }

            if (_shafts != null) {
                _shafts.enabled = _glow > 0f;
                _shafts.GetPropertyBlock(_shaftBlock);
                _shaftBlock.SetFloat(INTENSITY, _configuration.ShaftIntensity * glow);
                _shaftBlock.SetFloat(FLY_SECONDS, _configuration.ShaftFlySeconds);
                _shafts.SetPropertyBlock(_shaftBlock);
            }

            if (_innerLight != null) {
                bool isOn = _glow > 0f && _configuration.InnerLightIntensity > 0f;
                _innerLight.enabled = isOn;
                if (isOn) {
                    _innerLight.color = _configuration.InnerLightColor;
                    _innerLight.intensity = _configuration.InnerLightIntensity * glow;
                    _innerLight.range = _configuration.InnerLightRangePerMeter * Mathf.Max(transform.lossyScale.x, 0.01f);
                }
            }
        }
    }
}
