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
        public void RocksInChainsStandInARowAlongTheirSpirals() {
            SetStrayShare(0f);
            SetSizeClasses(new DiveAsteroidSizeClass(60, 1f, 1f, new Vector2(0f, 1f), true));
            List<DiveAsteroidPlacement> placements = Build();
            int perChain = 60 / _configuration.ChainCount;
            Assert.AreEqual(60, placements.Count);
            for (int i = 0; i < placements.Count; i++) {
                var spiral = new DiveAsteroidSpiral(_configuration, i / perChain, Turn());
                Vector3 place = spiral.Point(spiral.ShareOf(i % perChain, perChain));
                Assert.LessOrEqual(Vector3.Distance(place, placements[i].Position), _configuration.ChainSpread.y + 0.01f);
            }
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
                Vector3 before = spiral.Point((i - 1) * 0.1f);
                Vector3 point = spiral.Point(i * 0.1f);
                Assert.AreEqual(_configuration.ChainSpiralAngle * i * 0.1f, Vector3.Angle(axis, point), 0.1f);
                Assert.Greater(point.magnitude, before.magnitude);
            }
        }

        [Test]
        public void StepsGrowAlongTheChain() {
            var spiral = new DiveAsteroidSpiral(_configuration, 0, 0f);
            float last = 0f;
            float lastStep = 0f;
            for (int i = 0; i < 20; i++) {
                float length = LengthTo(spiral, spiral.ShareOf(i, 20));
                if (i > 1)
                    Assert.Greater(length - last, lastStep - 0.1f);
                lastStep = length - last;
                last = length;
            }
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

        private static float LengthTo(DiveAsteroidSpiral spiral, float share) {
            float length = 0f;
            for (int i = 0; i < 400; i++)
                length += Vector3.Distance(spiral.Point(share * i / 400f), spiral.Point(share * (i + 1) / 400f));
            return length;
        }

        private List<DiveAsteroidPlacement> Build() =>
            new DiveAsteroidLayout().Build(_configuration, Vector3.zero, 3);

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
