using System.Collections.Generic;
using Features.HintModule;
using Features.HintModule.UI;
using UnityEngine;

namespace Features.DiveTutorialModule.UI {
    // A breathing ring over the rock with the step's lines to the right of it; at the screen's edge the ring alone,
    // with an arrow that points the way to turn.
    public sealed class DiveTutorialMarkerView : DiveTutorialMarkerViewBase {
        [SerializeField] private RectTransform _layer;
        [SerializeField] private RectTransform _marker;
        [SerializeField] private RectTransform _ring;
        [SerializeField] private GameObject _arrow;
        [SerializeField] private RectTransform _rowRoot;
        [SerializeField] private HintRow _rowTemplate;
        [Tooltip("How much the ring grows and shrinks, a share of its size.")]
        [SerializeField, Range(0f, 0.5f)] private float _breathShare = 0.12f;
        [SerializeField, Min(0.1f)] private float _breathSeconds = 1.2f;

        private readonly List<HintRow> _rows = new();

        private Canvas _canvas;

        public override void SetMarkerVisible(bool isVisible) =>
            _marker.gameObject.SetActive(isVisible);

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

        private void Update() =>
            _ring.localScale = Vector3.one * (1f + _breathShare * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / _breathSeconds));

        // An overlay canvas takes screen points as they are; a camera canvas needs its camera.
        private Camera ReadEventCamera() {
            if (_canvas == null)
                _canvas = _layer.GetComponentInParent<Canvas>();

            return _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
        }
    }
}
