using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The smooth way along the points (a cubic B-spline: it cuts the corners and has no kinks), flown at an even speed, with
    // the plane leaning into its turns. It may end in a circle that goes on and on.
    public sealed class YellowPlaneRoute {
        public const int FewestPoints = 4;
        private const int StepsPerPoint = 10;
        // The turn is taken from this much of the way before and after, metres: that smooths the lean.
        private const float TurnReach = 9f;

        private readonly Vector3[] _places;
        private readonly float[] _lengths;

        public float Length => _lengths[_lengths.Length - 1];
        // Where its circle begins; without one, its end.
        public float CircleStart { get; }
        public float CircleLength => Length - CircleStart;
        public bool IsEndless => CircleLength > 0f;

        public YellowPlaneRoute(Vector3[] points, int circlePoints = 0) {
            int spans = points.Length - 3;
            _places = new Vector3[spans * StepsPerPoint + 1];
            _lengths = new float[_places.Length];
            for (int i = 0; i < _places.Length; i++) {
                int span = Mathf.Min(i / StepsPerPoint, spans - 1);
                _places[i] = Bend(points, span, (i - span * StepsPerPoint) / (float)StepsPerPoint);
                if (i > 0)
                    _lengths[i] = _lengths[i - 1] + Vector3.Distance(_places[i - 1], _places[i]);
            }

            CircleStart = _lengths[(spans - circlePoints) * StepsPerPoint];
        }

        public Pose PoseAt(float meters, YellowPlaneSettings settings, float flownBefore = 0f) {
            Vector3 direction = DirectionAt(meters);
            Vector3 before = DirectionAt(meters - TurnReach);
            Vector3 after = DirectionAt(meters + TurnReach);
            float turn = Vector3.SignedAngle(Flat(before), Flat(after), Vector3.up) / (2f * TurnReach);
            float lean = Mathf.Clamp(-turn * settings.Speed * settings.LeanPerTurnSpeed, -settings.MostLean, settings.MostLean);
            float sway = Mathf.Sin((meters + flownBefore) / settings.Speed / settings.SwaySeconds * 2f * Mathf.PI) * settings.SwayDegrees;
            return new Pose(PlaceAt(meters), Quaternion.LookRotation(direction) * Quaternion.Euler(0f, 0f, lean + sway));
        }

        public Vector3 DirectionAt(float meters) {
            const float reach = 1f;
            float at = IsEndless ? Mathf.Max(meters, reach) : Mathf.Clamp(meters, reach, Length - reach);
            return (PlaceAt(at + reach) - PlaceAt(at - reach)).normalized;
        }

        public Vector3 PlaceAt(float meters) {
            if (IsEndless && meters > CircleStart)
                meters = CircleStart + Mathf.Repeat(meters - CircleStart, CircleLength);
            int next = System.Array.BinarySearch(_lengths, Mathf.Clamp(meters, 0f, Length));
            if (next >= 0)
                return _places[next];

            next = ~next;
            float share = Mathf.InverseLerp(_lengths[next - 1], _lengths[next], meters);
            return Vector3.Lerp(_places[next - 1], _places[next], share);
        }

        private static Vector3 Flat(Vector3 direction) =>
            new(direction.x, 0f, direction.z);

        private static Vector3 Bend(Vector3[] points, int span, float share) {
            float square = share * share;
            float cube = square * share;
            return ((1f - 3f * share + 3f * square - cube) * points[span] + (4f - 6f * square + 3f * cube) * points[span + 1]
                + (1f + 3f * share + 3f * square - 3f * cube) * points[span + 2] + cube * points[span + 3]) / 6f;
        }
    }
}
