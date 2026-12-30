using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using NUnit.Framework;
using Unity.Collections;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    public sealed class DiveFarRockTests {
        [Test]
        public void Model_UsesAFreedSlotAgainAndCountsItsRocks() {
            var model = new DiveFarRockModel();
            var changed = new List<int>();
            model.SlotChanged += changed.Add;
            int first = model.Add(RockAt(Vector3.zero));
            int second = model.Add(RockAt(Vector3.one));
            model.Remove(first);

            Assert.IsFalse(model.TryGet(first, out _));
            Assert.AreEqual(1, model.RockCount);
            Assert.AreEqual(first, model.Add(RockAt(Vector3.up)));
            Assert.AreEqual(2, model.SlotCount);
            Assert.AreEqual(2, model.RockCount);
            Assert.IsTrue(model.TryGet(second, out DiveFarRock rock));
            Assert.AreEqual(Vector3.one, rock.Position);
            CollectionAssert.AreEqual(new[] { first, second, first, first }, changed);
        }

        [Test]
        public void Model_TakesSlotsInAnyOrder() {
            var model = new DiveFarRockModel();
            model.Set(5, RockAt(Vector3.one));
            model.Set(2, default);
            model.Set(5, RockAt(Vector3.up));

            Assert.AreEqual(6, model.SlotCount);
            Assert.AreEqual(1, model.RockCount);
            Assert.IsFalse(model.TryGet(2, out _));
            Assert.IsFalse(model.TryGet(99, out _));
        }

        [TestCase(0f, 0f, true)]
        [TestCase(6f, 0f, true, Description = "past the edge, within the degrees")]
        [TestCase(30f, 0f, false)]
        [TestCase(0f, 180f, false, Description = "behind")]
        public void Aim_TakesRocksOnTheViewLine(float aside, float turn, bool isAimedAt) {
            Vector3 forward = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
            bool result = DiveFarRockAimRule.IsAimedAt(Vector3.zero, forward, RockAt(new Vector3(aside, 0f, 100f)), 200f, 3f, out _);
            Assert.AreEqual(isAimedAt, result);
        }

        [Test]
        public void Aim_StopsAtTheDistance() =>
            Assert.IsFalse(DiveFarRockAimRule.IsAimedAt(Vector3.zero, Vector3.forward, RockAt(Vector3.forward * 100f), 90f, 3f, out _));

        [TestCase(0.5f, 0)]
        [TestCase(0.05f, 1)]
        [TestCase(0.001f, DiveFarRockLodRule.NOT_SEEN)]
        public void Lod_IsTheBestModelTheHeightAllows(float height, int lod) {
            using var heights = new NativeArray<float>(new[] { 9f, 0.1f, 0.01f }, Allocator.Temp);
            Assert.AreEqual(lod, DiveFarRockLodRule.LodAt(height, heights, 1, 2));
        }

        private static DiveFarRock RockAt(Vector3 position) =>
            new(position, Quaternion.identity, 4f, 1, 0, 2);
    }
}
