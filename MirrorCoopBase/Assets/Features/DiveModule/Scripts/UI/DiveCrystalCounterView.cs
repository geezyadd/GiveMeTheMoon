using UnityEngine;
using UnityEngine.UI;

namespace Features.DiveModule.UI {
    // The crystal counter on the HUD: a number that swells at every crystal and settles back. Crystals coming one
    // after another swell it a little more each, up to the top size.
    public sealed class DiveCrystalCounterView : DiveCrystalCounterViewBase {
        [SerializeField] private GameObject _content;
        [SerializeField] private Text _count;
        [Tooltip("What swells: the number with its icon.")]
        [SerializeField] private RectTransform _pulsed;
        [Tooltip("How much bigger one crystal makes the counter, a share of its size.")]
        [SerializeField, Min(0f)] private float _pulseSize = 0.35f;
        [Tooltip("The counter never swells past this share over its size, however fast the crystals come.")]
        [SerializeField, Min(0f)] private float _maxPulseSize = 0.8f;
        [Tooltip("How long the counter takes to settle back, seconds.")]
        [SerializeField, Min(0.01f)] private float _settleSeconds = 0.25f;
        [Tooltip("The number's colour at the top of a pulse; it fades back to its own.")]
        [SerializeField] private Color _pulseColor = new(0.75f, 1f, 0.2f, 1f);

        [Tooltip("The number's colour while the pocket is full.")]
        [SerializeField] private Color _fullColor = new(1f, 0.45f, 0.2f, 1f);

        private Color _ownColor;
        private Color _restColor;
        private float _swell;

        private void Awake() =>
            _ownColor = _restColor = _count.color;

        public override void SetCounterVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetCount(int count, int capacity) {
            _count.text = $"{count}/{capacity}";
            _restColor = count >= capacity ? _fullColor : _ownColor;
            _count.color = _restColor;
        }

        public override void Pulse() =>
            _swell = Mathf.Min(_swell + _pulseSize, _maxPulseSize);

        private void Update() {
            if (_swell <= 0f)
                return;

            _swell = Mathf.Max(_swell - Mathf.Max(_swell, _pulseSize) * Time.unscaledDeltaTime / _settleSeconds, 0f);
            _pulsed.localScale = Vector3.one * (1f + _swell);
            _count.color = Color.Lerp(_restColor, _pulseColor, Mathf.Clamp01(_swell / Mathf.Max(_pulseSize, 0.0001f)));
        }
    }
}
