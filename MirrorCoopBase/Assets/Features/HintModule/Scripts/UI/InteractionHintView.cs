using System.Collections.Generic;
using UnityEngine;

namespace Features.HintModule.UI {
    // The hints of what is under the crosshair, in the corner of the screen or by the thing itself: a row per line, copied from the template as needed.
    public sealed class InteractionHintView : InteractionHintViewBase {
        [SerializeField] private HintRow _rowTemplate;
        [SerializeField] private Transform _rowRoot;
        [Tooltip("The rows by a thing in the world: it is moved to that thing.")]
        [SerializeField] private RectTransform _placedRoot;
        [Tooltip("They stay this far from the edges of the screen, shares of its size.")]
        [SerializeField] private Vector2 _placedMargin = new(0.12f, 0.08f);

        private readonly List<HintRow> _rows = new();
        private readonly List<HintRow> _placedRows = new();
        private Canvas _canvas;

        public override void SetLines(IReadOnlyList<HintLine> lines) =>
            Show(lines, _rows, _rowRoot);

        public override void SetPlacedLines(IReadOnlyList<HintLine> lines) =>
            Show(lines, _placedRows, _placedRoot);

        public override void MovePlacedLines(Vector2? screenPoint) {
            _placedRoot.gameObject.SetActive(screenPoint.HasValue);
            if (screenPoint.HasValue == false)
                return;

            if (_canvas == null)
                _canvas = GetComponentInParent<Canvas>().rootCanvas;

            Vector2 screen = new(Screen.width, Screen.height);
            Vector2 margin = screen * _placedMargin;
            Vector2 point = Vector2.Max(margin, Vector2.Min(screen - margin, screenPoint.Value));
            Camera canvasCamera = _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)_canvas.transform, point, canvasCamera, out Vector3 place))
                _placedRoot.position = place;
        }

        private void Show(IReadOnlyList<HintLine> lines, List<HintRow> rows, Transform root) {
            while (rows.Count < lines.Count)
                rows.Add(Instantiate(_rowTemplate, root));

            for (int i = 0; i < rows.Count; i++) {
                bool isUsed = i < lines.Count;
                rows[i].gameObject.SetActive(isUsed);
                if (isUsed)
                    rows[i].Show(lines[i]);
            }
        }
    }
}
