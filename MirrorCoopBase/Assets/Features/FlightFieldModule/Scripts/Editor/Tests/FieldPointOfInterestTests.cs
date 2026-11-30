using System.Collections.Generic;
using Features.FlightFieldModule.Contracts;
using Features.FlightFieldModule.Scripts.Configuration;
using Features.FlightFieldModule.Scripts.Model;
using NUnit.Framework;
using UnityEngine;

namespace Features.FlightFieldModule.Scripts.Editor.Tests {
    // The points of interest step on the game's flights: every request is placed in order, inside the field, away from
    // both stations, from the course and from each other; no rock stands in a point's clear radius; the same request
    // places the same points; a field without requests has none.
    public sealed class FieldPointOfInterestTests {
        private const int SEEDS = 24;
        private const int LATE_LOOP = 5;
        private const int POINTS = 4;
        private const float CLEAR_RADIUS = 60f;
        private const float SPREAD_CLEAR_RADIUS = 100f;
        private const float TOLERANCE = 0.01f;
        private static readonly Vector2 HOP_METERS = new(400f, 700f);

        private readonly FieldDebugScenario _scenario = new();

        private FlightFieldEditorComposition _composition;
        private FlightFieldConfiguration _configuration;

        [OneTimeSetUp]
        public void OneTimeSetUp() {
            _composition = new FlightFieldEditorCompositionFactory().Create();
            _configuration = _composition.Configuration;
        }

        [TestCase(0)]
        [TestCase(LATE_LOOP)]
        public void WhenPointsAreRequested_ThenEveryOneIsPlacedInsideTheFieldAwayFromTheStationsTheCourseAndEachOther(int loopIndex) {
            for (int seed = 0; seed < SEEDS; seed++) {
                FieldRequest request = Request(seed, loopIndex, POINTS);
                FlightField field = _composition.Generator.Generate(request);
                string label = $"loop {loopIndex} seed {seed}";
                Assert.AreEqual(POINTS, field.PointsOfInterest.Count, $"{label}: not every point was placed.");
                for (int i = 0; i < field.PointsOfInterest.Count; i++) {
                    FieldPoiPlacement point = field.PointsOfInterest[i];
                    Assert.AreEqual(i, point.RequestIndex, $"{label}: the points are out of request order.");
                    AssertInside(field, point, label);
                    AssertAwayFromStations(field, request, point, label);
                }

                AssertSpaced(field, label);
            }
        }

        // Three points, two spread ones and the last one, as a contract with two observatories asks.
        [TestCase(0)]
        [TestCase(LATE_LOOP)]
        public void WhenTwoPointsAreSpread_ThenTheyStandInDifferentPartsOfTheField(int loopIndex) {
            float nearest = float.PositiveInfinity;
            for (int seed = 0; seed < SEEDS; seed++) {
                FieldRequest plain = Request(seed, loopIndex, 0);
                List<FieldPoiRequest> requests = new() {
                    new(SPREAD_CLEAR_RADIUS), new(SPREAD_CLEAR_RADIUS), new(SPREAD_CLEAR_RADIUS),
                    new(SPREAD_CLEAR_RADIUS, true), new(SPREAD_CLEAR_RADIUS, true), new(SPREAD_CLEAR_RADIUS)
                };
                FieldRequest request = new(plain.StationA, plain.StationB, plain.CruiseStart, plain.LoopIndex, plain.Seed, plain.RouteRequests,
                    plain.Profile, plain.TargetCountScale, requests);
                FlightField field = _composition.Generator.Generate(request);
                string label = $"loop {loopIndex} seed {seed}";
                Assert.AreEqual(requests.Count, field.PointsOfInterest.Count, $"{label}: not every point was placed.");
                AssertSpaced(field, label);
                nearest = Mathf.Min(nearest, Vector3.Distance(field.PointsOfInterest[3].FieldPosition, field.PointsOfInterest[4].FieldPosition));
            }

            Debug.Log($"[FieldPoi] loop {loopIndex}: the nearest spread points are {nearest:F0} m apart");
            Assert.GreaterOrEqual(nearest, _configuration.PoiMinSpacingMeters);
        }

