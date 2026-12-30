using Features.CharacterMovableModule.Scripts.Landing;
using NUnit.Framework;
using UnityEngine;

namespace Features.CharacterMovableModule.Editor.Tests {
    public sealed class FloorThrowTests {
        private const float STEP = 0.02f;

        private static readonly Vector3 Start = new(-2.2f, 0f, 1f);
        private static readonly Vector3 StartVelocity = new(4f, 17f, -2f);
        private static readonly Vector3 Touch = new(3f, 1.25f, 0f);

        [Test]
        public void TheArcEndsAtTheTouchPoint() {
            var arc = new FloorThrow(Touch, 0.8f);
            Assert.Less(Vector3.Distance(Touch, arc.PointAfter(Start, StartVelocity, arc.Seconds)), 0.001f);
        }

        [Test]
        public void ABodyPushedEachStepFollowsTheArc() {
            var arc = new FloorThrow(Touch, 0.8f);
            Vector3 position = Start;
            Vector3 velocity = StartVelocity;
            for (float left = arc.Seconds; left > STEP * 0.5f; left -= STEP) {
                Vector3 change = arc.Acceleration(position, velocity, left) * STEP;
                Assert.Less(change.magnitude, 3f);
                velocity += change;
                position += velocity * STEP;
            }

            Assert.Less(Vector3.Distance(Touch, position), 0.4f);
        }

        [Test]
        public void ABodyHeldUpOnTheWayIsNotShotOff() {
            var arc = new FloorThrow(Touch, 0.8f);
            Assert.LessOrEqual(arc.Acceleration(Start, Vector3.zero, 0.1f).magnitude, 120.01f);
        }
    }
}
