using UnityEngine;
using UnityEngine.UI;

namespace Features.OxygenModule.Scripts.UI {
    // The air bar on the HUD, framed like an inventory slot: a rounded fill that slides out of its track to the left as
    // the tank empties, turning to the low colour and pulsing when little air is left.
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
            // Always as long as the track, whose mask cuts off what slid out: the end stays round, and a nearly empty bar
            // is not squeezed out of the track's round corner.
            float end = Mathf.Clamp01(share);
            RectTransform bar = _fill.rectTransform;
            bar.anchorMin = new Vector2(end - 1f, bar.anchorMin.y);
            bar.anchorMax = new Vector2(end, bar.anchorMax.y);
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
