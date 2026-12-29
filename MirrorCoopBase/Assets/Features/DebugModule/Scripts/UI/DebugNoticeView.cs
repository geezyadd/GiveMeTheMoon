using UnityEngine;
using UnityEngine.UI;

namespace Features.DebugModule.Scripts.UI {
    // A small box over the DEBUG button: it stays for a while, then fades out. The next text takes its place.
    public sealed class DebugNoticeView : DebugNoticeViewBase {
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Text _text;
        [SerializeField, Min(0f)] private float _seconds = 8f;
        [SerializeField, Min(0.01f)] private float _fadeSeconds = 0.6f;

        private float _left;

        public override void Show(string text) {
            _text.text = text;
            _left = _seconds + _fadeSeconds;
            _group.alpha = 1f;
        }

        private void Update() {
            if (_left <= 0f)
                return;

            _left -= Time.unscaledDeltaTime;
            _group.alpha = Mathf.Clamp01(_left / _fadeSeconds);
        }
    }
}
