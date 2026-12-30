using System.Collections.Generic;
using Features.DioramaModule.Claw;
using NUnit.Framework;
using UnityEngine;
using Box = Features.DioramaModule.Claw.DioramaClawHeap.Box;

namespace Features.DioramaModule.Editor.Tests {
    public sealed class DioramaClawTests {
        private static readonly List<Box> HEAP = new() {
            new Box(new Vector3(-3f, 0f, 0f), Vector2.one * 1.6f, 3f),
            new Box(new Vector3(3f, 0f, 0f), Vector2.one * 1.6f, 3f),
            new Box(new Vector3(0f, 3f, 0f), new Vector2(2f, 1.5f), 2f)
        };

        [Test]
        public void WhenAToyLiesOverThePit_ThenItIsTheFirstThingTheClawMeets() {
            Assert.AreEqual(2, DioramaClawHeap.FindTop(HEAP, Vector2.zero, -1));
            Assert.AreEqual(-1, DioramaClawHeap.FindTop(HEAP, Vector2.zero, 2));
        }

        [Test]
        public void WhenAToyFalls_ThenItLiesOnWhatIsUnderIt() {
            Assert.AreEqual(3f, DioramaClawHeap.GetRest(HEAP, 2, new Vector2(2f, 0f), 8f, -1));
            Assert.AreEqual(0f, DioramaClawHeap.GetRest(HEAP, 2, new Vector2(0f, 4f), 8f, -1));
        }

        [Test]
        public void WhenItsSupportsAreTaken_ThenAToyFallsToTheFloor() {
            var alone = new List<Box> { HEAP[0], HEAP[2] };

            Assert.AreEqual(3f, DioramaClawHeap.GetRest(alone, 1, Vector2.zero, 3f, -1));
            Assert.AreEqual(0f, DioramaClawHeap.GetRest(alone, 1, Vector2.zero, 3f, 0));
        }

        [Test]
        public void WhenAToyIsHeld_ThenItNeverGetsOverTheTower() {
            var area = new DioramaClawArea();

            Assert.AreEqual(area.TowerStart - area.ClawMargin, area.FitToy(new Vector2(20f, 0f)).x);
            Assert.AreEqual(area.ClawRight, area.FitClaw(new Vector2(20f, 0f)).x);
        }

        [Test]
        public void WhenTheClawIsAtTheTower_ThenItDoesNotGoDown() {
            var area = new DioramaClawArea();

            Assert.IsTrue(area.IsAtTower(new Vector2(4.6f, 1f)));
            Assert.IsTrue(area.IsAtTower(new Vector2(2.4f, 1f)));
            Assert.IsFalse(area.IsAtTower(new Vector2(4.5f, -3f)));
            Assert.IsFalse(area.IsAtTower(area.FitToy(new Vector2(20f, 1f))));
        }

        [Test]
        public void WhenTheClawIsNearAWall_ThenItsFingerHasOnlyThatRoom() {
            var area = new DioramaClawArea();

            Assert.AreEqual(2f, area.GetRoom(new Vector2(-5.8f, 0f), Vector2.left, false), 0.001f);
            Assert.AreEqual(3.2f, area.GetRoom(new Vector2(4.6f, 1f), Vector2.right, false), 0.001f);
            Assert.AreEqual(2f, area.GetRoom(new Vector2(0f, 3.5f), Vector2.up, false), 0.001f);
            Assert.AreEqual(2f, area.GetRoom(new Vector2(1f, 1f), Vector2.right, true), 0.001f);
        }

        [Test]
        public void WhenTheClawMoves_ThenItStopsWhereItIsMeantToBe() {
            var motion = new DioramaClawMotion();
            Vector3 place = new(0f, 8f, 0f);
            for (int i = 0; i < 300; i++) {
                Vector3 next = motion.Step(place, new Vector2(3f, 1f), 0f, 0.02f);
                Assert.LessOrEqual(place.y - next.y, 4.5f * 0.02f + 0.006f);
                place = next;
            }

            Assert.AreEqual(0f, place.y);
            Assert.Less(Vector3.Distance(new Vector3(3f, 0f, 1f), place), 0.02f);
        }
    }
}
