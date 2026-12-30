using System.Collections.Generic;
using Features.DiveModule.Cracking;
using UnityEngine;
using Zenject;

namespace Features.DiveModule.Geology {
    // How a geology rock shows its damage: its cracks open as its health goes, and near the break the light in them, the
    // crystals and a lamp inside the rock come on and flicker, and light shafts rise out of the cracks. Shown on every peer
    // from the synced health.
    public sealed class DiveGeologyRockGlow : DiveRockGlow {
        [SerializeField] private DiveGeologyRockSkin _skin;
        [Tooltip("The light inside the rock, off until the rock glows.")]
        [SerializeField] private Light _innerLight;

        private DiveAsteroidFieldConfiguration _configuration;
        private DiveCrackSteps _steps;
        private float _damage;
        private float _crackDamage;
        private float _shownDamage;
        private float _shownGlow;

        [Inject]
        private void InjectDependencies(DiveCrackSteps steps) =>
            _steps = steps;

        public override void ResetToNew() {
            _damage = 0f;
            _crackDamage = 0f;
            _shownDamage = 0f;
            _shownGlow = 0f;
            _innerLight.enabled = false;
        }

        public override void Show(float damage, DiveAsteroidFieldConfiguration configuration) {
            _configuration = configuration;
            _damage = damage;
            float open = _steps.OfRock(damage, transform.localScale.x);
            if (open > _crackDamage)
                _skin.Flash();
            _crackDamage = open;
            enabled = true;
        }

        public override void ShowHits(IReadOnlyList<DiveAsteroidCrack> cracks, float maxHealth) =>
            _skin.ShowHits(cracks, maxHealth);

        // The glow follows the damage, the cracks what the steps let through, both over the glow's fly time. Off once there is
        // nothing left to change, until the next Show.
        private void Update() {
            if (_configuration == null) {
                enabled = false;
                return;
            }

            float glow = DiveAsteroidHealthRule.Glow(_damage, _configuration.GlowStartDamage);
            bool flickers = glow > 0f && _damage >= _configuration.GlowFlickerDamage;
            if (flickers == false && Mathf.Approximately(_shownGlow, glow) && Mathf.Approximately(_shownDamage, _crackDamage)) {
                enabled = false;
                return;
            }

            float step = Time.deltaTime / _configuration.ShaftFlySeconds;
            _shownDamage = Mathf.MoveTowards(_shownDamage, _crackDamage, step);
            _shownGlow = Mathf.MoveTowards(_shownGlow, glow, step);
            float noise = flickers
                ? Mathf.PerlinNoise(Time.time * _configuration.GlowFlickerSpeed, transform.GetInstanceID() * 0.01f)
                : 0f;
            Apply(1f - _configuration.GlowFlickerAmount * noise);
        }

        private void Apply(float flicker) {
            float glow = _shownGlow * flicker;
            _skin.ShowShafts(_shownGlow, flicker);
            _skin.ShowDamage(_shownDamage, Boost(_configuration.VeinEmission, glow), Boost(_configuration.CrystalEmission, glow));

            float rockSize = Mathf.Max(transform.lossyScale.x, 0.01f);
            _innerLight.enabled = glow > 0f && _configuration.InnerLightIntensity > 0f;
            _innerLight.color = _configuration.CrystalGlowLightColor;
            _innerLight.intensity = _configuration.InnerLightIntensity * glow;
            _innerLight.range = _configuration.InnerLightRangePerMeter * rockSize
                * DiveRockGlowSize.Share(rockSize, _configuration.GlowReferenceSize, _configuration.GlowSizeFalloff);
        }

        // From 1 on a whole rock up to how many times brighter y is than x.
        private static float Boost(Vector2 emission, float glow) =>
            Mathf.Lerp(1f, emission.y / Mathf.Max(emission.x, 0.01f), glow);
    }
}
