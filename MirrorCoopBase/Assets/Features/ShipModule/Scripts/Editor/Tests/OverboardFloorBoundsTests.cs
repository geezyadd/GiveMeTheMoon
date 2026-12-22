using Features.ShipModule.Scripts.Overboard;
using NUnit.Framework;
using UnityEngine;

namespace Features.ShipModule.Scripts.Editor.Tests {
    public sealed class OverboardFloorBoundsTests {
        private const float STEP_METERS = 1.5f;

        private ShipOverboardConfiguration _configuration;
        private Collider[] _floors;

        [SetUp]
        public void SetUp() {
            _configuration = ScriptableObject.CreateInstance<ShipOverboardConfiguration>();
            _floors = new[] { Floor(Vector3.zero), Floor(new Vector3(14f, 3f, -6f)), Floor(new Vector3(-9f, -4f, 11f)) };
            Physics.SyncTransforms();
        }

        [TearDown]
        public void TearDown() {
            Object.DestroyImmediate(_configuration);
            foreach (Collider floor in _floors)
                if (floor != null)
                    Object.DestroyImmediate(floor.gameObject);
        }

        [Test]
        public void WhenAPointIsAsked_ThenTheAnswerIsTheOneOfAskingEveryFloor() {
            ShipOverboardRule rule = new(_configuration);
            OverboardFloorBounds bounds = new(_floors);
            int over = 0;
            for (float x = -30f; x <= 35f; x += STEP_METERS)
                for (float y = -20f; y <= 25f; y += STEP_METERS)
                    for (float z = -30f; z <= 30f; z += STEP_METERS) {
                        Vector3 point = new(x, y, z);
                        bool isIn = false;
                        bool isOver = false;
                        float distance = float.PositiveInfinity;
                        foreach (Collider floor in _floors) {
                            isIn |= rule.IsInArea(floor.bounds, point);
                            isOver |= rule.IsOverFloor(floor.bounds, point);
                            distance = Mathf.Min(distance, Mathf.Sqrt(floor.bounds.SqrDistance(point)));
                        }

                        over += isOver ? 1 : 0;
                        Assert.AreEqual(isIn, bounds.Contains(rule, point), $"in at {point}");
                        Assert.AreEqual(isOver, bounds.IsOverFloor(rule, point), $"over at {point}");
                        Assert.AreEqual(distance, bounds.DistanceTo(point), 0.001f, $"distance at {point}");
                    }

            Assert.Greater(over, 0);
        }

        [Test]
        public void WhenAFloorIsOffOrGone_ThenItDoesNotCount() {
            ShipOverboardRule rule = new(_configuration);
            OverboardFloorBounds bounds = new(_floors);
            Vector3 overFirst = Vector3.up;
            Assert.IsTrue(bounds.IsOverFloor(rule, overFirst));

            _floors[0].enabled = false;
            Object.DestroyImmediate(_floors[1].gameObject);

            Assert.IsFalse(bounds.IsOverFloor(rule, overFirst));
        }

        private static Collider Floor(Vector3 position) {
            GameObject floor = new("Floor");
            floor.transform.position = position;
            BoxCollider box = floor.AddComponent<BoxCollider>();
            box.size = new Vector3(6f, 1f, 6f);
            return box;
        }
    }
}
