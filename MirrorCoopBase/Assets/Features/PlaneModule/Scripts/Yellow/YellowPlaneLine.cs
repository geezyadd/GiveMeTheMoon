using System.Collections.Generic;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The way the yellow plane would fly with nothing in it: straight on from its start, then in one bend to its place
    // beside its goal. Measured in metres from the start.
    public sealed class YellowPlaneLine {
        private const int BendSteps = 200;

        private readonly Vector3 _nearest;
        private readonly Vector3 _heading;
        private readonly float _straightMeters;
        private readonly List<Vector3> _bend = new();
        private readonly List<float> _lengths = new();

        public float EndMeters => _straightMeters + _lengths[_lengths.Count - 1];

        public Vector3 EndPlace => _bend[_bend.Count - 1];
        public Vector3 EndHeading { get; }

        // arriveTurn: it ends flying this much to the right of straight at the goal, degrees, which moves the end round it. isFarSide: on
        // the side of the goal away from the bend.
        public YellowPlaneLine(YellowPlaneStart start, YellowPlaneEnd end, float arriveTurn, bool isFarSide, float distance) {
            _heading = start.Heading;
            _straightMeters = start.StraightMeters;
            _nearest = start.Place;
            Vector3 from = _nearest + _heading * _straightMeters;
            Vector3 toGoal = end.Goal - from;
            EndHeading = Quaternion.Euler(0f, arriveTurn, 0f) * new Vector3(toGoal.x, 0f, toGoal.z).normalized;
            // On the side of the goal the bend comes from.
            float side = Vector3.Dot(toGoal, RightOf(_heading)) > 0f == isFarSide ? 1f : -1f;
            Bend(from, end.Goal + RightOf(EndHeading) * (side * distance) + Vector3.up * end.Height + EndHeading * end.MetersPast);
        }

        public Vector3 PlaceAt(float meters) {
            if (meters <= _straightMeters)
                return _nearest + _heading * meters;
            if (meters >= EndMeters)
                return _bend[_bend.Count - 1] + EndHeading * (meters - EndMeters);

            int next = _lengths.BinarySearch(meters - _straightMeters);
            if (next >= 0)
                return _bend[next];

            next = ~next;
            return Vector3.Lerp(_bend[next - 1], _bend[next],
                Mathf.InverseLerp(_lengths[next - 1], _lengths[next], meters - _straightMeters));
        }

        // To the side of the way, level.
        public Vector3 RightAt(float meters) =>
            RightOf(PlaceAt(meters + 1f) - PlaceAt(meters - 1f));

        private void Bend(Vector3 from, Vector3 end) {
            float pull = Vector3.Distance(from, end);
            Vector3 startPull = _heading * pull;
            Vector3 endPull = EndHeading * pull;
            for (int i = 0; i <= BendSteps; i++) {
                float t = i / (float)BendSteps;
                float square = t * t;
                float cube = square * t;
                _bend.Add((2f * cube - 3f * square + 1f) * from + (cube - 2f * square + t) * startPull
                          + (3f * square - 2f * cube) * end + (cube - square) * endPull);
                _lengths.Add(i == 0 ? 0f : _lengths[i - 1] + Vector3.Distance(_bend[i - 1], _bend[i]));
            }
        }

        private static Vector3 RightOf(Vector3 direction) =>
            new Vector3(direction.z, 0f, -direction.x).normalized;
    }
}
