using TMPro;
using UnityEngine;

namespace Features.DiveModule.UI {
    // A banner in the middle of the screen, a little above the crosshair: its band opens from the middle, the title
    // drops in from big and the subtitle follows; it stays, then the whole banner fades out.
    public sealed class DiveStockNoticeView : DiveStockNoticeViewBase {
        [SerializeField] private CanvasGroup _group;
        [Tooltip("The band behind the texts: it opens sideways from the middle.")]
        [SerializeField] private RectTransform _band;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _subtitle;
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.3f;
        [SerializeField, Min(0.01f)] private float _titleSeconds = 0.35f;
        [Tooltip("How long after the title the subtitle comes in.")]
        [SerializeField, Min(0f)] private float _subtitleDelaySeconds = 0.15f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.6f;
        [Tooltip("How big the title starts, a share of its size.")]
        [SerializeField, Min(1f)] private float _titleStartScale = 1.8f;
        [Tooltip("How far the title's letters stand apart at the start and at rest.")]
        [SerializeField] private Vector2 _titleSpacing = new(40f, 14f);

        private float _shownFor = -1f;
        private float _seconds;

        private void Awake() =>
            _group.alpha = 0f;

        public override void Show(string title, string subtitle, float seconds) {
            _title.text = title;
            _subtitle.text = subtitle;
            _seconds = seconds;
            _shownFor = 0f;
        }

        private void Update() {
            if (_shownFor < 0f)
                return;

            _shownFor += Time.unscaledDeltaTime;
            float open = EaseOut(_shownFor / _openSeconds);
            _band.localScale = new Vector3(open, 1f, 1f);
            float title = EaseOut(_shownFor / _titleSeconds);
            _title.rectTransform.localScale = Vector3.one * Mathf.Lerp(_titleStartScale, 1f, title);
            _title.characterSpacing = Mathf.Lerp(_titleSpacing.x, _titleSpacing.y, title);
            _title.alpha = title;
            _subtitle.alpha = EaseOut((_shownFor - _subtitleDelaySeconds) / _titleSeconds);
            float fade = Mathf.Clamp01((_shownFor - _seconds) / _fadeSeconds);
            _group.alpha = Mathf.Min(open * 2f, 1f) * (1f - fade);
            if (fade >= 1f)
                _shownFor = -1f;
        }

        private static float EaseOut(float share) {
            float rest = 1f - Mathf.Clamp01(share);
            return 1f - rest * rest * rest;
        }
    }
}
