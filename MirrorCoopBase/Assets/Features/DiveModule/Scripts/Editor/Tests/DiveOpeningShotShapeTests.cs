using Features.DiveModule.Opening;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveOpeningShotShapeTests {
        private static readonly DiveOpeningShotShape Shape = new() {
            StartDistance = 20f, EndDistance = 14f, CreepSeconds = 10f, Height = 1f, Side = 2f, LookUpDegrees = 10f,
            FieldOfView = 40f
        };

        [Test]
        public void TheCameraStaysBehindTheCrewAndCreepsIn() {
            Quaternion facing = Quaternion.Euler(0f, 90f, 0f);
            Vector3 start = Shape.At(Vector3.zero, facing, 0f).position;
            Vector3 end = Shape.At(Vector3.zero, facing, 30f).position;

            Assert.AreEqual(0f, Vector3.Distance(new Vector3(-20f, 1f, -2f), start), 0.001f);
            Assert.AreEqual(0f, Vector3.Distance(new Vector3(-14f, 1f, -2f), end), 0.001f);
        }

        [Test]
        public void TheCameraLooksOverTheCrewAndUp() {
            Vector3 view = Shape.At(Vector3.zero, Quaternion.identity, 0f).rotation * Vector3.forward;

            Assert.AreEqual(0f, view.x, 0.001f);
            Assert.AreEqual(10f, Mathf.Asin(view.y) * Mathf.Rad2Deg, 0.01f);
        }
    }
}