        [Test]
        public void WhenPointsArePlaced_ThenTheyStandBesideTheCourse() {
            int beside = 0;
            int total = 0;
            for (int seed = 0; seed < SEEDS; seed++) {
                FlightField field = Generate(seed, LATE_LOOP, POINTS);
                FieldRequest request = Request(seed, LATE_LOOP, POINTS);
                Vector2 start = Plane(field.Frame, request.CruiseStart);
                Vector2 end = Plane(field.Frame, request.StationB);
                foreach (FieldPoiPlacement point in field.PointsOfInterest) {
                    float distance = FieldPlaneGeometry.DistanceToSegment(new Vector2(point.FieldPosition.x, point.FieldPosition.z), start, end);
                    total++;
                    if (distance >= _configuration.PoiSideOffsetMeters.x - TOLERANCE)
                        beside++;
                }
            }

            Assert.AreEqual(total, beside, $"Only {beside} of {total} points stand at least {_configuration.PoiSideOffsetMeters.x} m beside the course.");
        }

        [TestCase(0)]
        [TestCase(LATE_LOOP)]
        public void WhenPointsArePlaced_ThenNoRockStandsInTheirClearRadius(int loopIndex) {
            for (int seed = 0; seed < SEEDS; seed++) {
                FlightField field = Generate(seed, loopIndex, POINTS);
                foreach (FieldPoiPlacement point in field.PointsOfInterest)
                    AssertClear(field, point, $"loop {loopIndex} seed {seed} point {point.RequestIndex}");
            }
        }

        [Test]
        public void WhenTheSameRequestIsGeneratedTwice_ThenThePointsAreTheSame() {
            FlightField first = Generate(7, 1, POINTS);
            FlightField second = Generate(7, 1, POINTS);

            for (int i = 0; i < POINTS; i++)
                Assert.AreEqual(first.PointsOfInterest[i].FieldPosition, second.PointsOfInterest[i].FieldPosition, $"Point {i} stands elsewhere.");
        }

        [TestCase(0)]
        [TestCase(LATE_LOOP)]
        public void WhenPointsFormAChain_ThenEachNextOneLiesAHopAlongItsDirectionInsideTheField(int loopIndex) {
            int alongDirection = 0;
            int hops = 0;
            for (int seed = 0; seed < SEEDS; seed++) {
                FieldRequest request = ChainRequest(seed, loopIndex);
                FlightField field = _composition.Generator.Generate(request);
                string label = $"loop {loopIndex} seed {seed}";
                Assert.AreEqual(POINTS, field.PointsOfInterest.Count, $"{label}: not every point was placed.");
                Assert.IsNull(field.PointsOfInterest[0].DirectionId, $"{label}: the first point has a direction.");
                for (int i = 1; i < POINTS; i++) {
                    FieldPoiPlacement point = field.PointsOfInterest[i];
                    AssertInside(field, point, label);
                    Vector3 hop = point.FieldPosition - field.PointsOfInterest[i - 1].FieldPosition;
                    Vector3 expected = ChainDirection(field, request.PoiChain, point.DirectionId);
                    hops++;
                    bool isAlong = Vector3.Angle(hop, expected) < 1f && hop.magnitude >= HOP_METERS.x - TOLERANCE && hop.magnitude <= HOP_METERS.y + TOLERANCE;
                    alongDirection += isAlong ? 1 : 0;
                }
            }

            Debug.Log($"[FieldPoi] loop {loopIndex}: {alongDirection} of {hops} hops along their direction");
            Assert.GreaterOrEqual(alongDirection, hops * 9 / 10, $"Only {alongDirection} of {hops} hops lie along their direction at a hop's length.");
        }

        [Test]
        public void WhenNoPointIsRequested_ThenTheFieldHasNone() =>
            Assert.AreEqual(0, Generate(7, 1, 0).PointsOfInterest.Count);

        private void AssertInside(FlightField field, FieldPoiPlacement point, string label) {
            float reach = CLEAR_RADIUS + _configuration.PoiEdgeMarginMeters - TOLERANCE;
            float width = field.Frame.WidthCells * field.Frame.CellSize;
            float length = field.Frame.LengthCells * field.Frame.CellSize;
            Vector3 position = point.FieldPosition;
            bool isInside = position.x >= reach && position.x <= width - reach && position.z >= reach && position.z <= length - reach;
            Assert.IsTrue(isInside, $"{label}: point {point.RequestIndex} at {position} leaves the field ({width} x {length} m).");
        }

