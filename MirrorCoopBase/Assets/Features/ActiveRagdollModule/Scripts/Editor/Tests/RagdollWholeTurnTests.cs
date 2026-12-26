using NUnit.Framework;
using UnityEngine;

namespace Features.ActiveRagdollModule.Editor.Tests {
    public sealed class RagdollWholeTurnTests {
        [Test]
        public void WhenOnTheTarget_ThenItSpinsWithIt() {
            Vector3 spin = RagdollWholeTurn.WantedSpin(Quaternion.identity, Quaternion.identity, Vector3.left * 20f, 10f, 40f);
            Assert.AreEqual(0f, (spin - Vector3.left * 20f).magnitude, 0.01f);
        }

        [Test]
        public void WhenBehindTheTarget_ThenItSpinsFasterTheShortWay() {
            Vector3 spin = RagdollWholeTurn.WantedSpin(Quaternion.identity, Quaternion.Euler(-90f, 0f, 0f), Vector3.left * 5f, 10f, 40f);
            Assert.AreEqual(-5f - Mathf.PI * 5f, spin.x, 0.05f);
        }

        [Test]
        public void WhenFarBehind_ThenTheSpinStaysUnderTheLimit() {
            Vector3 spin = RagdollWholeTurn.WantedSpin(Quaternion.identity, Quaternion.Euler(-170f, 0f, 0f), Vector3.left * 30f, 10f, 40f);
            Assert.AreEqual(40f, spin.magnitude, 0.01f);
        }
    }
}
