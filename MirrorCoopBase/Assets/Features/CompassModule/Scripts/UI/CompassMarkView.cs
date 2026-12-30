using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Features.CompassModule.UI {
    // One target on the compass line: its icon, how far it is, and an arrow when it is well above or below.
    public sealed class CompassMarkView : MonoBehaviour {
        private const string METERS_FORMAT = "{0} m";

        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _meters;
        [SerializeField] private Graphic _above;
        [SerializeField] private Graphic _below;
        [Tooltip("How solid a mark is that waits at the line's end.")]
        [SerializeField, Range(0f, 1f)] private float _endAlpha = 0.55f;

        private int _shownMeters = -1;

        public void Show(CompassMark mark, Sprite icon, Color color, float halfWidth) {
            ((RectTransform)transform).anchoredPosition = new Vector2(mark.Place * halfWidth, 0f);
            _group.alpha = mark.IsAtEnd ? _endAlpha : 1f;
            _icon.sprite = icon;
            _icon.color = color;
            _above.color = color;
            _below.color = color;
            _above.enabled = mark.Height == CompassHeight.Above;
            _below.enabled = mark.Height == CompassHeight.Below;
            if (_shownMeters == mark.Meters)
                return;

            _shownMeters = mark.Meters;
            _meters.SetText(METERS_FORMAT, mark.Meters);
        }
    }
}
