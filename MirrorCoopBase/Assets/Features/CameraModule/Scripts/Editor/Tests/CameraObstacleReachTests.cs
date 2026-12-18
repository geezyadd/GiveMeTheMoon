using Features.CameraModule.Scripts;
using NUnit.Framework;
using UnityEngine;

namespace Features.CameraModule.Editor.Tests {
    public sealed class CameraObstacleReachTests {
        private const float RADIUS = 0.25f;

        private GameObject _obstacle;
        private Collider[] _obstacles;

        [SetUp]
        public void SetUp() {
            _obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _obstacles = new[] { _obstacle.GetComponent<Collider>() };
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_obstacle);

        [Test]
        public void WhenTheObstacleIsOnTheLine_ThenTheCameraStopsItsRadiusBeforeIt() {
            float share = CameraObstacleReach.Share(Vector3.back * 4.5f, Vector3.forward * 0.5f, _obstacles, RADIUS);

            Assert.AreEqual(3.75f, share * 5f, 0.02f);
        }

        [Test]
        public void WhenTheLineIsFree_ThenTheCameraKeepsItsPlace() =>
            Assert.AreEqual(1f, CameraObstacleReach.Share(Vector3.up * 2f, new Vector3(4f, 2f, 0f), _obstacles, RADIUS));
    }
}
