using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleReleaseAimTests {
        [Test]
        public void HookStraightAheadIsAimed() =>
            Assert.IsTrue(GrappleReleaseAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, 10f), 15f));

        [Test]
        public void HookInsideTheAngleIsAimed() =>
            Assert.IsTrue(GrappleReleaseAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(2f, 0f, 10f), 15f));

        [Test]
        public void HookOutsideTheAngleIsNot() =>
            Assert.IsFalse(GrappleReleaseAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(5f, 0f, 10f), 15f));

        [Test]
        public void HookBehindIsNot() =>
            Assert.IsFalse(GrappleReleaseAim.IsAimed(Vector3.zero, Vector3.forward, new Vector3(0f, 0f, -10f), 15f));
    }
}
