using UnityEngine;
using UnityEngine.UI;

namespace Features.GrappleModule.UI {
    // Four arcs around the rect's centre (right, up, left, down) with round ends, drawn as a mesh with soft edges, so they
    // can change their length at one and the same thickness. Sizes are in the canvas's units.
    public sealed class GrappleReachArcsGraphic : MaskableGraphic {
        private const int ARCS = 4;
        private const int CAP_STEPS = 6;
        private const int BODY_STEPS = 10;
        private const int VERTICES_IN_STEP = 4;

        [Tooltip("From the centre to the middle of the arcs' line.")]
        [SerializeField, Min(0f)] private float _radius = 24.8f;
        [SerializeField, Min(0f)] private float _thickness = 3.6f;

        private float _halfDegrees;
        private float _offset;

        // Half Degrees: how far each arc reaches to both sides of its middle. Offset: how far it stands out from its place.
        public void SetArcs(float halfDegrees, float offset) {
            if (_halfDegrees.Equals(halfDegrees) && _offset.Equals(offset))
                return;

            _halfDegrees = halfDegrees;
            _offset = offset;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vertices) {
            vertices.Clear();
            // The soft edge is one pixel of the screen wide, half of it inside the line.
            float soft = canvas != null && canvas.scaleFactor > 0f ? 0.5f / canvas.scaleFactor : 0.5f;
            Vector2 centre = rectTransform.rect.center;
            for (int i = 0; i < ARCS; i++)
                AddArc(vertices, centre, i * 360f / ARCS, soft);
        }

        // Steps along the line from one tip to the other: each has the soft and the full edge on the outer and the inner side.
        private void AddArc(VertexHelper vertices, Vector2 centre, float middleDegrees, float soft) {
            centre += Direction(middleDegrees) * _offset;
            int steps = CAP_STEPS * 2 + BODY_STEPS;
            for (int i = 0; i <= steps; i++) {
                // The edge's own direction: straight across in the body, turning to the tip in the round ends.
                float tip = 0f;
                if (i < CAP_STEPS)
                    tip = -90f * (CAP_STEPS - i) / CAP_STEPS;
                else if (i > CAP_STEPS + BODY_STEPS)
                    tip = 90f * (i - CAP_STEPS - BODY_STEPS) / CAP_STEPS;

                float along = Mathf.Clamp01((i - CAP_STEPS) / (float)BODY_STEPS) * 2f - 1f;
                float degrees = middleDegrees + along * _halfDegrees;
                Vector2 across = Direction(degrees);
                var forward = new Vector2(-across.y, across.x);
                Vector2 point = centre + across * _radius;
                float sin = Mathf.Sin(tip * Mathf.Deg2Rad);
                float cos = Mathf.Cos(tip * Mathf.Deg2Rad);
                AddStep(vertices, point, forward * sin + across * cos, forward * sin - across * cos, soft, i > 0);
            }
        }

        private void AddStep(VertexHelper vertices, Vector2 point, Vector2 outer, Vector2 inner, float soft, bool isJoined) {
            Color clear = color;
            clear.a = 0f;
            float full = Mathf.Max(0f, _thickness * 0.5f - soft);
            float edge = _thickness * 0.5f + soft;
            int first = vertices.currentVertCount;
            vertices.AddVert(point + outer * edge, clear, Vector2.zero);
            vertices.AddVert(point + outer * full, color, Vector2.zero);
            vertices.AddVert(point + inner * full, color, Vector2.zero);
            vertices.AddVert(point + inner * edge, clear, Vector2.zero);
            if (isJoined == false)
                return;

            for (int i = first; i < first + VERTICES_IN_STEP - 1; i++) {
                vertices.AddTriangle(i - VERTICES_IN_STEP, i, i + 1);
                vertices.AddTriangle(i - VERTICES_IN_STEP, i + 1, i + 1 - VERTICES_IN_STEP);
            }
        }

        private static Vector2 Direction(float degrees) =>
            new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad));
    }
}
