using System.Collections.Generic;
using UnityEngine;

namespace Features.HintModule.UI {
    // The hints of what is under the crosshair, in the corner of the screen: a row per line, copied from the template as needed.
    public sealed class InteractionHintView : InteractionHintViewBase {
        [SerializeField] private HintRow _rowTemplate;
        [SerializeField] private Transform _rowRoot;

        private readonly List<HintRow> _rows = new();

        public override void SetLines(IReadOnlyList<HintLine> lines) {
            while (_rows.Count < lines.Count)
                _rows.Add(Instantiate(_rowTemplate, _rowRoot));

            for (int i = 0; i < _rows.Count; i++) {
                bool isUsed = i < lines.Count;
                _rows[i].gameObject.SetActive(isUsed);
                if (isUsed)
                    _rows[i].Show(lines[i]);
            }
        }
    }
}
