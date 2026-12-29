using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // The way of the yellow plane's first flight: straight past the shop's platform, far off and fast, only to be seen and to leave the
    // note. The line with the fewest things in the way.
    public static class YellowPlaneIntro {
        private const int Headings = 12;
        private const float PointMeters = 20f;
        private static readonly float[] Higher = { 0f, 15f, 30f };

        // One heading after another and the best line so far each time, so that the caller can spread it over frames; it is over
        // with the first free one. The share (0 to 1) says which heading comes first.
        public static IEnumerable<Vector3[]> Search(Vector3 center, YellowPlaneSettings settings, Func<Vector3, float, bool> isBlocked, float firstShare) {
            Vector3[] best = null;
            int fewest = int.MaxValue;
            for (int i = 0; i < Headings; i++) {
                float share = Mathf.Repeat(firstShare + i / (float)Headings, 1f);
                foreach (float higher in Higher) {
                    Vector3[] line = Line(center, settings, share, higher);
                    int blocked = line.Count(point => isBlocked(point, settings.LeastRoom));
                    if (blocked >= fewest)
                        continue;

                    best = line;
                    fewest = blocked;
                }

                yield return best;
                if (fewest == 0)
                    yield break;
            }
        }

        // The platform is to the left of the way, as on its later flights.
        private static Vector3[] Line(Vector3 center, YellowPlaneSettings settings, float share, float higher) {
            Quaternion turn = Quaternion.Euler(0f, settings.PassSide - 90f + Mathf.Lerp(-settings.PassSideSpread, settings.PassSideSpread, share), 0f);
            Vector3 nearest = center + turn * new Vector3(settings.IntroDistance, settings.IntroHeight + higher, 0f);
            int before = Mathf.CeilToInt(settings.IntroReach / PointMeters);
            return Enumerable.Range(-before, 2 * before + 1).Select(i => nearest + turn * Vector3.forward * (i * PointMeters)).ToArray();
        }
    }
}
