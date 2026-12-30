using Features.ShipModule.Scripts.Overboard;
using NUnit.Framework;
using UnityEngine;

namespace Features.ShipModule.Scripts.Editor.Tests {
    public sealed class OverboardBodyZoneShapeTests {
        private const float STEP_METERS = 1.5f;
        private const float AROUND_METERS = 20f;

        private readonly Bounds _floor = new(new Vector3(3f, -2f, 5f), new Vector3(24f, 3f, 18f));

        private ShipOverboardConfiguration _configuration;

        [SetUp]
        public void SetUp() =>
            _configuration = ScriptableObject.CreateInstance<ShipOverboardConfiguration>();

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_configuration);

        [Test]
        public void WhenAPointCountsToTheArea_ThenTheZoneHoldsItWithTheMargin() {
            ShipOverboardRule rule = new(_configuration);
            BoundingSphere zone = OverboardBodyZoneShape.Around(_floor, _configuration);
            Vector3 reach = _floor.extents + Vector3.one * AROUND_METERS;
            int inside = 0;
            for (float x = -reach.x; x <= reach.x; x += STEP_METERS)
                for (float y = -reach.y; y <= reach.y; y += STEP_METERS)
                    for (float z = -reach.z; z <= reach.z; z += STEP_METERS) {
                        Vector3 point = _floor.center + new Vector3(x, y, z);
                        if (rule.IsInArea(_floor, point) == false && rule.IsOverFloor(_floor, point) == false)
                            continue;

                        inside++;
                        Assert.LessOrEqual(Vector3.Distance(point, zone.position),
                            zone.radius - _configuration.BodyZoneMarginMeters + 0.001f);
                    }

            Assert.Greater(inside, 0);
        }
    }
}
