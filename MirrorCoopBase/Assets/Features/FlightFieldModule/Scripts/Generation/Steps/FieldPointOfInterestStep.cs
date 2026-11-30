using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using Features.FlightFieldModule.Scripts.Configuration;
using Features.FlightFieldModule.Scripts.Generation.Placement;
using Features.FlightFieldModule.Scripts.Model;
using UnityEngine;

namespace Features.FlightFieldModule.Scripts.Generation.Steps {
    // The requested points of interest (an active contract's), placed before any rock so their cells stay empty: each
    // one beside the straight course cruise start -> B, in its own stretch of the way (the stretches shuffled; the
    // requests marked as spread get evenly spaced ones, so they stand in different parts of the field), on a random side, inside the field, away from both stations and from the other points; its clear radius is reserved.
    // A point that finds no spot in its stretch may stand anywhere in the range (tried longer: a short field with many
    // points is nearly full), and as the last resort where it is farthest from the others, so every request is placed. A chain (FieldPoiChain) places only the first point so; every next one stands
    // a hop from the one before along one of the chain's directions (the first that keeps it inside, away from the
    // stations and the other points; the directions are tried in a random order, then without the spacing, then the
    // one that stays most inside, clamped). Its own random sequence from the field seed: the other steps draw what they
    // drew before, and a field without requests is the same as before.
    public sealed class FieldPointOfInterestStep : IFieldGenerationStep {
        private const int SEED_SALT = 0x5A9F31;
        private const float SIDE_CHANCE = 0.5f;
        private const int HOP_TRIES = 3;
        private const int RANGE_TRIES_FACTOR = 20;

        private readonly FlightFieldConfiguration _flightFieldConfiguration;
        private readonly IFieldAreaReserver _fieldAreaReserver;
        private readonly IFieldRandomFactory _fieldRandomFactory;

        public FieldPointOfInterestStep(FlightFieldConfiguration flightFieldConfiguration, IFieldAreaReserver fieldAreaReserver,
                                        IFieldRandomFactory fieldRandomFactory) {
            _flightFieldConfiguration = flightFieldConfiguration;
            _fieldAreaReserver = fieldAreaReserver;
            _fieldRandomFactory = fieldRandomFactory;
        }

        public void Execute(FieldGenerationContext context) {
            IReadOnlyList<FieldPoiRequest> requests = context.Request.PointsOfInterest;
            if (requests.Count == 0)
                return;

            IFieldRandom random = _fieldRandomFactory.Create(unchecked(context.Seed ^ SEED_SALT));
            FieldPoiWay way = new(context.Frame, context.Request.StationA, context.Request.CruiseStart, context.Request.StationB);
            FieldPoiChain chain = context.Request.PoiChain;
            // A chain's first point stands in the first stretch, so the hops have the rest of the field.
            List<int> stretches = AssignStretches(requests, random);
            for (int i = 0; i < requests.Count; i++) {
                float clearRadius = requests[i].ClearRadiusMeters;
                FieldPoiPlacement placement = chain.IsChain && i > 0
                    ? PickChainHop(context, way, chain, i, clearRadius, random)
                    : new FieldPoiPlacement(i, PickPosition(context, way, clearRadius, chain.IsChain ? 0 : stretches[i], requests.Count, random));
                context.AddPointOfInterest(placement);
                Vector3 world = way.ToWorld(placement.FieldPosition);
                _fieldAreaReserver.Reserve(context, world, world, clearRadius, FieldReserveKind.PointOfInterest);
            }
        }

        private FieldPoiPlacement PickChainHop(FieldGenerationContext context, FieldPoiWay way, FieldPoiChain chain, int index, float clearRadius,
                                               IFieldRandom random) {
            Vector3 from = context.PointsOfInterest[index - 1].FieldPosition;
            List<int> order = ShuffledStretches(chain.Directions.Count, random);
            if (TryHop(context, way, chain, from, order, clearRadius, true, random, out Vector3 position, out string id)
                || TryHop(context, way, chain, from, order, clearRadius, false, random, out position, out id))
                return new FieldPoiPlacement(index, position, id);

            FieldPoiDirection best = MostInside(way, chain, from, clearRadius);
            Vector3 clamped = way.Clamp(from + way.ToFieldDirection(best.WorldDirection) * chain.HopMeters.y, EdgeReach(clearRadius));
            return new FieldPoiPlacement(index, clamped, best.Id);
        }

        private bool TryHop(FieldGenerationContext context, FieldPoiWay way, FieldPoiChain chain, Vector3 from, List<int> order, float clearRadius,
                            bool keepSpacing, IFieldRandom random, out Vector3 position, out string id) {
            foreach (int directionIndex in order) {
                FieldPoiDirection direction = chain.Directions[directionIndex];
                Vector3 step = way.ToFieldDirection(direction.WorldDirection);
                for (int attempt = 0; attempt < HOP_TRIES; attempt++) {
                    position = from + step * Mathf.Lerp(chain.HopMeters.x, chain.HopMeters.y, random.Value());
                    if (step == Vector3.zero || IsAllowed(context, way, position, clearRadius, keepSpacing) == false)
                        continue;

                    id = direction.Id;
                    return true;
                }
            }

            position = default;
            id = null;
            return false;
        }

        // The direction whose longest hop lands deepest inside the field: the last resort, clamped in.
        private FieldPoiDirection MostInside(FieldPoiWay way, FieldPoiChain chain, Vector3 from, float clearRadius) {
            FieldPoiDirection best = chain.Directions[0];
            float bestDepth = float.NegativeInfinity;
            foreach (FieldPoiDirection direction in chain.Directions) {
                float depth = way.Depth(from + way.ToFieldDirection(direction.WorldDirection) * chain.HopMeters.y) - EdgeReach(clearRadius);
                if (depth <= bestDepth)
                    continue;

                best = direction;
                bestDepth = depth;
            }

            return best;
        }

