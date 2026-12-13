using UnityEngine;

namespace Features.WatcherModule.Core {
    // The next point on a flight that never goes through the hull (ship space). A clear straight line goes straight to
    // the goal. Otherwise: from under the hull out to its nearest side; from over the deck out toward the goal; to a
    // goal over the deck (the parcel) up past the deck plus the clearance, across, then down onto it; between two
    // places beside the hull the shortest way round its corners (the margin off its box).
    public sealed class WatcherPathRule : IWatcherPathRule {
        // The solid box is grown by this for the straight-line test, so a line grazing the hull counts as blocked.
        private const float SEGMENT_SKIN = 0.15f;
        // A climb counts as done this close below its height, meters.
        private const float CLIMB_TOLERANCE = 0.5f;
        // How far past the footprint's side an exit point lies, as a share of the margin.
        private const float EXIT_SHARE = 1f;
        // A corner this close counts as reached: the next point of the way round is taken from there.
        private const float CORNER_REACHED_DISTANCE = 0.5f;
        private const float EPSILON = 0.0001f;

        private static readonly Vector2[] _cornerSigns = { new(1f, 1f), new(1f, -1f), new(-1f, 1f), new(-1f, -1f) };

        public WatcherWaypoint NextWaypoint(Vector3 position, Vector3 goal, in WatcherHullObstacle hull, float margin, float clearance) {
            Vector3 solid = hull.HalfExtents + Vector3.one * SEGMENT_SKIN;
            if (SegmentHitsBox(position, goal, hull.Center, solid) == false)
                return new WatcherWaypoint(goal, true);

            bool isOverFootprint = IsInFootprint(position, hull.Center, solid);
            if (isOverFootprint && position.y < hull.Top + SEGMENT_SKIN)
                return new WatcherWaypoint(ExitSideways(position, hull, margin), false);

            if (isOverFootprint)
                return new WatcherWaypoint(ExitToward(position, goal, hull, margin), false);

            if (IsInFootprint(goal, hull.Center, solid))
                return new WatcherWaypoint(OverTheTop(position, goal, hull, margin, clearance), false);

            return new WatcherWaypoint(AroundTheSide(position, goal, hull, margin, clearance), false);
        }

        public static bool SegmentHitsBox(Vector3 from, Vector3 to, Vector3 center, Vector3 halfExtents) {
            Vector3 delta = to - from;
            float enter = 0f;
            float exit = 1f;
            for (int axis = 0; axis < 3; axis++) {
                if (ClipAxis(from[axis] - center[axis], delta[axis], halfExtents[axis], ref enter, ref exit) == false)
                    return false;
            }

            return true;
        }

        private static bool SegmentHitsRect(Vector2 from, Vector2 to, Vector2 center, Vector2 halfExtents) {
            Vector2 delta = to - from;
            float enter = 0f;
            float exit = 1f;
            return ClipAxis(from.x - center.x, delta.x, halfExtents.x, ref enter, ref exit)
                   && ClipAxis(from.y - center.y, delta.y, halfExtents.y, ref enter, ref exit);
        }

        // One slab of the slab test: narrows [enter, exit] to where the segment is within the slab.
        private static bool ClipAxis(float origin, float direction, float halfExtent, ref float enter, ref float exit) {
            if (Mathf.Abs(direction) < EPSILON)
                return Mathf.Abs(origin) <= halfExtent;

            float near = (-halfExtent - origin) / direction;
            float far = (halfExtent - origin) / direction;
            if (near > far)
                (near, far) = (far, near);

            enter = Mathf.Max(enter, near);
            exit = Mathf.Min(exit, far);
            return enter <= exit;
        }

        private static bool IsInFootprint(Vector3 point, Vector3 center, Vector3 halfExtents) =>
            Mathf.Abs(point.x - center.x) < halfExtents.x && Mathf.Abs(point.z - center.z) < halfExtents.z;

        // Under the hull: straight out to the nearest side, at the same height.
        private static Vector3 ExitSideways(Vector3 position, in WatcherHullObstacle hull, float margin) {
            Vector3 center = hull.Center;
            float outX = hull.HalfExtents.x + margin * EXIT_SHARE;
            float outZ = hull.HalfExtents.z + margin * EXIT_SHARE;
            float toRight = center.x + outX - position.x;
            float toLeft = position.x - (center.x - outX);
            float toFront = center.z + outZ - position.z;
            float toBack = position.z - (center.z - outZ);
            float nearest = Mathf.Min(Mathf.Min(toRight, toLeft), Mathf.Min(toFront, toBack));
            if (Mathf.Approximately(nearest, toRight))
                return new Vector3(center.x + outX, position.y, position.z);
            if (Mathf.Approximately(nearest, toLeft))
                return new Vector3(center.x - outX, position.y, position.z);
            if (Mathf.Approximately(nearest, toFront))
                return new Vector3(position.x, position.y, center.z + outZ);

            return new Vector3(position.x, position.y, center.z - outZ);
        }

