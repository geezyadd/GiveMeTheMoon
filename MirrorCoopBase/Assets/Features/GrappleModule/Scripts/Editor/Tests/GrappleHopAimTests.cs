using NUnit.Framework;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleHopAimTests {
        private const uint STANDING = 1;
        private const uint OTHER = 2;
        private const float STEP = 0.05f;
        private const float HOLD = 0.15f;

        private static bool Aim(GrappleHopAim aim, uint rock, int steps) {
            bool isDue = false;
            for (int i = 0; i < steps; i++)
                isDue |= aim.Step(STANDING, rock, STEP, HOLD);
            return isDue;
        }

        [Test]
        public void AnotherRockHeldUnderTheCrosshairIsHoppedTo() =>
            Assert.IsTrue(Aim(new GrappleHopAim(), OTHER, 5));

        [Test]
        public void TheRockUnderTheFeetIsNeverHoppedTo() =>
            Assert.IsFalse(Aim(new GrappleHopAim(), STANDING, 50));

        [Test]
        public void EmptySpaceIsNeverHoppedTo() =>
            Assert.IsFalse(Aim(new GrappleHopAim(), 0, 50));

        [Test]
        public void AGlanceOffTheBoredRockDoesNotCount() {
            var aim = new GrappleHopAim();
            for (int i = 0; i < 10; i++) {
                Assert.IsFalse(Aim(aim, OTHER, 2));
                Assert.IsFalse(Aim(aim, STANDING, 1));
            }
        }
    }
}
