using UnityEngine;
using Zenject;

namespace Features.DiveModule.Sale {
    // The receiver by the shop gulps a crystal: its look swells wide and low, springs back thin and tall and settles. Only the look, on
    // this peer.
    public sealed class CrystalShopPulse : MonoBehaviour {
        private const float HEIGHT_SHARE = 0.5f;

        [Tooltip("The receiver's visual root, with its pivot on the ground.")]
        [SerializeField] private Transform _shop;

        private readonly CrystalPulseSpring _spring = new();
        private CrystalSaleConfiguration _configuration;
        private Vector3 _restScale;

        [Inject]
        private void InjectConfiguration(CrystalSaleConfiguration configuration) =>
            _configuration = configuration;

        private void Awake() =>
            _restScale = _shop.localScale;

        private void Update() {
            if (_spring.IsAtRest && _spring.Value == 0f)
                return;

            _spring.Advance(Time.deltaTime, _configuration.PulsesPerSecond, _configuration.PulseDamping,
                _configuration.PulseMost);
            float wide = 1f + _spring.Value;
            _shop.localScale = Vector3.Scale(_restScale, new Vector3(wide, 1f - _spring.Value * HEIGHT_SHARE, wide));
        }

        // Strength 1 is an average crystal.
        public void Play(float strength) =>
            _spring.Kick(_configuration.PulseKick * strength, _configuration.PulsesPerSecond);
    }
}
