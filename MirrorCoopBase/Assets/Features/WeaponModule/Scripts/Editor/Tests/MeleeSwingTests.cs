using Features.WeaponModule.Scripts.Feel;
using NUnit.Framework;

namespace Features.WeaponModule.Editor.Tests {
    public sealed class MeleeSwingTests {
        private const float STEP = 1f / 60f;

        private static MeleeSwing NewSwing() =>
            new(0.08f, 0.07f, 0.3f, -55f, 35f);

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
        public void WhenLanding_ThenTheHeadIsPastRest() {
            MeleeSwing swing = NewSwing();
            swing.Start();
            swing.Advance(0.15f);
            Assert.AreEqual(35f, swing.Angle, 0.01f);
        }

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
