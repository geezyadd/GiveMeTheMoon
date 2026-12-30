using UnityEngine;

namespace Features.CompassModule {
    // Where things stand on the compass line. All platforms share one up, so the line shows the turn around it and the height
    // is told apart by an arrow.
    public static class CompassRule {
        // Looking steeper than this share of the view's forward along the ground, the turn is read from the view's right side.
        private const float LEAST_LEVEL = 0.2f;

        // Degrees clockwise from the world's forward. Straight up or down the view has no forward along the ground, but its right side still
        // tells the turn; with neither (rolled in a plane) the last heading stays.
        public static float Heading(Vector3 viewForward, Vector3 viewRight, float lastHeading) {
            if (IsLevelEnough(viewForward))
                return Bearing(viewForward);

            Vector3 ahead = Vector3.Cross(viewRight, Vector3.up);
            return IsLevelEnough(ahead) ? Bearing(ahead) : lastHeading;
        }

        public static CompassMark Mark(CompassTarget target, Vector3 player, float heading, CompassConfiguration configuration) =>
            Mark(target, player, heading, configuration.HalfSpanDegrees, configuration.HeightArrowDegrees, configuration.OverheadDegrees);

        public static CompassMark Mark(CompassTarget target, Vector3 player, float heading, float halfSpanDegrees,
                                       float heightArrowDegrees, Vector2 overheadDegrees) {
            Vector3 way = target.Position - player;
            float steepness = Mathf.Atan2(way.y, new Vector2(way.x, way.z).magnitude) * Mathf.Rad2Deg;
            float side = Mathf.DeltaAngle(heading, Bearing(way));
            side *= 1f - Mathf.InverseLerp(overheadDegrees.x, overheadDegrees.y, Mathf.Abs(steepness));
            return new CompassMark(target.Kind, Mathf.Clamp(side / halfSpanDegrees, -1f, 1f), Mathf.Abs(side) > halfSpanDegrees,
                Mathf.RoundToInt(way.magnitude), HeightOf(steepness, heightArrowDegrees));
        }

        private static CompassHeight HeightOf(float steepness, float heightArrowDegrees) {
            if (Mathf.Abs(steepness) < heightArrowDegrees)
                return CompassHeight.Level;

            return steepness > 0f ? CompassHeight.Above : CompassHeight.Below;
        }

        private static bool IsLevelEnough(Vector3 direction) =>
            new Vector2(direction.x, direction.z).magnitude > LEAST_LEVEL;

        private static float Bearing(Vector3 direction) =>
            Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
    }
}
