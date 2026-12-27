using NUnit.Framework;
using UnityEngine;

namespace Features.MenuSkitModule.Editor.Tests {
    public sealed class TelevisionWobbleTests {
        [Test]
        public void Hit_SwellsAndPushesBackAtOnce() {
            var wobble = new TelevisionWobble();
            wobble.Hit(new Vector3(0.3f, 0f, 0f), 1f);
            wobble.Advance(0.05f);
            Assert.Greater(wobble.Size, 0.02f);
            Assert.Greater(wobble.Back, 0.01f);
            Assert.Greater(wobble.Degrees.y, 1f);
        }

        [Test]
        public void Hit_ComesToRest() {
            var wobble = new TelevisionWobble();
            wobble.Hit(new Vector3(0.3f, -0.2f, 0f), -1f);
            for (int i = 0; i < 120; i++)
                wobble.Advance(1f / 60f);
            Assert.AreEqual(0f, wobble.Size, 0.001f);
            Assert.AreEqual(0f, wobble.Back, 0.001f);
            Assert.AreEqual(0f, wobble.Degrees.magnitude, 0.05f);
        }

        [Test]
        public void ManyHitsInARow_StaySmall() {
            var wobble = new TelevisionWobble();
            for (int i = 0; i < 100; i++) {
                wobble.Hit(new Vector3(0.4f, 0.3f, 0f), 1f);
                wobble.Advance(0.04f);
                Assert.Less(Mathf.Abs(wobble.Size), 0.3f);
                Assert.Less(wobble.Degrees.magnitude, 45f);
            }
        }
    }
}
