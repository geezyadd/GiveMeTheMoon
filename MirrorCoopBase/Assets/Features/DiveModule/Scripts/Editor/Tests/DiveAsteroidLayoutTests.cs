using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveAsteroidLayoutTests {
        private DiveAsteroidFieldConfiguration _configuration;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<DiveAsteroidFieldConfiguration>();
            SetSizeClasses(new DiveAsteroidSizeClass(10, 1f, 1.5f), new DiveAsteroidSizeClass(4, 3f, 4f));
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void EveryAsteroidLiesInTheBallOutsideItsMiddle() {
            foreach (DiveAsteroidPlacement placement in Build()) {
                float distance = placement.Position.magnitude;
                Assert.GreaterOrEqual(distance - placement.Size * 0.5f, _configuration.InnerRadius - 0.001f);
                Assert.LessOrEqual(distance, _configuration.OuterRadius + 0.001f);
            }
        }

        [Test]
        public void AsteroidsLieAboveAndBelowAsOftenAsBeside() {
            SetSizeClasses(new DiveAsteroidSizeClass(300, 1f, 1.5f));
            int above = 0;
            int below = 0;
            foreach (DiveAsteroidPlacement placement in Build()) {
                // Half of a sphere lies higher or lower than half its radius: a quarter each way.
                float height = placement.Position.normalized.y;
                above += height > 0.5f ? 1 : 0;
                below += height < -0.5f ? 1 : 0;
            }

            Assert.That(above, Is.InRange(45, 105));
            Assert.That(below, Is.InRange(45, 105));
        }

        [Test]
        public void SizeClassLiesInItsDistanceRangeAndMostlyInItsMiddle() {
            SetSizeClasses(new DiveAsteroidSizeClass(200, 1f, 1f, new Vector2(0.2f, 0.6f)));
            float nearest = _configuration.InnerRadius + 0.5f;
            List<DiveAsteroidPlacement> placements = Build();
            int inMiddle = 0;
            foreach (DiveAsteroidPlacement placement in placements) {
                float share = Mathf.InverseLerp(nearest, _configuration.OuterRadius, placement.Position.magnitude);
                Assert.That(share, Is.InRange(0.199f, 0.601f));
                inMiddle += share > 0.3f && share < 0.5f ? 1 : 0;
            }

            // Three quarters of them are in the middle half.
            Assert.Greater(inMiddle, placements.Count * 0.6f);
        }

        [Test]
        public void NextRockOfAChainIsAlwaysAStepAway() {
            SetStrayShare(0f);
            SetSizeClasses(new DiveAsteroidSizeClass(100, 1f, 1f, new Vector2(0f, 0.5f), true),
                new DiveAsteroidSizeClass(40, 8f, 8f, new Vector2(0.5f, 1f), true));
            List<DiveAsteroidPlacement> placements = Build();
            Assert.AreEqual(140, placements.Count);
            int perChain = 140 / _configuration.ChainCount;
            for (int i = 1; i < placements.Count; i++) {
                if (i % perChain == 0)
                    continue;

                float width = (placements[i - 1].Size + placements[i].Size) * 0.5f;
                float step = width + _configuration.ChainGap.x + _configuration.ChainGap.y * width;
                // A rock may lie off its place, and one that had no room moved on by a step.
                Assert.LessOrEqual(Vector3.Distance(placements[i - 1].Position, placements[i].Position),
                    step * 2f + _configuration.ChainSpread.y * 2f);
            }
        }

        [Test]
        public void ChainKindIsSpreadEvenlyOverItsDistanceRange() {
            SetStrayShare(0f);
            SetSizeClasses(new DiveAsteroidSizeClass(80, 1f, 1f, new Vector2(0.2f, 0.6f), true));
            float middle = Mathf.Lerp(_configuration.InnerRadius, _configuration.OuterRadius, 0.4f);
            int near = 0;
            foreach (DiveAsteroidPlacement placement in Build()) {
                float share = Mathf.InverseLerp(_configuration.InnerRadius, _configuration.OuterRadius, placement.Position.magnitude);
                Assert.That(share, Is.InRange(0.1f, 0.7f));
                near += placement.Position.magnitude < middle ? 1 : 0;
            }

            Assert.That(near, Is.InRange(32, 48));
        }

        [Test]
        public void ChainLeadsFromItsNearKindToItsFarOne() {
            SetStrayShare(0f);
            SetSizeClasses(new DiveAsteroidSizeClass(20, 4f, 4f, new Vector2(0.6f, 1f), true),
                new DiveAsteroidSizeClass(20, 1f, 1f, new Vector2(0f, 0.4f), true));
            float farthestSmall = 0f;
            float nearestLarge = float.PositiveInfinity;
            foreach (DiveAsteroidPlacement placement in Build()) {
                float distance = placement.Position.magnitude;
                if (placement.SizeClassIndex == 1)
                    farthestSmall = Mathf.Max(farthestSmall, distance);
                else
                    nearestLarge = Mathf.Min(nearestLarge, distance);
            }

            Assert.Less(farthestSmall, nearestLarge + _configuration.ChainSpread.y * 2f);
        }

        [Test]
        public void StraysLeaveTheChainsForEmptierPlaces() {
            SetSizeClasses(new DiveAsteroidSizeClass(100, 1f, 1f, new Vector2(0.4f, 1f), true));
            SetStrayShare(0.3f);
            // Opened evenly the chains stay in the middle of their cones, so a place outside the cones is an emptier one.
            SetSpiralOpening(1f);
            List<DiveAsteroidPlacement> placements = Build();
            Assert.AreEqual(100, placements.Count);
            float turn = Turn();
            int outside = 0;
            for (int i = 70; i < 100; i++) {
                float nearestAxis = float.PositiveInfinity;
                for (int chain = 0; chain < _configuration.ChainCount; chain++)
                    nearestAxis = Mathf.Min(nearestAxis, Vector3.Angle(placements[i].Position, DiveAsteroidChains.Direction(
                        chain, _configuration.ChainCount, _configuration.ChainMaxHeight, turn)));
                outside += nearestAxis > _configuration.ChainSpiralAngle ? 1 : 0;
            }

            Assert.GreaterOrEqual(outside, 24);
        }

        [Test]
        public void SpiralOpensAndLeadsAwayAllTheWay() {
            Vector3 axis = DiveAsteroidChains.Direction(1, _configuration.ChainCount, _configuration.ChainMaxHeight, 0f);
            var spiral = new DiveAsteroidSpiral(_configuration, 1, 0f);
            for (int i = 1; i <= 10; i++) {
                Vector3 before = spiral.Point((i - 1) * 0.1f, i - 1);
                Vector3 point = spiral.Point(i * 0.1f, i);
                Assert.AreEqual(_configuration.ChainSpiralAngle * Mathf.Pow(i * 0.1f, _configuration.ChainSpiralOpening),
                    Vector3.Angle(axis, point), 0.1f);
                Assert.Greater(point.magnitude, before.magnitude);
            }
        }

        [Test]
        public void SpiralWindsAsFarAsTheStepNeeds() {
            var spiral = new DiveAsteroidSpiral(_configuration, 0, 0f);
            float turn = spiral.NextTurn(0.5f, 1f, 0.52f, 20f);
            Assert.Greater(turn, 1f);
            Assert.AreEqual(20f, Vector3.Distance(spiral.Point(0.5f, 1f), spiral.Point(0.52f, turn)), 0.05f);
        }

        [Test]
        public void ChainsLeadUpAndDownAndNoTwoLieClose() {
            int up = 0;
            for (int i = 0; i < 10; i++) {
                Vector3 line = DiveAsteroidChains.Direction(i, 10, 0.75f, 0f);
                up += line.y > 0.2f ? 1 : 0;
                for (int j = 0; j < i; j++)
                    Assert.Greater(Vector3.Angle(line, DiveAsteroidChains.Direction(j, 10, 0.75f, 0f)), 35f);
            }

            Assert.AreEqual(4, up);
        }

        [Test]
        public void EvenFillPutsAsManyRocksIntoTheNearHalfOfTheSpaceAsIntoTheFarOne() {
            SetEvenFill();
            SetSizeClasses(new DiveAsteroidSizeClass(400, 1f, 1f, new Vector2(0.2f, 1f), true));
            float nearest = Mathf.Lerp(_configuration.InnerRadius + 0.5f, _configuration.OuterRadius, 0.2f);
            float half = Mathf.Pow((Mathf.Pow(nearest, 3f) + Mathf.Pow(_configuration.OuterRadius, 3f)) * 0.5f, 1f / 3f);
            List<DiveAsteroidPlacement> placements = Build();
            int near = 0;
            foreach (DiveAsteroidPlacement placement in placements) {
                Assert.That(placement.Position.magnitude, Is.InRange(nearest - 0.01f, _configuration.OuterRadius + 0.01f));
                near += placement.Position.magnitude < half ? 1 : 0;
            }

            Assert.AreEqual(400, placements.Count);
            Assert.That(near, Is.InRange(160, 240));
        }

        [Test]
        public void AsteroidsKeepTheGap() {
            List<DiveAsteroidPlacement> placements = Build();
            for (int i = 0; i < placements.Count; i++)
            for (int j = i + 1; j < placements.Count; j++) {
                float minDistance = (placements[i].Size + placements[j].Size) * 0.5f + _configuration.MinGap;
                Assert.GreaterOrEqual(Vector3.Distance(placements[i].Position, placements[j].Position), minDistance - 0.001f);
            }
        }

        [Test]
        public void RoomyFieldGetsEveryAsteroid() =>
            Assert.AreEqual(14, Build().Count);

        [Test]
        public void SameSeedSameField() {
            List<DiveAsteroidPlacement> first = Build();
            List<DiveAsteroidPlacement> second = Build();
            for (int i = 0; i < first.Count; i++)
                Assert.AreEqual(first[i].Position, second[i].Position);
        }

        [Test]
        public void ShapeIndexStaysInRange() {
            foreach (DiveAsteroidPlacement placement in Build())
                Assert.That(placement.ShapeIndex, Is.InRange(0, 2));
        }

        // The chains turn with the seed's first draw, as in the layout.
        private float Turn() =>
            (float)new System.Random(_configuration.Seed).NextDouble() * Mathf.PI * 2f;

        private List<DiveAsteroidPlacement> Build() =>
            new DiveAsteroidLayout().Build(_configuration, Vector3.zero, 3);

        private void SetEvenFill() =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_isEvenFill", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, true);

        private void SetSpiralOpening(float opening) =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_chainSpiralOpening", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, opening);

        private void SetStrayShare(float share) =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_chainStrayShare", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, share);

        private void SetSizeClasses(params DiveAsteroidSizeClass[] classes) =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_sizeClasses", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, classes);
    }
}
