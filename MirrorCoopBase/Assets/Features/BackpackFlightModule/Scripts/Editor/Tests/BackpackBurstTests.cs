using NUnit.Framework;
using UnityEngine;

namespace Features.BackpackFlightModule.Editor.Tests {
    public sealed class BackpackBurstTests {
        private const float STEP = 0.02f;

        [Test]
        public void ABurstGivesItsSpeedOverItsTime() =>
            Assert.AreEqual(18f, Fly(Vector3.zero, 18f, 27f), 0.01f);

        [Test]
        public void BurstsInARowAddUpOnlyToTheMostSpeed() =>
            Assert.AreEqual(27f, Fly(Vector3.forward * 20f, 18f, 27f), 0.01f);

        [Test]
        public void AFasterBodyIsNotBraked() =>
            Assert.AreEqual(50f, Fly(Vector3.forward * 50f, 18f, 27f), 0.01f);

        private static float Fly(Vector3 velocity, float speed, float mostSpeed) {
            for (int i = 0; i < 15; i++)
                velocity += BackpackBurst.Acceleration(velocity, Vector3.forward, speed, mostSpeed, 15 * STEP, STEP) * STEP;

            return velocity.z;
        }
    }
}
