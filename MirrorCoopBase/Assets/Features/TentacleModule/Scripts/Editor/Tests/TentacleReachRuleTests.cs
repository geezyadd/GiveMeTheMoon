using Features.TentacleModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.TentacleModule.Editor.Tests {
    public sealed class TentacleReachRuleTests {
        private static readonly Vector3 _grip = new(0f, 0f, 10f);

        [Test]
        public void WithinTheTautLength_TheTurnIsAllowed() {
            Vector3 root = new(0f, -5f, 15f);
            bool allowed = TentacleReachRule.AllowsTurn(root, Vector3.zero, _grip, Quaternion.identity, Quaternion.Euler(0f, 10f, 0f), 12f);

            Assert.That(allowed, Is.True);
        }

        [Test]
        public void PastTheTautLength_ATurnPullingFurtherIsRefused() {
            Vector3 root = new(0f, -5f, 15f);
            bool allowed = TentacleReachRule.AllowsTurn(root, Vector3.zero, _grip, Quaternion.Euler(0f, 40f, 0f), Quaternion.Euler(0f, 45f, 0f), 8f);

            Assert.That(allowed, Is.False);
        }

        [Test]
        public void PastTheTautLength_TurningBackIsAllowed() {
            Vector3 root = new(0f, -5f, 15f);
            bool allowed = TentacleReachRule.AllowsTurn(root, Vector3.zero, _grip, Quaternion.Euler(0f, 45f, 0f), Quaternion.Euler(0f, 40f, 0f), 8f);

            Assert.That(allowed, Is.True);
        }

        [Test]
        public void AGripStoppingWithinTheTautLength_CanBeHeld() {
            bool canHold = TentacleReachRule.CanHold(new Vector3(0f, -5f, 15f), _grip, new Vector3(0f, 0f, 10f), 30f, 9f);

            Assert.That(canHold, Is.True);
        }

        [Test]
        public void AGripStoppingBeyondTheTautLength_IsMissed() {
            bool canHold = TentacleReachRule.CanHold(new Vector3(0f, -5f, 15f), _grip, new Vector3(0f, 0f, 30f), 30f, 9f);

            Assert.That(canHold, Is.False);
        }
    }
}
