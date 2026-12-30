using Features.DiveModule.BlackHole;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.DiveModule.Editor.Tests {
    // The black hole's view grows out of nothing, is whole while open and closes into nothing, with no jump between.
    public sealed class DiveBlackHoleLookTests {
        private const string VIEW_PATH = "Assets/Features/DiveModule/GameResources/Prefabs/DiveBlackHoleView.prefab";
        private const float OPEN_SECONDS = 4f;
        private const float FRAME = 1f / 60f;
        private const float TOLERANCE = 0.001f;

        private DiveBlackHoleView _view;

        [SetUp]
        public void LoadView() =>
            _view = AssetDatabase.LoadAssetAtPath<GameObject>(VIEW_PATH).GetComponent<DiveBlackHoleView>();

        [Test]
        public void WhenItStartsAndEnds_ThenNothingIsSeen() {
            AssertNothingSeen(_view.LookAt(0f, OPEN_SECONDS));
            AssertNothingSeen(_view.LookAt(OPEN_SECONDS + _view.ClosingSeconds, OPEN_SECONDS));
        }

        [Test]
        public void WhenOpen_ThenItIsWholeUpToTheClosing() {
            AssertWhole(_view.LookAt(OPEN_SECONDS - FRAME, OPEN_SECONDS));
            AssertWhole(_view.LookAt(OPEN_SECONDS, OPEN_SECONDS));
        }

        [Test]
        public void WhenAFramePasses_ThenTheSizeDoesNotJump() {
            DiveBlackHoleLook last = _view.LookAt(0f, OPEN_SECONDS);
            for (float age = FRAME; age < OPEN_SECONDS + _view.ClosingSeconds; age += FRAME) {
                DiveBlackHoleLook look = _view.LookAt(age, OPEN_SECONDS);
                Assert.Less(Mathf.Abs(look.Core - last.Core), 0.15f, $"The core jumps at {age:F2} s.");
                Assert.Less(Mathf.Abs(look.Disc - last.Disc), 0.15f, $"The disc jumps at {age:F2} s.");
                Assert.Less(Mathf.Abs(look.Lens - last.Lens), 0.15f, $"The bending jumps at {age:F2} s.");
                last = look;
            }
        }

        private static void AssertNothingSeen(DiveBlackHoleLook look) {
            Assert.AreEqual(0f, look.Core, TOLERANCE);
            Assert.AreEqual(0f, look.Disc, TOLERANCE);
            Assert.AreEqual(0f, look.Lens, TOLERANCE);
            Assert.AreEqual(0f, look.Flash, TOLERANCE);
            Assert.AreEqual(0f, look.RingLight, TOLERANCE);
        }

        private static void AssertWhole(DiveBlackHoleLook look) {
            Assert.AreEqual(1f, look.Core, TOLERANCE);
            Assert.AreEqual(1f, look.Disc, TOLERANCE);
            Assert.AreEqual(1f, look.Lens, TOLERANCE);
        }
    }
}
