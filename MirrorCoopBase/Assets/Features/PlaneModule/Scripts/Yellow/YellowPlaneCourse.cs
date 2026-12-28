using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Lays the yellow plane's way from its start to its goal around what is in it. The way goes from slice to slice across its
    // clear line (YellowPlaneLine), one step to a side at most, and the cheapest one is taken: free first, then with room to spare, then near the line.
    public sealed class YellowPlaneCourse {
        private const float SliceMeters = 14f;
        private const float StepMeters = 6f;
        private const int StepsAside = 8;
        private const int StepsUp = 5;
        private const int Across = StepsAside * 2 + 1;
        private const int Places = Across * (StepsUp * 2 + 1);

        private const float BlockedCost = 1000f;
        private const float TightCost = 6f;
        private const float StepCost = 1f;
        // For a metre off the line; much more off its place where it passes a platform and at its end, so that
        // the ropes reach it and reach the goal from it.
        private const float AsideCost = 0.02f;
        private const float OffPlaceCost = 5f;
        // How much of its beginning and its end is looked at first.
        private const float EndsMeters = 30f;

        // Rocks may lie at one place beside the goal: these are looked at too.
        private static readonly float[] ArriveTurns = { 0f, 50f, -50f };
        // A way cheaper than this is free and passes and ends where it should.
        private const float GoodCost = 150f;
        // Only this many ways are laid at most.
        private const int MostLaid = 12;

        private readonly YellowPlaneSettings _settings;
        // Whether something is nearer to the point than this, metres.
        private readonly Func<Vector3, float, bool> _isBlocked;

        public YellowPlaneCourse(YellowPlaneSettings settings, Func<Vector3, float, bool> isBlocked) {
            _settings = settings;
            _isBlocked = isBlocked;
        }

        public YellowPlaneWay Choose(IEnumerable<YellowPlaneStart> starts, YellowPlaneEnd end) =>
            Search(starts, end).Last();

        // Lays one way after another and gives the best one so far each time, so that the caller can spread it over frames (one takes
        // some 30 ms). Those that are free where they start and where they end come first, of them those with the nearest ends; it is
        // over with the first good way. Off the circle the soonest place comes before all that: its riders wait.
        public IEnumerable<YellowPlaneWay> Search(IEnumerable<YellowPlaneStart> starts, YellowPlaneEnd end) {
            YellowPlaneStart[] all = starts.ToArray();
            var lines = (from isFarSide in new[] { false, true }
                    from turn in ArriveTurns
                    from start in all
                    select (Start: start, Line: new YellowPlaneLine(start, end, turn, isFarSide, _settings.ArriveDistance)))
                .OrderBy(way => way.Start.CirclePoint < 0 ? 0 : Array.IndexOf(all, way.Start))
                .ThenBy(way => CountBlockedAtEnds(way.Start, way.Line)).Take(MostLaid);
            YellowPlaneWay best = default;
            float bestCost = float.PositiveInfinity;
            foreach ((YellowPlaneStart start, YellowPlaneLine line) in lines) {
                Vector3[] points = Lay(start, line, out float cost);
                if (best.Points == null || cost < bestCost) {
                    best = new YellowPlaneWay(points, start, line.EndPlace, line.EndHeading);
                    bestCost = cost;
                }

                yield return best;
                if (bestCost < GoodCost)
                    yield break;
            }
        }

        private int CountBlockedAtEnds(YellowPlaneStart start, YellowPlaneLine line) {
            const float step = 7.5f;
            int blocked = 0;
            for (float meters = -start.HeldMeters; meters <= EndsMeters; meters += step)
                blocked += _isBlocked(line.PlaceAt(meters), _settings.LeastRoom) ? 1 : 0;
            for (float meters = line.EndMeters - EndsMeters; meters <= line.EndMeters; meters += step)
                blocked += _isBlocked(line.PlaceAt(meters), _settings.LeastRoom) ? 1 : 0;

            return blocked;
        }

        private Vector3[] Lay(YellowPlaneStart start, YellowPlaneLine line, out float cost) {
            // The smooth way ends at the last but one.
            float total = start.MetersBefore + line.EndMeters;
            int slices = Mathf.CeilToInt(total / SliceMeters) + 2;
            float sliceMeters = total / (slices - 2);
            int[,] cameFrom = new int[slices, Places];
            float[] costs = new float[Places];
            float[] last = new float[Places];
            float MetersOf(int slice) => slice * sliceMeters - start.MetersBefore;
            for (int slice = 0; slice < slices; slice++) {
                (last, costs) = (costs, last);
                float meters = MetersOf(slice);
                Vector3 middle = line.PlaceAt(meters);
                Vector3 right = line.RightAt(meters);
                bool isHeld = Mathf.Abs(meters) < start.HeldMeters || meters > line.EndMeters - EndsMeters;
                for (int place = 0; place < Places; place++) {
                    // It leaves its circle exactly at the point.
                    if (slice == 0 && start.CirclePoint >= 0 && (Aside(place) != 0 || Up(place) != 0)) {
                        costs[place] = float.PositiveInfinity;
                        continue;
                    }

                    costs[place] = CostOf(middle + OffsetOf(place, right), place, isHeld ? OffPlaceCost : AsideCost);
                    if (slice > 0)
                        costs[place] += CheapestBefore(last, place, out cameFrom[slice, place]);
                }
            }

            int at = 0;
            for (int place = 1; place < Places; place++)
                if (costs[place] < costs[at])
                    at = place;

            cost = costs[at];
            Vector3[] points = new Vector3[slices];
            for (int slice = slices - 1; slice >= 0; slice--) {
                points[slice] = line.PlaceAt(MetersOf(slice)) + OffsetOf(at, line.RightAt(MetersOf(slice)));
                at = cameFrom[slice, at];
            }

            return points;
        }

        private float CostOf(Vector3 point, int place, float asideCost) {
            float cost = new Vector2(Aside(place), Up(place)).magnitude * StepMeters * asideCost;
            if (_isBlocked(point, _settings.WideRoom) == false)
                return cost;

            return cost + (_isBlocked(point, _settings.LeastRoom) ? BlockedCost : TightCost);
        }

        private static float CheapestBefore(float[] costs, int place, out int from) {
            float best = float.PositiveInfinity;
            from = place;
            for (int up = -1; up <= 1; up++)
                for (int aside = -1; aside <= 1; aside++) {
                    if (Mathf.Abs(Aside(place) + aside) > StepsAside || Mathf.Abs(Up(place) + up) > StepsUp)
                        continue;

                    int before = place + aside + up * Across;
                    float cost = costs[before] + (aside * aside + up * up) * StepCost;
                    if (cost >= best)
                        continue;

                    best = cost;
                    from = before;
                }

            return best;
        }

        private static Vector3 OffsetOf(int place, Vector3 right) =>
            right * (Aside(place) * StepMeters) + Vector3.up * (Up(place) * StepMeters);

        private static int Aside(int place) =>
            place % Across - StepsAside;

        private static int Up(int place) =>
            place / Across - StepsUp;
    }
}
