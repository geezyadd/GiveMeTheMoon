using TMPro;
using UnityEngine;

namespace Features.DiveModule.UI {
    // The trader's ship on the HUD: a bar at the top, drawn like the air tank's, that fills with what the crew has
    // earned, and the sums.
    public sealed class DiveShipBarView : DiveShipBarViewBase {
        private const string SUM_FORMAT = "{0:N0} <alpha=#88>/ {1:N0}";

        [SerializeField] private GameObject _content;
        [Tooltip("The fill inside the track: its right edge stands at the share earned.")]
        [SerializeField] private RectTransform _fill;
        [SerializeField] private TMP_Text _sum;
        [Tooltip("How fast the bar catches up with the sum, shares a second.")]
        [SerializeField, Min(0.01f)] private float _fillSpeed = 0.5f;

        private float _target;
        private float _shown;

        public override void SetBarVisible(bool isVisible) =>
            _content.SetActive(isVisible);

        public override void SetProgress(int earned, int goal) {
            _target = goal > 0 ? Mathf.Clamp01((float)earned / goal) : 0f;
            _sum.text = string.Format(SUM_FORMAT, earned, goal);
        }

        private void Update() {
            _shown = Mathf.MoveTowards(_shown, _target, _fillSpeed * Time.unscaledDeltaTime);
            _fill.anchorMax = new Vector2(_shown, 1f);
        }
    }
}
