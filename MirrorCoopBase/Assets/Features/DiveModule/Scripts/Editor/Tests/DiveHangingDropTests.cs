using System.Collections.Generic;
using Features.DiveModule.Death;
using NUnit.Framework;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveHangingDropTests {
        private const uint FIRST = 7;
        private const uint SECOND = 8;
        private const float NOW = 10f;
        private const float GAP = 0.5f;
        private const float LONG = 100f;

        [Test]
        public void TakenCrystalsLeaveOneByOne() {
            DiveHangingDrop drop = Drop(3);
            Assert.AreEqual(2, drop.Take(2, FIRST, NOW, GAP, LONG));

            Assert.AreEqual(1, LeaveAll(drop, NOW, FIRST));
            Assert.AreEqual(0, LeaveAll(drop, NOW + GAP * 0.9f, FIRST));
            Assert.AreEqual(1, LeaveAll(drop, NOW + GAP, FIRST));
            Assert.AreEqual(0, LeaveAll(drop, NOW + 100f, FIRST));
            Assert.AreEqual(1, drop.Crystals.Count);
        }

        [Test]
        public void TwoTakersGetTheirOwnAndNoMoreThanThereIs() {
            DiveHangingDrop drop = Drop(5);
            Assert.AreEqual(3, drop.Take(3, FIRST, NOW, GAP, LONG));
            Assert.AreEqual(2, drop.Take(4, SECOND, NOW, GAP, LONG));
            Assert.AreEqual(0, drop.Take(1, SECOND, NOW, GAP, LONG));

            var takers = new List<uint>();
            while (drop.TryLeave(NOW + 100f, out _, out uint taker))
                takers.Add(taker);
            CollectionAssert.AreEqual(new[] { FIRST, FIRST, FIRST, SECOND, SECOND }, takers);
            Assert.IsTrue(drop.IsEmpty);
        }

        [Test]
        public void CrystalSettlesInsideTheDropsReach() {
            var crystal = new DiveHangingCrystal(0, 1f, Vector3.right, Vector3.right * 4f, Quaternion.identity, Vector3.up * 90f);
            Assert.AreEqual(1f, crystal.PositionAt(0f, 0.5f).x, 0.001f);
            Assert.AreEqual(3f, crystal.PositionAt(100f, 0.5f).x, 0.001f);
            Assert.AreEqual(90f, Quaternion.Angle(Quaternion.identity, crystal.RotationAt(1f)), 0.1f);
        }

        private static int LeaveAll(DiveHangingDrop drop, float time, uint taker) {
            int left = 0;
            while (drop.TryLeave(time, out _, out uint takerNetId)) {
                Assert.AreEqual(taker, takerNetId);
                left++;
            }

            return left;
        }

        private static DiveHangingDrop Drop(int count) {
            var crystals = new List<DiveHangingCrystal>();
            for (int i = 0; i < count; i++)
                crystals.Add(new DiveHangingCrystal(0, 1f, Vector3.zero, Vector3.zero, Quaternion.identity, Vector3.zero));
            return new DiveHangingDrop(Vector3.zero, 1f, 100f, 0f, crystals);
        }
    }
}
