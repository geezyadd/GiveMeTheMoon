using TMPro;
using UnityEngine;

namespace Features.DiveModule.UI {
    // The crew's experience on the HUD, under the ship's bar: the level, and how far the next one is.
    public sealed class DiveExperienceBarView : DiveExperienceBarViewBase {
        private const string LEVEL_FORMAT = "LEVEL {0}";
        private const string SUM_FORMAT = "{0:N0} <alpha=#88>/ {1:N0} XP";
        private const string DONE_LEVEL = "MAX LEVEL";

        [SerializeField] private GameObject _content;
        [Tooltip("The fill inside the track: its right edge stands at the share gained.")]
        [SerializeField] private RectTransform _fill;
        [SerializeField] private TMP_Text _level;
        [SerializeField] private TMP_Text _sum;
        [Tooltip("How fast the bar catches up with the experience, shares a second.")]
        [SerializeField, Min(0.01f)] private float _fillSpeed = 1.2f;

        private int _tier = -1;
        private float _target;
        private float _shown;

        public override void SetBarVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetProgress(int tier, int gained, int needed) {
            if (tier != _tier)
                _shown = 0f;
            _tier = tier;
            _target = needed > 0 ? Mathf.Clamp01((float)gained / needed) : 0f;
            _level.text = string.Format(LEVEL_FORMAT, tier);
            _sum.text = string.Format(SUM_FORMAT, gained, needed);
        }

        public override void SetDone() {
            _target = 1f;
            _level.text = DONE_LEVEL;
            _sum.text = string.Empty;
        }

        private void Update() {
            _shown = Mathf.MoveTowards(_shown, _target, _fillSpeed * Time.unscaledDeltaTime);
            _fill.anchorMax = new Vector2(_shown, 1f);
        }
    }
}