        // Over the deck: out past the side that faces the goal, at least the margin above the deck.
        private static Vector3 ExitToward(Vector3 position, Vector3 goal, in WatcherHullObstacle hull, float margin) {
            Vector2 direction = new(goal.x - position.x, goal.z - position.z);
            if (direction.sqrMagnitude < EPSILON)
                direction = new Vector2(position.x - hull.Center.x, position.z - hull.Center.z);
            if (direction.sqrMagnitude < EPSILON)
                direction = Vector2.up;

            direction.Normalize();
            Vector2 half = new(hull.HalfExtents.x + margin, hull.HalfExtents.z + margin);
            float distance = ExitDistance(new Vector2(position.x - hull.Center.x, position.z - hull.Center.z), direction, half);
            Vector2 exit = new Vector2(position.x, position.z) + direction * distance;
            return new Vector3(exit.x, Mathf.Max(position.y, hull.Top + margin), exit.y);
        }

        // How far along the direction a point inside the rectangle leaves it.
        private static float ExitDistance(Vector2 offset, Vector2 direction, Vector2 half) {
            float distance = float.MaxValue;
            if (Mathf.Abs(direction.x) > EPSILON)
                distance = Mathf.Min(distance, ((direction.x > 0f ? half.x : -half.x) - offset.x) / direction.x);
            if (Mathf.Abs(direction.y) > EPSILON)
                distance = Mathf.Min(distance, ((direction.y > 0f ? half.y : -half.y) - offset.y) / direction.y);

            return Mathf.Max(0f, distance);
        }

        // To a goal over the deck: climb beside the hull past the clearance, then across to over the goal.
        private static Vector3 OverTheTop(Vector3 position, Vector3 goal, in WatcherHullObstacle hull, float margin, float clearance) {
            float cruiseHeight = hull.Top + clearance;
            if (position.y >= cruiseHeight - CLIMB_TOLERANCE)
                return new Vector3(goal.x, cruiseHeight, goal.z);

            Vector3 climb = new(position.x, cruiseHeight, position.z);
            Vector3 inflated = hull.HalfExtents + Vector3.one * margin;
            return IsInFootprint(climb, hull.Center, inflated) ? ExitSideways(climb, hull, margin) : climb;
        }

        // Both beside the hull: the shortest way round the margin's box, through one corner or two neighbouring ones
        // (enough round a box); the next corner on it, or the one after when it is reached.
        private static Vector3 AroundTheSide(Vector3 position, Vector3 goal, in WatcherHullObstacle hull, float margin, float clearance) {
            Vector2 center = new(hull.Center.x, hull.Center.z);
            Vector2 solidHalf = new(hull.HalfExtents.x + SEGMENT_SKIN, hull.HalfExtents.z + SEGMENT_SKIN);
            Vector2 cornerHalf = new(hull.HalfExtents.x + margin, hull.HalfExtents.z + margin);
            Vector2 from = new(position.x, position.z);
            Vector2 to = new(goal.x, goal.z);
            if (TryFindShortestRound(from, to, center, solidHalf, cornerHalf, out Vector2 first, out Vector2 next) == false)
                return OverTheTop(position, goal, hull, margin, clearance);

            Vector2 corner = (first - from).sqrMagnitude < CORNER_REACHED_DISTANCE * CORNER_REACHED_DISTANCE ? next : first;
            return new Vector3(corner.x, goal.y, corner.y);
        }

        // first: the first corner of the shortest way; next: what comes after it (the second corner or the goal).
        private static bool TryFindShortestRound(Vector2 from, Vector2 to, Vector2 center, Vector2 solidHalf, Vector2 cornerHalf,
                                                 out Vector2 first, out Vector2 next) {
            first = Vector2.zero;
            next = to;
            float bestLength = float.MaxValue;
            for (int i = 0; i < _cornerSigns.Length; i++) {
                Vector2 corner = Corner(i, center, cornerHalf);
                if (IsHidden(from, corner, center, solidHalf))
                    continue;

                float toCorner = Vector2.Distance(from, corner);
                if (IsHidden(corner, to, center, solidHalf) == false && toCorner + Vector2.Distance(corner, to) < bestLength) {
                    bestLength = toCorner + Vector2.Distance(corner, to);
                    first = corner;
                    next = to;
                }

                for (int j = 0; j < _cornerSigns.Length; j++) {
                    if (AreNeighbours(i, j) == false)
                        continue;

                    Vector2 second = Corner(j, center, cornerHalf);
                    float length = toCorner + Vector2.Distance(corner, second) + Vector2.Distance(second, to);
                    if (length >= bestLength || IsHidden(second, to, center, solidHalf))
                        continue;

                    bestLength = length;
                    first = corner;
                    next = second;
                }
            }

            return bestLength < float.MaxValue;
        }

        private static Vector2 Corner(int index, Vector2 center, Vector2 cornerHalf) =>
            center + Vector2.Scale(_cornerSigns[index], cornerHalf);

        // Two corners of one side of the box: their signs differ in one axis only.
        private static bool AreNeighbours(int first, int second) =>
            first != second
            && (Mathf.Approximately(_cornerSigns[first].x, _cornerSigns[second].x) || Mathf.Approximately(_cornerSigns[first].y, _cornerSigns[second].y));

        private static bool IsHidden(Vector2 from, Vector2 to, Vector2 center, Vector2 solidHalf) =>
            SegmentHitsRect(from, to, center, solidHalf);
    }
}
