using UnityEngine;
using UnityEngine.UI;

namespace Features.DiveModule.UI {
    // A short line in the middle of the screen, a little above the crosshair: it pops in, stays and fades out.
    public sealed class DiveStockNoticeView : DiveStockNoticeViewBase {
        [SerializeField] private Text _text;
        [Tooltip("What pops in: the line's own transform.")]
        [SerializeField] private RectTransform _popped;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.25f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.6f;
        [Tooltip("How big the line starts its pop, a share of its size.")]
        [SerializeField, Min(1f)] private float _popScale = 1.6f;

        private float _shownFor = -1f;
        private float _seconds;

        private void Awake() =>
            SetAlpha(0f);

        public override void Show(string text, float seconds) {
            _text.text = text;
            _seconds = seconds;
            _shownFor = 0f;
        }

        private void Update() {
            if (_shownFor < 0f)
                return;

            _shownFor += Time.unscaledDeltaTime;
            float pop = Mathf.Clamp01(_shownFor / _popSeconds);
            _popped.localScale = Vector3.one * Mathf.Lerp(_popScale, 1f, 1f - (1f - pop) * (1f - pop));
            float fade = Mathf.Clamp01((_shownFor - _seconds) / _fadeSeconds);
            SetAlpha(Mathf.Min(pop * 2f, 1f) * (1f - fade));
            if (fade >= 1f)
                _shownFor = -1f;
        }

        private void SetAlpha(float alpha) {
            Color color = _text.color;
            color.a = alpha;
            _text.color = color;
        }
    }
}
