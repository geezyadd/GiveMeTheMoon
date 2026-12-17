using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Builds the mesh of the light shafts coming out of an asteroid's cracks: along every grown line, a box every
    // spacing, from a little under the surface out along its normal, widening toward its tip. A box is its four sides
    // only (uv.x across a side, uv.y from the crack to the tip), so AsteroidLightShaft fades it into a soft volume.
    // A shaft flies out of the rock instead of popping up: every vertex also carries its box's base (uv1) and when its
    // length last changed with the share of it shown then (uv2), and the shader grows the box from there. A shaft keeps
    // its key (crack, line, place on the line) between builds, so only a new or longer one flies out again.
    public sealed class DiveAsteroidShaftMesh {
        private const float TIP_WIDENING = 1.8f;
        private const float LEAST_LENGTH_SHARE = 0.55f;

        private readonly List<Vector3> _vertices = new();
        private readonly List<Vector3> _normals = new();
        private readonly List<Vector2> _uvs = new();
        private readonly List<Vector3> _bases = new();
        private readonly List<Vector2> _growths = new();
        private readonly List<int> _triangles = new();
        private readonly Dictionary<long, ShaftState> _states = new();

        private float _now;
        private float _flySeconds;

        private struct ShaftState {
            public float Length;
            public float ChangeTime;
            public float StartShare;
        }

        public void Build(Mesh mesh, IReadOnlyList<DiveAsteroidCrackPattern> patterns, IReadOnlyList<float> growths,
                          float spacing, float length, float width, float sink, float now, float flySeconds) {
            _now = now;
            _flySeconds = Mathf.Max(flySeconds, 0.0001f);
            _vertices.Clear();
            _normals.Clear();
            _uvs.Clear();
            _bases.Clear();
            _growths.Clear();
            _triangles.Clear();
            for (int i = 0; i < patterns.Count; i++) {
                if (patterns[i] == null || growths[i] <= 0f)
                    continue;
                int seed = i * 7919;
                IReadOnlyList<List<DiveAsteroidCrackPoint>> lines = patterns[i].Lines;
                for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
                    AddLine(lines[lineIndex], growths[i], spacing, length * Mathf.Sqrt(growths[i]), width, sink, ref seed,
                        ((long)i << 40) | ((long)lineIndex << 20));
            }

            mesh.Clear();
            mesh.SetVertices(_vertices);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.SetUVs(1, _bases);
            mesh.SetUVs(2, _growths);
            mesh.SetTriangles(_triangles, 0);
            mesh.RecalculateBounds();
        }

        private void AddLine(List<DiveAsteroidCrackPoint> line, float growth, float spacing, float length, float width,
                             float sink, ref int seed, long lineKey) {
            float walked = spacing * 0.5f;
            int place = 0;
            for (int i = 1; i < line.Count; i++) {
                DiveAsteroidCrackPoint from = line[i - 1];
                DiveAsteroidCrackPoint to = line[i];
                if (from.Share >= growth)
                    return;

                Vector3 way = to.Point - from.Point;
                float stepLength = way.magnitude;
                if (stepLength <= 0f)
                    continue;

                while (walked <= stepLength) {
                    float t = walked / stepLength;
                    float share = Mathf.Lerp(from.Share, to.Share, t);
                    if (share > growth)
                        return;

                    seed++;
                    float shaftLength = length * Mathf.Lerp(LEAST_LENGTH_SHARE, 1f, Hash(seed));
                    ShaftState state = Track(lineKey | (uint)place++, shaftLength);
                    AddShaft(Vector3.Lerp(from.Point, to.Point, t), Vector3.Slerp(from.Normal, to.Normal, t).normalized,
                        way, shaftLength, width, sink, new Vector2(state.ChangeTime, state.StartShare));
                    walked += spacing;
                }
                walked -= stepLength;
            }
        }

        // A new shaft flies out from nothing; one whose length changed flies on from what it shows now.
        private ShaftState Track(long key, float length) {
            if (_states.TryGetValue(key, out ShaftState state) == false) {
                state = new ShaftState { Length = length, ChangeTime = _now, StartShare = 0f };
                _states[key] = state;
                return state;
            }
            if (Mathf.Abs(state.Length - length) <= state.Length * 0.01f)
                return state;

            float shown = state.Length * Shown(state);
            state = new ShaftState {
                Length = length, ChangeTime = _now, StartShare = length > 0f ? Mathf.Clamp01(shown / length) : 1f
            };
            _states[key] = state;
            return state;
        }

        // The share of its length a shaft shows now; the shader eases it the same way.
        private float Shown(ShaftState state) {
            float t = Mathf.Clamp01((_now - state.ChangeTime) / _flySeconds);
            float eased = 1f - (1f - t) * (1f - t) * (1f - t);
            return Mathf.Lerp(state.StartShare, 1f, eased);
        }

        private void AddShaft(Vector3 point, Vector3 normal, Vector3 along, float length, float width, float sink,
                              Vector2 growth) {
            Vector3 side = Vector3.Cross(normal, along).normalized;
            if (side.sqrMagnitude <= 0f)
                return;
            Vector3 other = Vector3.Cross(normal, side).normalized;

            Vector3 bottom = point - normal * sink;
            Vector3 top = point + normal * length;
            float half = width * 0.5f;
            int first = _vertices.Count;
            AddSide(bottom, top, side, other, half);
            AddSide(bottom, top, -side, -other, half);
            AddSide(bottom, top, other, -side, half);
            AddSide(bottom, top, -other, side, half);
            for (int i = first; i < _vertices.Count; i++) {
                _bases.Add(bottom);
                _growths.Add(growth);
            }
        }

        // One side of a box: faces out along its normal, spans across along the other axis.
        private void AddSide(Vector3 bottom, Vector3 top, Vector3 normal, Vector3 across, float half) {
            int first = _vertices.Count;
            float tip = half * TIP_WIDENING;
            _vertices.Add(bottom + normal * half - across * half);
            _vertices.Add(bottom + normal * half + across * half);
            _vertices.Add(top + normal * tip - across * tip);
            _vertices.Add(top + normal * tip + across * tip);
            for (int i = 0; i < 4; i++)
                _normals.Add(normal);
            _uvs.Add(new Vector2(0f, 0f));
            _uvs.Add(new Vector2(1f, 0f));
            _uvs.Add(new Vector2(0f, 1f));
            _uvs.Add(new Vector2(1f, 1f));
            _triangles.Add(first);
            _triangles.Add(first + 2);
            _triangles.Add(first + 1);
            _triangles.Add(first + 1);
            _triangles.Add(first + 2);
            _triangles.Add(first + 3);
        }

        // 0..1, the same on every peer for the same seed.
        private static float Hash(int seed) {
            uint value = (uint)seed * 2654435761u;
            value ^= value >> 15;
            value *= 2246822519u;
            value ^= value >> 13;
            return (value & 0xFFFFFF) / (float)0xFFFFFF;
        }
    }
}
