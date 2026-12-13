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
        public void EveryAsteroidLiesInTheRing() {
            foreach (DiveAsteroidPlacement placement in Build()) {
                Vector3 flat = new Vector3(placement.Position.x, 0f, placement.Position.z);
                Assert.GreaterOrEqual(flat.magnitude, _configuration.InnerRadius - 0.001f);
                Assert.LessOrEqual(flat.magnitude, _configuration.OuterRadius + 0.001f);
                Assert.LessOrEqual(Mathf.Abs(placement.Position.y), _configuration.HeightSpread + 0.001f);
            }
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
