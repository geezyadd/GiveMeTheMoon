using TMPro;
using UnityEngine;

namespace Features.DiveTutorialModule.UI {
    // How many of the crew are on the platform, on the HUD; in its own colour once all are there.
    public sealed class DiveGatheringCounterView : DiveGatheringCounterViewBase {
        private const string COUNT_FORMAT = "{0}/{1}";

        [SerializeField] private GameObject _content;
        [SerializeField] private TMP_Text _count;
        [SerializeField] private Color _waitingColor = Color.white;
        [SerializeField] private Color _togetherColor = new(0.72f, 1f, 0.3f, 1f);

        private float _secondsToHide;

        public override void SetCounterVisible(bool isVisible) {
            _secondsToHide = 0f;
            _content.SetActive(isVisible);
        }

        public override void SetCount(int onPlatform, int crew, bool isTogether) {
            _count.text = string.Format(COUNT_FORMAT, onPlatform, crew);
            _count.color = isTogether ? _togetherColor : _waitingColor;
        }

        public override void HideAfter(float seconds) =>
            _secondsToHide = seconds;

        private void Update() {
            if (_secondsToHide <= 0f)
                return;

            _secondsToHide -= Time.unscaledDeltaTime;
            if (_secondsToHide <= 0f)
                _content.SetActive(false);
        }
    }
}
