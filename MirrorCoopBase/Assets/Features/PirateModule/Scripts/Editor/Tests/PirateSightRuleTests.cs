using Features.PirateModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateSightRuleTests {
        private readonly PirateSightRule _rule = new();

        [Test]
        public void TryFindNearest_PicksTheClosestWithinTheDistance() {
            Vector3[] players = { new(5f, 0f, 0f), new(0f, 0f, 3f), new(20f, 0f, 0f) };

            Assert.That(_rule.TryFindNearest(players, Vector3.zero, 6f, out int index), Is.True);
            Assert.That(index, Is.EqualTo(1));
        }

        [Test]
        public void TryFindNearest_NobodyClose_FindsNothing() {
            Vector3[] players = { new(7f, 0f, 0f), new(0f, 0f, -9f) };

            Assert.That(_rule.TryFindNearest(players, Vector3.zero, 6f, out int index), Is.False);
            Assert.That(index, Is.EqualTo(-1));
        }

        [Test]
        public void TryFindNearest_CountsHeightToo() {
            Vector3[] players = { new(0f, 8f, 0f) };

            Assert.That(_rule.TryFindNearest(players, Vector3.zero, 6f, out _), Is.False);
        }
    }
}
