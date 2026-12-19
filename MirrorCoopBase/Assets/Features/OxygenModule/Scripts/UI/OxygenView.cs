using UnityEngine;
using UnityEngine.UI;

namespace Features.OxygenModule.Scripts.UI {
    // The air bar on the HUD, framed like an inventory slot: a rounded fill that gets shorter as the tank empties,
    // turning to the low colour and pulsing when little air is left.
    public sealed class OxygenView : OxygenViewBase {
        [SerializeField] private GameObject _content;
        [SerializeField] private Image _fill;
        [SerializeField] private Color _normalColor = new Color(0.55f, 0.85f, 1f, 1f);
        [SerializeField] private Color _lowColor = new Color(1f, 0.3f, 0.3f, 1f);
        [Tooltip("How many times a second the bar pulses while the air is low.")]
        [SerializeField, Min(0f)] private float _lowPulseRate = 2.5f;

        private bool _isLow;

        public override void SetBarVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetAir(float share, bool isLow) {
            // By its width inside the track, not by a fill amount: the end stays rounded.
            RectTransform bar = _fill.rectTransform;
            bar.anchorMax = new Vector2(Mathf.Clamp01(share), bar.anchorMax.y);
            _fill.enabled = share > 0f;
            _isLow = isLow;
            if (isLow == false)
                _fill.color = _normalColor;
        }

        private void Update() {
            if (_isLow == false)
                return;

            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * _lowPulseRate * Mathf.PI * 2f);
            _fill.color = Color.Lerp(_lowColor, Color.white, pulse * 0.5f);
        }
    }
}
