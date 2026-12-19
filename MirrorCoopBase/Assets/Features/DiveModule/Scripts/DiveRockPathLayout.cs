using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule {
    // Where the rocks of the path go: one after another from the start to the end, winding around the straight line.
    public static class DiveRockPathLayout {
        public static List<Vector3> Build(Vector3 from, Vector3 to, DiveRockPathShape shape, System.Random random) {
            var points = new List<Vector3>();
            float length = Vector3.Distance(from, to);
            Vector3 forward = (to - from).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, forward).normalized;
            Vector3 up = Vector3.Cross(forward, side);
            // A range that is not set must not lay rocks for ever.
            float leastGap = Mathf.Max(1f, shape.Gap.x);
            float mostGap = Mathf.Max(leastGap, shape.Gap.y);
            float distance = 0f;
            while (true) {
                distance += Mathf.Lerp(leastGap, mostGap, (float)random.NextDouble());
                if (distance > length)
                    return points;

                float sway = Mathf.Clamp01(Mathf.Min(distance, length - distance) / shape.StraightEnd);
                points.Add(from + forward * distance
                    + side * (Wave(distance, shape.SideSwayLength) * shape.SideSway * sway)
                    + up * (Wave(distance, shape.HeightSwayLength) * shape.HeightSway * sway));
            }
        }

        private static float Wave(float distance, float length) =>
            Mathf.Sin(distance / length * Mathf.PI * 2f);
    }
}
