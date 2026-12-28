using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The circle the yellow plane flies around the island, as points its way bends after (YellowPlaneRoute). The way in joins it at
    // its point 0; the points go on round it, so one past the last is point 0 again.
    public sealed class YellowPlaneCircle {
        public const int Points = 16;
        // The way needs this many points more to be the same curve round after round.
        private const int Overlap = 3;
        // The way bends after its points this far ahead, and every peer hears of the change before it.
        private const int LeavePointsAhead = 3;
        private const float StepDegrees = 360f / Points;

        private readonly Vector3 _center;
        private readonly Vector3 _first;
        private readonly float _direction;

        // It joins the circle where that way ends.
        public YellowPlaneCircle(Vector3 center, Vector3 joinPlace, Vector3 joinHeading) {
            _center = new Vector3(center.x, joinPlace.y, center.z);
            _direction = Vector3.Cross(joinPlace - _center, joinHeading).y > 0f ? 1f : -1f;
            // The smooth way cuts the corners between its points: they lie a little outside.
            _first = (joinPlace - _center) * (3f / (2f + Mathf.Cos(StepDegrees * Mathf.Deg2Rad)));
        }

        public Vector3 PointAt(int point) =>
            _center + Turn(point) * _first;

        public Vector3 HeadingAt(int point) =>
            Turn(point) * Vector3.Cross(Vector3.up * _direction, _first).normalized;

        // The way in, whose last two points are where it joins and one past that, and one round.
        public Vector3[] Join(Vector3[] wayIn) =>
            wayIn.Take(wayIn.Length - 2).Concat(Round(Points + Overlap)).ToArray();

        // The first point it can still leave at; past the last one it is in the next round.
        public static int SoonestLeave(float shareFlown) =>
            Mathf.FloorToInt(shareFlown * Points) + LeavePointsAhead;

        // From point 0 of the round it flies now to the point it leaves at, and the way out, which starts at that point.
        // shareFlown: how much of that round it has flown.
        public Vector3[] Leave(Vector3[] wayOut, int leavePoint, float shareFlown) {
            int soonest = SoonestLeave(shareFlown);
            while (leavePoint < soonest)
                leavePoint += Points;

            return Round(leavePoint).Concat(wayOut).ToArray();
        }

        private IEnumerable<Vector3> Round(int count) =>
            Enumerable.Range(0, count).Select(PointAt);

        private Quaternion Turn(int point) =>
            Quaternion.Euler(0f, point * StepDegrees * _direction, 0f);
    }
}
