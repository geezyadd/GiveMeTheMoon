using UnityEngine;
using UnityEngine.UI;

namespace Features.CompassModule.UI {
    // The compass line's ticks as one mesh: they slide as the player turns and fade out toward both ends.
    public sealed class CompassTicksGraphic : MaskableGraphic {
        [SerializeField, Range(1f, 90f)] private float _stepDegrees = 15f;
        [Tooltip("Every so many ticks one is as high as the rect; the others are lower.")]
        [SerializeField, Min(1)] private int _highEvery = 3;
        [SerializeField, Range(0f, 1f)] private float _lowShare = 0.5f;
        [SerializeField, Min(0.5f)] private float _thickness = 2f;
        [Tooltip("The share of the half line from which the ticks fade toward its end.")]
        [SerializeField, Range(0f, 0.99f)] private float _fadeFrom = 0.55f;

        private float _heading;
        private float _halfSpanDegrees = 90f;

        public void SetHeading(float heading, float halfSpanDegrees) {
            if (_heading.Equals(heading) && _halfSpanDegrees.Equals(halfSpanDegrees))
                return;

            _heading = heading;
            _halfSpanDegrees = halfSpanDegrees;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertices) {
            vertices.Clear();
            Rect rect = rectTransform.rect;
            int first = Mathf.CeilToInt((_heading - _halfSpanDegrees) / _stepDegrees);
            int last = Mathf.FloorToInt((_heading + _halfSpanDegrees) / _stepDegrees);
            for (int i = first; i <= last; i++) {
                float place = (i * _stepDegrees - _heading) / _halfSpanDegrees;
                float height = rect.height * (i % _highEvery == 0 ? 1f : _lowShare);
                AddTick(vertices, new Vector2(rect.center.x + place * rect.width * 0.5f, rect.center.y), height,
                    1f - Mathf.InverseLerp(_fadeFrom, 1f, Mathf.Abs(place)));
            }
        }

        private void AddTick(VertexHelper vertices, Vector2 centre, float height, float alpha) {
            Color32 tint = new Color(color.r, color.g, color.b, color.a * alpha);
            var half = new Vector2(_thickness * 0.5f, height * 0.5f);
            int first = vertices.currentVertCount;
            vertices.AddVert(centre + new Vector2(-half.x, -half.y), tint, Vector2.zero);
            vertices.AddVert(centre + new Vector2(-half.x, half.y), tint, Vector2.zero);
            vertices.AddVert(centre + new Vector2(half.x, half.y), tint, Vector2.zero);
            vertices.AddVert(centre + new Vector2(half.x, -half.y), tint, Vector2.zero);
            vertices.AddTriangle(first, first + 1, first + 2);
            vertices.AddTriangle(first, first + 2, first + 3);
        }
    }
}
