using Features.WeaponModule.Scripts.Feel;
using NUnit.Framework;

namespace Features.WeaponModule.Editor.Tests {
    public sealed class MeleeSwingTests {
        private const float STEP = 1f / 60f;

        private static MeleeSwing NewSwing() =>
            new(0.08f, 0.07f, 0.1f, 0.3f, -55f, 35f);

        [Test]
        public void WhenNotStarted_ThenItRestsAndNeverLands() {
            MeleeSwing swing = NewSwing();
            Assert.IsFalse(swing.Advance(STEP));
            Assert.AreEqual(0f, swing.Angle);
        }

        [Test]
        public void WhenSwung_ThenItLandsExactlyOnce() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            int landings = 0;
            for (int i = 0; i < 60; i++)
                if (swing.Advance(STEP))
                    landings++;

            Assert.AreEqual(1, landings);
        }

        [Test]
        public void WhenWindingUp_ThenTheHeadGoesBack() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            swing.Advance(0.08f);
            Assert.Less(swing.Angle, -50f);
        }

        [Test]
        public void WhenStruck_ThenItHoldsPastRestUntilItLands() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            Assert.IsFalse(swing.Advance(0.2f));
            Assert.AreEqual(35f, swing.Angle, 0.01f);
            Assert.IsTrue(swing.Advance(0.06f));
            Assert.AreEqual(35f, swing.Angle, 1f);
        }

        [Test]
        public void WhenWoundUp_ThenTheArmBends() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            swing.Advance(0.08f);
            Assert.AreEqual(0.5f, swing.ReachScale(0.5f, 0.15f), 0.02f);
        }

        [Test]
        public void WhenStruck_ThenTheArmStraightens() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            swing.Advance(0.16f);
            Assert.AreEqual(1.15f, swing.ReachScale(0.5f, 0.15f), 0.001f);
        }

        [Test]
        public void WhenAtRest_ThenTheReachIsUsual() =>
            Assert.AreEqual(1f, NewSwing().ReachScale(0.5f, 0.15f));

        [Test]
        public void WhenOver_ThenBackAtRest() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            swing.Advance(1f);
            swing.Advance(STEP);
            Assert.IsFalse(swing.IsSwinging);
            Assert.AreEqual(0f, swing.Angle);
        }
    }
}
