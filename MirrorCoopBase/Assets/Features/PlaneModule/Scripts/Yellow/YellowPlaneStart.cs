using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // One of the ways the yellow plane may begin its flight: from where and which way, before it bends to its goal.
    public readonly struct YellowPlaneStart {
        private const int Headings = 12;
        // It does not leave its circle where it flies nearly straight away from its goal, degrees off the way there.
        private const float LeaveSpread = 150f;
        private const float PassStraightMeters = 30f;

        public readonly Vector3 Place;
        public readonly Vector3 Heading;
        // It flies on straight this far first.
        public readonly float StraightMeters;
        // It appears this long before the place.
        public readonly float MetersBefore;
        // Within this far of the place it keeps to its line, so that the ropes reach it.
        public readonly float HeldMeters;
        // The point of the circle it leaves from; -1: it appears out of nowhere.
        public readonly int CirclePoint;

        private YellowPlaneStart(Vector3 place, Vector3 heading, float straightMeters, float metersBefore, float heldMeters, int circlePoint) {
            Place = place;
            Heading = heading;
            StraightMeters = straightMeters;
            MetersBefore = metersBefore;
            HeldMeters = heldMeters;
            CirclePoint = circlePoint;
        }

        // Past the shop's platform, which is to the left of the way, so the side it passes on is to the right of the heading. The share
        // (0 to 1) says which of the headings comes first.
        public static IEnumerable<YellowPlaneStart> PastPlatform(Vector3 center, YellowPlaneSettings settings, float firstShare) =>
            Shares(firstShare).Select(share => {
                Quaternion turn = Quaternion.Euler(0f, settings.PassSide - 90f + Spread(settings, share), 0f);
                return new YellowPlaneStart(center + turn * new Vector3(settings.PassDistance, settings.PassHeight, 0f), turn * Vector3.forward,
                    PassStraightMeters, settings.MetersBefore, PassStraightMeters, -1);
            });

        // Straight to the island, from the side away from the shop.
        public static IEnumerable<YellowPlaneStart> ToIsland(Vector3 island, Vector3 platform, YellowPlaneSettings settings, float firstShare) {
            Vector3 away = new Vector3(island.x - platform.x, 0f, island.z - platform.z).normalized;
            return Shares(firstShare).Select(share => {
                Vector3 outward = Quaternion.Euler(0f, Spread(settings, share), 0f) * away;
                return new YellowPlaneStart(island + outward * settings.MetersBefore, -outward, 0f, 0f, 0f, -1);
            });
        }

        // Off the circle, the soonest place first: the riders wait to be off. One point is left for the time the way is looked for: a
        // place missed by then would cost a whole round.
        public static IEnumerable<YellowPlaneStart> OffCircle(YellowPlaneCircle circle, Vector3 goal, float shareFlown) =>
            Enumerable.Range(YellowPlaneCircle.SoonestLeave(shareFlown) + 1, YellowPlaneCircle.Points)
                .Select(point => point % YellowPlaneCircle.Points)
                .Where(point => Vector3.Angle(circle.HeadingAt(point), Vector3.ProjectOnPlane(goal - circle.PointAt(point), Vector3.up)) <= LeaveSpread)
                .Select(point => new YellowPlaneStart(circle.PointAt(point), circle.HeadingAt(point), 0f, 0f, 0f, point));

        private static IEnumerable<float> Shares(float first) =>
            Enumerable.Range(0, Headings).Select(i => Mathf.Repeat(first + i / (float)Headings, 1f));

        private static float Spread(YellowPlaneSettings settings, float share) =>
            Mathf.Lerp(-settings.PassSideSpread, settings.PassSideSpread, share);
    }
}
