using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.PlaneModule.Editor.Tests {
    public sealed class PlaneCanopyTests {
        private const float OpenDegrees = 85f;

        private GameObject _plane;
        private Transform _hinge;
        private PlaneCanopy _canopy;

        [SetUp]
        public void SetUp() {
            _plane = new GameObject("Plane");
            _plane.SetActive(false);
            _hinge = new GameObject("Hinge").transform;
            _hinge.SetParent(_plane.transform, false);
            _canopy = _plane.AddComponent<PlaneCanopy>();
            SerializedObject canopy = new(_canopy);
            canopy.FindProperty("_hinge").objectReferenceValue = _hinge;
            canopy.FindProperty("_openDegrees").floatValue = OpenDegrees;
            canopy.ApplyModifiedPropertiesWithoutUndo();
            typeof(PlaneCanopy).GetMethod("Awake", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(_canopy, null);
        }

        [TearDown]
        public void TearDown() =>
            Object.DestroyImmediate(_plane);

        [Test]
        public void ItOpensAllTheWayAndStaysThere() {
            _canopy.Open();
            Step(2f);

            Assert.AreEqual(1f, _canopy.OpenShare);
            Assert.AreEqual(OpenDegrees, Quaternion.Angle(Quaternion.identity, _hinge.localRotation), 0.1f);
        }

        [Test]
        public void ItClosesExactlyWhereItWas() {
            _canopy.Open();
            Step(2f);
            _canopy.Close();
            Step(2f);

            Assert.AreEqual(0f, _canopy.OpenShare);
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, _hinge.localRotation), 0.1f);
        }

        [Test]
        public void ThePilotWhoLeavesDoesNotWaitForIt() {
            _canopy.ThrowOpen();
            Step(0.2f);
            float thrown = _canopy.OpenShare;
            _canopy.Close();
            Step(2f);
            _canopy.Open();
            Step(0.2f);

            Assert.Greater(thrown, _canopy.OpenShare);
        }

        private void Step(float seconds) {
            const float step = 0.02f;
            for (float passed = 0f; passed < seconds; passed += step)
                _canopy.Step(step);
        }
    }
}