        private Vector3 PickPosition(FieldGenerationContext context, FieldPoiWay way, float clearRadius, int stretch, int stretchCount,
                                     IFieldRandom random) {
            Vector2 along = _flightFieldConfiguration.PoiAlongShare;
            float rangeLength = along.y - along.x;
            float stretchLength = rangeLength / stretchCount;
            float stretchStart = along.x + stretch * stretchLength;
            int tries = _flightFieldConfiguration.PoiPlacementTries;
            int rangeTries = tries * RANGE_TRIES_FACTOR;
            if (TryPick(context, way, clearRadius, stretchStart, stretchLength, tries, random, out Vector3 position)
                || TryPick(context, way, clearRadius, along.x, rangeLength, rangeTries, random, out position)
                || TryPickFarthest(context, way, clearRadius, along.x, rangeLength, rangeTries, random, out position))
                return position;

            return way.Clamp(Candidate(way, stretchStart, stretchLength, random), EdgeReach(clearRadius));
        }

        private bool TryPick(FieldGenerationContext context, FieldPoiWay way, float clearRadius, float shareStart, float shareLength, int tries,
                             IFieldRandom random, out Vector3 position) {
            for (int attempt = 0; attempt < tries; attempt++) {
                position = Candidate(way, shareStart, shareLength, random);
                if (IsAllowed(context, way, position, clearRadius, true))
                    return true;
            }

            position = default;
            return false;
        }

        private bool TryPickFarthest(FieldGenerationContext context, FieldPoiWay way, float clearRadius, float shareStart, float shareLength, int tries,
                                     IFieldRandom random, out Vector3 position) {
            position = default;
            float farthest = float.NegativeInfinity;
            for (int attempt = 0; attempt < tries; attempt++) {
                Vector3 candidate = Candidate(way, shareStart, shareLength, random);
                float nearest = NearestPointDistance(context, candidate);
                if (nearest <= farthest || IsAllowed(context, way, candidate, clearRadius, false) == false)
                    continue;

                position = candidate;
                farthest = nearest;
            }

            return farthest > float.NegativeInfinity;
        }

        private static float NearestPointDistance(FieldGenerationContext context, Vector3 candidate) {
            float nearest = float.PositiveInfinity;
            foreach (FieldPoiPlacement placed in context.PointsOfInterest)
                nearest = Mathf.Min(nearest, PlaneDistance(candidate, placed.FieldPosition));

            return nearest;
        }

        private Vector3 Candidate(FieldPoiWay way, float shareStart, float shareLength, IFieldRandom random) {
            Vector2 sideRange = _flightFieldConfiguration.PoiSideOffsetMeters;
            float share = shareStart + random.Value() * shareLength;
            float side = Mathf.Lerp(sideRange.x, sideRange.y, random.Value());
            float sign = random.Value() < SIDE_CHANCE ? -1f : 1f;
            return way.At(share, side * sign);
        }

        private bool IsAllowed(FieldGenerationContext context, FieldPoiWay way, Vector3 candidate, float clearRadius, bool keepSpacing) {
            if (way.IsInside(candidate, EdgeReach(clearRadius)) == false)
                return false;

            float stationReach = _flightFieldConfiguration.PoiStationClearanceMeters + clearRadius;
            if (PlaneDistance(candidate, way.StationA) < stationReach || PlaneDistance(candidate, way.StationB) < stationReach)
                return false;

            return keepSpacing == false || NearestPointDistance(context, candidate) >= _flightFieldConfiguration.PoiMinSpacingMeters;
        }

        private float EdgeReach(float clearRadius) =>
            clearRadius + _flightFieldConfiguration.PoiEdgeMarginMeters;

        // The stretch of every request: evenly spaced ones for the spread requests (in their order), the rest shuffled
        // among the others. Without spread requests it is the plain shuffle.
        private static List<int> AssignStretches(IReadOnlyList<FieldPoiRequest> requests, IFieldRandom random) {
            int count = requests.Count;
            int spreadCount = 0;
            foreach (FieldPoiRequest request in requests)
                spreadCount += request.IsSpread ? 1 : 0;

            List<int> free = new(count);
            for (int i = 0; i < count; i++)
                free.Add(i);
            for (int i = 0; i < spreadCount; i++)
                free.Remove(SpreadStretch(i, spreadCount, count));

            List<int> order = ShuffledStretches(free.Count, random);
            List<int> stretches = new(count);
            int spread = 0;
            int other = 0;
            foreach (FieldPoiRequest request in requests)
                stretches.Add(request.IsSpread ? SpreadStretch(spread++, spreadCount, count) : free[order[other++]]);

            return stretches;
        }

        // The middle of the index-th of spreadCount equal parts of the way (2 of 6 stretches: 1 and 4).
        private static int SpreadStretch(int index, int spreadCount, int count) =>
            (2 * index + 1) * count / (2 * spreadCount);

        // Every request gets its own stretch of the way while there are as many stretches as requests.
        private static List<int> ShuffledStretches(int count, IFieldRandom random) {
            List<int> stretches = new(count);
            for (int i = 0; i < count; i++)
                stretches.Add(i);

            for (int i = count - 1; i > 0; i--) {
                int j = random.Range(0, i + 1);
                (stretches[i], stretches[j]) = (stretches[j], stretches[i]);
            }

            return stretches;
        }

        private static float PlaneDistance(Vector3 a, Vector3 b) =>
            Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
    }
}
