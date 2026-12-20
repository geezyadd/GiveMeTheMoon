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
        public void RocksInChainsLieNearTheirLinesAndEveryChainGetsAsMany() {
            SetSizeClasses(new DiveAsteroidSizeClass(60, 1f, 1f, new Vector2(0f, 1f), true));
            List<Vector3> lines = Lines();
            int[] counts = new int[_configuration.ChainCount];
            foreach (DiveAsteroidPlacement placement in Build()) {
                float nearest = float.PositiveInfinity;
                int chain = 0;
                for (int i = 0; i < lines.Count; i++) {
                    float off = Vector3.Cross(placement.Position, lines[i]).magnitude;
                    if (Vector3.Dot(placement.Position, lines[i]) <= 0f || off >= nearest)
                        continue;

                    nearest = off;
                    chain = i;
                }

                Assert.LessOrEqual(nearest, _configuration.ChainSpread.y + 0.01f);
                counts[chain]++;
            }

            Assert.That(counts, Is.All.EqualTo(6));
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
        private List<Vector3> Lines() {
            float turn = (float)new System.Random(_configuration.Seed).NextDouble() * Mathf.PI * 2f;
            var lines = new List<Vector3>();
            for (int i = 0; i < _configuration.ChainCount; i++)
                lines.Add(DiveAsteroidChains.Direction(i, _configuration.ChainCount, _configuration.ChainMaxHeight, turn));

            return lines;
        }

        private List<DiveAsteroidPlacement> Build() =>
            new DiveAsteroidLayout().Build(_configuration, Vector3.zero, 3);

        private void SetSizeClasses(params DiveAsteroidSizeClass[] classes) =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_sizeClasses", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, classes);
    }
}
