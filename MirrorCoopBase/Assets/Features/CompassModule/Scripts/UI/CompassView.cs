using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.CompassModule.UI {
    // A line of ticks at the top of the screen that slides as the player turns, with an icon for every target.
    public sealed class CompassView : CompassViewBase {
        [Serializable]
        private struct KindLook {
            public CompassMarkKind Kind;
            public Sprite Icon;
            public Color Color;
        }

        [SerializeField] private GameObject _content;
        [SerializeField] private CompassTicksGraphic _ticks;
        [Tooltip("Copied for every target; hidden itself. The marks run over its parent's width.")]
        [SerializeField] private CompassMarkView _markTemplate;
        [SerializeField] private KindLook[] _looks = Array.Empty<KindLook>();

        private readonly List<CompassMarkView> _marks = new();

        public override void SetCompassVisible(bool isVisible) {
            if (_content.activeSelf != isVisible)
                _content.SetActive(isVisible);
        }

        public override void Show(float heading, float halfSpanDegrees, IReadOnlyList<CompassMark> marks) {
            _ticks.SetHeading(heading, halfSpanDegrees);
            var line = (RectTransform)_markTemplate.transform.parent;
            while (_marks.Count < marks.Count)
                _marks.Add(Instantiate(_markTemplate, line));

            for (int i = 0; i < _marks.Count; i++) {
                bool isUsed = i < marks.Count;
                if (_marks[i].gameObject.activeSelf != isUsed)
                    _marks[i].gameObject.SetActive(isUsed);
                if (isUsed == false)
                    continue;

                KindLook look = LookOf(marks[i].Kind);
                _marks[i].Show(marks[i], look.Icon, look.Color, line.rect.width * 0.5f);
            }
        }

        private KindLook LookOf(CompassMarkKind kind) {
            foreach (KindLook look in _looks)
                if (look.Kind == kind)
                    return look;

            return default;
        }
    }
}