        private void AssertAwayFromStations(FlightField field, FieldRequest request, FieldPoiPlacement point, string label) {
            float reach = _configuration.PoiStationClearanceMeters + CLEAR_RADIUS - TOLERANCE;
            Vector2 position = new(point.FieldPosition.x, point.FieldPosition.z);
            Assert.GreaterOrEqual(Vector2.Distance(position, Plane(field.Frame, request.StationA)), reach, $"{label}: point {point.RequestIndex} is too close to station A.");
            Assert.GreaterOrEqual(Vector2.Distance(position, Plane(field.Frame, request.StationB)), reach, $"{label}: point {point.RequestIndex} is too close to station B.");
        }

        private void AssertSpaced(FlightField field, string label) {
            IReadOnlyList<FieldPoiPlacement> points = field.PointsOfInterest;
            for (int i = 0; i < points.Count; i++) {
                for (int j = i + 1; j < points.Count; j++) {
                    Vector3 offset = points[i].FieldPosition - points[j].FieldPosition;
                    float distance = new Vector2(offset.x, offset.z).magnitude;
                    Assert.GreaterOrEqual(distance, _configuration.PoiMinSpacingMeters - TOLERANCE, $"{label}: points {i} and {j} stand {distance} m apart.");
                }
            }
        }

        // Every cell whose middle lies within the clear radius holds no giant and no debris.
        private static void AssertClear(FlightField field, FieldPoiPlacement point, string label) {
            Vector2 center = new(point.FieldPosition.x, point.FieldPosition.z);
            Vector2Int size = field.Frame.Size;
            for (int along = 0; along < size.x; along++) {
                for (int across = 0; across < size.y; across++) {
                    Vector2Int cell = new(along, across);
                    if (Vector2.Distance(field.Frame.CellToPlane(cell), center) > CLEAR_RADIUS)
                        continue;

                    FieldCell content = field.Cells[cell];
                    Assert.IsFalse(content.IsOccupied, $"{label}: a giant stands in cell {cell}.");
                    Assert.IsFalse(content.HasDebris, $"{label}: cell {cell} has debris.");
                }
            }
        }

        private FlightField Generate(int seed, int loopIndex, int points) =>
            _composition.Generator.Generate(Request(seed, loopIndex, points));

        private FieldRequest Request(int seed, int loopIndex, int points) {
            FieldRequest request = _scenario.CreateRequest(_composition.RequestFactory, seed, loopIndex);
            List<FieldPoiRequest> requests = new();
            for (int i = 0; i < points; i++)
                requests.Add(new FieldPoiRequest(CLEAR_RADIUS));

            return new FieldRequest(request.StationA, request.StationB, request.CruiseStart, request.LoopIndex, request.Seed, request.RouteRequests,
                request.Profile, request.TargetCountScale, requests);
        }

        private FieldRequest ChainRequest(int seed, int loopIndex) {
            FieldRequest request = Request(seed, loopIndex, POINTS);
            List<FieldPoiDirection> directions = new();
            for (int i = 0; i < 8; i++) {
                float angle = i * 45f * Mathf.Deg2Rad;
                directions.Add(new FieldPoiDirection("dir" + i, new Vector3(Mathf.Sin(angle), 0.3f, Mathf.Cos(angle))));
            }

            return new FieldRequest(request.StationA, request.StationB, request.CruiseStart, request.LoopIndex, request.Seed, request.RouteRequests,
                request.Profile, request.TargetCountScale, request.PointsOfInterest, new FieldPoiChain(directions, HOP_METERS));
        }

        private static Vector3 ChainDirection(FlightField field, FieldPoiChain chain, string id) {
            foreach (FieldPoiDirection direction in chain.Directions) {
                if (direction.Id != id)
                    continue;

                Vector3 world = direction.WorldDirection;
                return new Vector3(Vector3.Dot(world, field.Frame.Right), 0f, Vector3.Dot(world, field.Frame.Forward)).normalized;
            }

            Assert.Fail($"No direction {id}.");
            return Vector3.zero;
        }

        private static Vector2 Plane(FieldFrame frame, Vector3 world) =>
            frame.WorldToPlane(world);
    }
}
