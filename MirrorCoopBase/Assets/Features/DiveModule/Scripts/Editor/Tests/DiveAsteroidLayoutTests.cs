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

        private List<DiveAsteroidPlacement> Build() =>
            new DiveAsteroidLayout().Build(_configuration, Vector3.zero, 3);

        private void SetSizeClasses(params DiveAsteroidSizeClass[] classes) =>
            typeof(DiveAsteroidFieldConfiguration)
                .GetField("_sizeClasses", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(_configuration, classes);
    }
}
