using Features.PirateModule.Configuration;
using UnityEngine;
using Zenject;

namespace Features.PirateModule.Body {
    // The bar over a pirate's head, on every peer: a world-space canvas whose fill is as wide as the share of health
    // left (PirateHealth's synced value), turned to face this peer's camera.
    public sealed class PirateHealthBar : MonoBehaviour {
        [SerializeField] private PirateHealth _health;
        [Tooltip("The fill image's rect: its right edge moves with the share of health left.")]
        [SerializeField] private RectTransform _fill;

        private PirateConfiguration _configuration;
        private float _shownShare = -1f;

        [Inject]
        private void InjectDependencies(PirateConfiguration configuration) =>
            _configuration = configuration;

        private void LateUpdate() {
            Camera view = Camera.main;
            if (view != null)
                transform.rotation = view.transform.rotation;

            if (_configuration == null)
                return;

            float share = Mathf.Clamp01(_health.Health / _configuration.Health);
            if (Mathf.Approximately(share, _shownShare))
                return;

            _shownShare = share;
            _fill.anchorMax = new Vector2(share, 1f);
        }
    }
}
