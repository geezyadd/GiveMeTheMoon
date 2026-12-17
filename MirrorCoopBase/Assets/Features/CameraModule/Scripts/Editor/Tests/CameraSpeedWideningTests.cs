using Features.CameraModule.Scripts;
using NUnit.Framework;

namespace Features.CameraModule.Editor.Tests {
    public sealed class CameraSpeedWideningTests {
        [Test]
        public void WalkingDoesNotWidenTheView() =>
            Assert.AreEqual(0f, CameraSpeedWidening.Widening(5f, 8f, 30f, 10f), 0.0001f);

        [Test]
        public void FullSpeedWidensAllTheWay() =>
            Assert.AreEqual(10f, CameraSpeedWidening.Widening(40f, 8f, 30f, 10f), 0.0001f);

        [Test]
        public void HalfwayWidensByHalf() =>
            Assert.AreEqual(5f, CameraSpeedWidening.Widening(19f, 8f, 30f, 10f), 0.0001f);
    }
}
