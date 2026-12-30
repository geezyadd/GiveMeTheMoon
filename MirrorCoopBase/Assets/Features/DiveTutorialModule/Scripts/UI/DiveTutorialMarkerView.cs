using System.Collections.Generic;
using Features.HintModule;
using Features.HintModule.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Features.DiveTutorialModule.UI {
    // A breathing ring (or a skull) over the place with the step's lines to the right of it; at the screen's edge the icon alone,
    // with an arrow that points the way to turn.
    public sealed class DiveTutorialMarkerView : DiveTutorialMarkerViewBase {
        [SerializeField] private RectTransform _layer;
        [SerializeField] private RectTransform _marker;
        [SerializeField] private CanvasGroup _markerGroup;
        [SerializeField] private RectTransform _ring;
        [SerializeField] private RectTransform _skull;
        [SerializeField] private GameObject _arrow;
        [Tooltip("What takes the colour of the mark: the ring and the arrow.")]
        [SerializeField] private Graphic[] _colored;
        [SerializeField] private Color _color = new(0.72f, 1f, 0.3f);
        [Tooltip("The island the others have flown to.")]
        [SerializeField] private Color _islandColor = new(1f, 0.52f, 0.1f);
        [SerializeField] private RectTransform _rowRoot;
        [SerializeField] private HintRow _rowTemplate;
        [Tooltip("How much the icon grows and shrinks, a share of its size.")]
        [SerializeField, Range(0f, 0.5f)] private float _breathShare = 0.12f;
        [SerializeField, Min(0.1f)] private float _breathSeconds = 1.2f;

        private readonly List<HintRow> _rows = new();

        private Canvas _canvas;

        public override void SetVisibility(float visibility) {
            _marker.gameObject.SetActive(visibility > 0f);
            _markerGroup.alpha = visibility;
        }

        public override void SetIcon(DiveTutorialMarkerIcon icon) {
            _ring.gameObject.SetActive(icon != DiveTutorialMarkerIcon.Skull);
            _skull.gameObject.SetActive(icon == DiveTutorialMarkerIcon.Skull);
            foreach (Graphic graphic in _colored)
                graphic.color = icon == DiveTutorialMarkerIcon.Island ? _islandColor : _color;
        }

        public override void Place(DiveTutorialMarkerPlacement placement) {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_layer, placement.ScreenPosition, ReadEventCamera(),
                out Vector2 local);
            _marker.anchoredPosition = local;
            _arrow.SetActive(placement.IsOnScreen == false);
            _rowRoot.gameObject.SetActive(placement.IsOnScreen);
            _arrow.transform.localEulerAngles = new Vector3(0f, 0f, placement.ArrowDegrees);
        }

        public override void SetLines(IReadOnlyList<HintLine> lines) {
            while (_rows.Count < lines.Count)
                _rows.Add(Instantiate(_rowTemplate, _rowRoot));

            for (int i = 0; i < _rows.Count; i++) {
                _rows[i].gameObject.SetActive(i < lines.Count);
                if (i < lines.Count)
                    _rows[i].Show(lines[i]);
            }
        }

        private void Update() {
            Vector3 breath = Vector3.one * (1f + _breathShare * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / _breathSeconds));
            _ring.localScale = breath;
            _skull.localScale = breath;
        }

        // An overlay canvas takes screen points as they are; a camera canvas needs its camera.
        private Camera ReadEventCamera() {
            if (_canvas == null)
                _canvas = _layer.GetComponentInParent<Canvas>();

            return _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
        }
    }
}
