using Features.DioramaModule.Level;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaPrizeTourTests {
        private const string CUBE_PREFAB = "Assets/Features/DioramaModule/GameResources/Prefabs/DioramaCube.prefab";
        private const float TOLERANCE = 0.01f;

        [Test]
        public void WhenATourIsTimed_ThenItBeginsAndEndsAtTheLevelsViewAndReachesThePrize() {
            var timing = new DioramaPrizeTourTiming();

            Assert.AreEqual(0f, timing.GetWeight(0f));
            Assert.AreEqual(1f, timing.GetWeight(timing.WholeSeconds * 0.6f), TOLERANCE);
            Assert.AreEqual(0f, timing.GetWeight(timing.WholeSeconds), TOLERANCE);
        }

        [Test]
        public void WhenTheCubesTourBegins_ThenTheViewIsTheLevelsOwn() {
            GameObject cube = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(CUBE_PREFAB));
            try {
                Pose level = cube.GetComponentInChildren<DioramaSeam>().LevelPose;
                var tour = cube.GetComponentInChildren<DioramaPrizeTour>();
                tour.Begin();
                Pose view = tour.GetView(level);

                Assert.IsTrue(tour.IsOn);
                Assert.Less(Vector3.Distance(level.position, view.position), TOLERANCE);
                Assert.Less(Quaternion.Angle(level.rotation, view.rotation), 0.1f);
            }
            finally {
                Object.DestroyImmediate(cube);
            }
        }
    }
}
