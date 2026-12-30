using System.Collections.Generic;
using UnityEngine;

namespace Features.GrappleModule {
    // The way a player flies up round a platform's edge onto its floor: straight pieces with rounded corners, how fast the
    // body may fly at each place of it to make the turns ahead, and how far along it the body is.
    public sealed class VaultPath {
        private const int CornerSamples = 8;
        private const float MaxSpeed = 1000f;

        private readonly List<Vector3> _points = new();
        private readonly List<float> _lengths = new();
        private readonly List<float> _speeds = new();
        private float _crestLength;

        public float Travelled { get; private set; }
        public float Length => _lengths.Count > 0 ? _lengths[_lengths.Count - 1] : 0f;
        // The crest is the highest corner, right over the edge.
        public bool IsPastCrest => Travelled >= _crestLength;

        public void Build(IReadOnlyList<Vector3> corners, int crestCorner, float cornerRadius, float crestSpeed,
            float braking, float turnAcceleration) {
            _points.Clear();
            _lengths.Clear();
            Travelled = 0f;
            Add(corners[0]);
            for (int i = 1; i < corners.Count - 1; i++) {
                AddCorner(corners[i - 1], corners[i], corners[i + 1], cornerRadius);
                if (i == crestCorner)
                    _crestLength = _lengths[_lengths.Count - 1 - CornerSamples / 2];
            }

            Add(corners[corners.Count - 1]);
            LimitSpeeds(crestSpeed, braking, turnAcceleration);
        }

        // The fastest the body may fly where it is now.
        public float AllowedSpeed() {
            for (int i = 1; i < _points.Count; i++)
                if (Travelled <= _lengths[i])
                    // Under an even braking the square of the speed falls evenly along the way.
                    return Mathf.Sqrt(Mathf.Lerp(_speeds[i - 1] * _speeds[i - 1], _speeds[i] * _speeds[i],
                        Mathf.InverseLerp(_lengths[i - 1], _lengths[i], Travelled)));

            return _speeds[_speeds.Count - 1];
        }

        public float DistanceFrom(Vector3 position) =>
            Vector3.Distance(position, PointAt(Travelled));

        // Moves on to the place on the way nearest to the body, never back and at most this far at once.
        public void Advance(Vector3 position, float maxStep) {
            float nearest = float.PositiveInfinity;
            float best = Travelled;
            for (int i = 1; i < _points.Count; i++) {
                if (_lengths[i] < Travelled || _lengths[i - 1] > Travelled + maxStep)
                    continue;

                Vector3 piece = _points[i] - _points[i - 1];
                float pieceLength = _lengths[i] - _lengths[i - 1];
                float along = Mathf.Clamp(Vector3.Dot(position - _points[i - 1], piece / pieceLength), 0f, pieceLength);
                float travelled = Mathf.Clamp(_lengths[i - 1] + along, Travelled, Travelled + maxStep);
                float distance = (PointAt(travelled) - position).sqrMagnitude;
                if (distance >= nearest)
                    continue;

                nearest = distance;
                best = travelled;
            }

            Travelled = best;
        }

        public Vector3 PointAt(float length) {
            for (int i = 1; i < _points.Count; i++)
                if (length <= _lengths[i])
                    return Vector3.Lerp(_points[i - 1], _points[i],
                        Mathf.InverseLerp(_lengths[i - 1], _lengths[i], length));

            return _points[_points.Count - 1];
        }

        // From the end back: no faster than each turn can be flown, and never more than can be braked before the next one.
        private void LimitSpeeds(float crestSpeed, float braking, float turnAcceleration) {
            _speeds.Clear();
            for (int i = 0; i < _points.Count; i++)
                _speeds.Add(_lengths[i] >= _crestLength ? crestSpeed : TurnSpeed(i, turnAcceleration));

            for (int i = _points.Count - 2; i >= 0; i--) {
                float piece = _lengths[i + 1] - _lengths[i];
                _speeds[i] = Mathf.Min(_speeds[i], Mathf.Sqrt(_speeds[i + 1] * _speeds[i + 1] + 2f * braking * piece));
            }
        }

        private float TurnSpeed(int index, float turnAcceleration) {
            if (index == 0 || index == _points.Count - 1)
                return MaxSpeed;

            float turn = Vector3.Angle(_points[index] - _points[index - 1], _points[index + 1] - _points[index])
                         * Mathf.Deg2Rad;
            float length = Mathf.Max((_lengths[index + 1] - _lengths[index - 1]) * 0.5f, 0.05f);
            return turn > 0.001f ? Mathf.Min(Mathf.Sqrt(turnAcceleration * length / turn), MaxSpeed) : MaxSpeed;
        }

        private void AddCorner(Vector3 from, Vector3 corner, Vector3 to, float radius) {
            float cut = Mathf.Min(radius, Vector3.Distance(from, corner) * 0.5f, Vector3.Distance(corner, to) * 0.5f);
            Vector3 start = Vector3.MoveTowards(corner, from, cut);
            Vector3 end = Vector3.MoveTowards(corner, to, cut);
            for (int i = 0; i <= CornerSamples; i++) {
                float share = (float)i / CornerSamples;
                Add(Vector3.Lerp(Vector3.Lerp(start, corner, share), Vector3.Lerp(corner, end, share), share));
            }
        }

        // Points right on each other keep a tiny piece between them, so no piece has a zero length.
        private void Add(Vector3 point) {
            float length = _points.Count > 0
                ? Length + Mathf.Max(Vector3.Distance(_points[_points.Count - 1], point), 0.0001f)
                : 0f;
            _points.Add(point);
            _lengths.Add(length);
        }
    }
}
