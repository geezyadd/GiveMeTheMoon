using UnityEngine;
using UnityEngine.UI;

namespace Features.OxygenModule.Scripts.UI {
    // The air bar on the HUD, framed like an inventory slot: a rounded fill that slides out of its track to the left as
    // the tank empties, turning to the low colour and pulsing when little air is left. A better tank is a longer bar.
    public sealed class OxygenView : OxygenViewBase {
        [SerializeField] private GameObject _content;
        [SerializeField] private Image _fill;
        [SerializeField] private Color _normalColor = new Color(0.55f, 0.85f, 1f, 1f);
        [SerializeField] private Color _lowColor = new Color(1f, 0.3f, 0.3f, 1f);
        [Tooltip("How many times a second the bar pulses while the air is low.")]
        [SerializeField, Min(0f)] private float _lowPulseRate = 2.5f;

        [Tooltip("How much longer the bar is for every second of air past the first tank's, canvas units.")]
        [SerializeField, Min(0f)] private float _widthPerExtraSecond = 8f;
        [Tooltip("The bar never gets longer than this, canvas units.")]
        [SerializeField, Min(0f)] private float _maxWidth = 760f;

        private RectTransform _bar;
        private float _firstTankWidth;
        private bool _isLow;

        public override void SetBarVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetExtraTankSeconds(float seconds) {
            // The prefab's own width is the first tank's. Read here, the presenter may come before Awake.
            if (_bar == null) {
                _bar = (RectTransform)transform;
                _firstTankWidth = _bar.sizeDelta.x;
            }

            float width = OxygenRule.BarWidth(_firstTankWidth, seconds, _widthPerExtraSecond, _maxWidth);
            _bar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
        }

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
