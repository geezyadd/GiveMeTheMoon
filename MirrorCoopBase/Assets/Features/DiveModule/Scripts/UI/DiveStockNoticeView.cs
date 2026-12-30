using TMPro;
using UnityEngine;

namespace Features.DiveModule.UI {
    // A banner in the middle of the screen, a little above the crosshair: it rises into place from below as it fades in,
    // its line opens from the middle, the subtitle follows the title; it stays, then rises on and fades out.
    public sealed class DiveStockNoticeView : DiveStockNoticeViewBase {
        [SerializeField] private CanvasGroup _group;
        [Tooltip("What rises: the banner's own transform.")]
        [SerializeField] private RectTransform _rising;
        [Tooltip("How far the banner rises coming in and again going out, canvas units.")]
        [SerializeField, Min(0f)] private float _riseDistance = 90f;
        [Tooltip("The band behind the texts: it opens sideways from the middle.")]
        [SerializeField] private RectTransform _band;
        [SerializeField] private TMP_Text _title;
        [SerializeField] private TMP_Text _subtitle;
        [SerializeField, Min(0.01f)] private float _openSeconds = 0.3f;
        [SerializeField, Min(0.01f)] private float _titleSeconds = 0.6f;
        [Tooltip("How long after the title the subtitle comes in.")]
        [SerializeField, Min(0f)] private float _subtitleDelaySeconds = 0.15f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.7f;
        [Tooltip("How far the title's letters stand apart at the start and at rest.")]
        [SerializeField] private Vector2 _titleSpacing = new(40f, 14f);

        private Vector2 _restPosition;
        private float _shownFor = -1f;
        private float _seconds;

        private void Awake() {
            _restPosition = _rising.anchoredPosition;
            _group.alpha = 0f;
        }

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
            _title.characterSpacing = Mathf.Lerp(_titleSpacing.x, _titleSpacing.y, title);
            _title.alpha = title;
            _subtitle.alpha = EaseOut((_shownFor - _subtitleDelaySeconds) / _titleSeconds);
            float fade = Mathf.Clamp01((_shownFor - _seconds) / _fadeSeconds);
            float rise = (title - 1f) + fade * fade;
            _rising.anchoredPosition = _restPosition + Vector2.up * (rise * _riseDistance);
            _group.alpha = Mathf.Min(title * 1.5f, 1f) * (1f - fade);
            if (fade >= 1f)
                _shownFor = -1f;
        }

        private static float EaseOut(float share) {
            float rest = 1f - Mathf.Clamp01(share);
            return 1f - rest * rest * rest;
        }
    }
}
