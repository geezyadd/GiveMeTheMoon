using System;
using System.Collections.Generic;
using Features.PirateModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PirateModule.Editor.Tests {
    public sealed class PirateWalkRuleTests {
        private const int SEED_COUNT = 200;

        private readonly PirateWalkRule _rule = new();

        [Test]
        public void PickNext_NeverPicksTheCurrentPoint_AndReachesEveryOther() {
            HashSet<int> seen = new();
            System.Random random = new(7);
            for (int i = 0; i < SEED_COUNT; i++) {
                int next = _rule.PickNext(2, 5, random);
                Assert.That(next, Is.Not.EqualTo(2));
                Assert.That(next, Is.InRange(0, 4));
                seen.Add(next);
            }

            Assert.That(seen, Is.EquivalentTo(new[] { 0, 1, 3, 4 }));
        }

        [Test]
        public void PickNext_OnePoint_StaysOnIt_NoPoints_GivesNone() {
            Assert.That(_rule.PickNext(0, 1, new System.Random(1)), Is.EqualTo(0));
            Assert.That(_rule.PickNext(-1, 0, new System.Random(1)), Is.EqualTo(-1));
        }

        [Test]
        public void PickNext_NoCurrentPoint_PicksAnyInRange() {
            System.Random random = new(3);
            for (int i = 0; i < SEED_COUNT; i++)
                Assert.That(_rule.PickNext(-1, 4, random), Is.InRange(0, 3));
        }

        [Test]
        public void FindNearest_GivesTheClosestPoint() {
            Vector3[] points = { new(10f, 0f, 0f), new(1f, 0f, 1f), new(-5f, 0f, 0f) };

            Assert.That(_rule.FindNearest(points, Vector3.zero), Is.EqualTo(1));
            Assert.That(_rule.FindNearest(Array.Empty<Vector3>(), Vector3.zero), Is.EqualTo(-1));
        }

        [Test]
        public void HasArrived_CountsOnlyTheFlatDistance() {
            Assert.That(_rule.HasArrived(new Vector3(0f, 3f, 0f), new Vector3(0.5f, 0f, 0f), 0.8f), Is.True);
            Assert.That(_rule.HasArrived(Vector3.zero, new Vector3(1f, 0f, 0f), 0.8f), Is.False);
        }

        [Test]
        public void PickRestSeconds_StaysWithinTheRange() {
            System.Random random = new(11);
            for (int i = 0; i < SEED_COUNT; i++)
                Assert.That(_rule.PickRestSeconds(2f, 5f, random), Is.InRange(2f, 5f));
        }
    }
}
