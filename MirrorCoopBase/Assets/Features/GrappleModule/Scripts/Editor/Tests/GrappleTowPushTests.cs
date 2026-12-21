using Features.DiveModule;
using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class GrappleTowPushTests {
        private const float ACCELERATION = 10f;
        private const float MAX_SPEED = 5f;
        private const float STEP = 0.02f;

        [Test]
        public void PullsFullAwayFromTheLoad() =>
            Assert.AreEqual(ACCELERATION, Push(Vector3.forward, Vector3.zero).z, 0.001f);

        [Test]
        public void DoesNotPullTowardOrSideways() {
            Assert.AreEqual(Vector3.zero, Push(Vector3.back, Vector3.zero));
            Assert.AreEqual(0f, Push(Vector3.right, Vector3.zero).magnitude, 0.001f);
        }

        [Test]
        public void NeverPassesTheTopSpeed() =>
            Assert.AreEqual(0f, Push(Vector3.forward, Vector3.forward * MAX_SPEED).magnitude, 0.001f);

        [Test]
        public void TwoHaulAHeavyCrystalMuchFasterThanOne() {
            float one = HaulSpeed(1);
            float two = HaulSpeed(2);

            Assert.Greater(one, 0.1f);
            Assert.Greater(two, one * 3f);
        }

        // The pullers and the crystal as one body, with the shipped numbers of the crystal.
        private static float HaulSpeed(int pullers) {
            const float PLAYER_MASS = 305f;
            const float CRYSTAL_MASS = 4000f;
            const float RESISTANCE = 3300f;
            const float DAMPING = 0.2f;
            // The weak push of the move keys any player adrift has.
            const float DRIFT_PUSH = 2f;
            Vector3 velocity = Vector3.zero;
            for (int i = 0; i < 1000; i++) {
                Vector3 pull = (Push(Vector3.forward, velocity) + Vector3.forward * DRIFT_PUSH) * (PLAYER_MASS * pullers);
                velocity += pull / CRYSTAL_MASS * STEP;
                velocity *= 1f - DAMPING * STEP;
                velocity = DiveHaulResistance.Step(velocity, RESISTANCE, CRYSTAL_MASS, STEP);
            }

            return velocity.z;
        }

        private static Vector3 Push(Vector3 keys, Vector3 velocity) =>
            GrappleTowPush.Acceleration(keys, Vector3.forward, velocity, ACCELERATION, MAX_SPEED, STEP);
    }
}
