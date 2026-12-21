using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Features.GrappleModule.Editor.Tests {
    public sealed class VaultPathTests {
        private const int CREST = 2;
        private const float CORNER_RADIUS = 3f;
        private const float CREST_SPEED = 8f;
        private const float BRAKING = 35f;
        private const float TURN_ACCELERATION = 90f;

        private static VaultPath Build() {
            VaultPath path = new VaultPath();
            path.Build(new List<Vector3> {
                new(-10f, -20f, 0f), new(-2f, 0f, 0f), new(0f, 2.2f, 0f), new(3f, 1.2f, 0f)
            }, CREST, CORNER_RADIUS, CREST_SPEED, BRAKING, TURN_ACCELERATION);
            return path;
        }

        [Test]
        public void ABodyThatFollowsTheWayGetsOverTheCrestToItsEnd() {
            VaultPath path = Build();
            Vector3 position = path.PointAt(0f);
            float highest = position.y;
            for (int i = 0; i < 400; i++) {
                position = Vector3.MoveTowards(position, path.PointAt(path.Travelled + 1f), 0.2f);
                path.Advance(position, 1f);
                highest = Mathf.Max(highest, position.y);
            }

            Assert.IsTrue(path.IsPastCrest);
            Assert.AreEqual(path.Length, path.Travelled, 0.01f);
            Assert.Greater(highest, 1.2f);
        }

        [Test]
        public void TheWayNeverGoesBack() {
            VaultPath path = Build();
            path.Advance(path.PointAt(5f), 10f);
            float travelled = path.Travelled;
            path.Advance(path.PointAt(0f), 10f);

            Assert.AreEqual(5f, travelled, 0.01f);
            Assert.AreEqual(travelled, path.Travelled, 0.001f);
        }

        [Test]
        public void TheCrestIsAheadUntilTheBodyIsOverTheEdge() {
            VaultPath path = Build();
            path.Advance(new Vector3(-2f, 0f, 0f), 100f);

            Assert.IsFalse(path.IsPastCrest);
        }

        [Test]
        public void TheSpeedCanAlwaysBeBrakedToTheCrest() {
            VaultPath path = Build();
            float lastSpeed = path.AllowedSpeed();
            Assert.Greater(lastSpeed, CREST_SPEED * 2f);
            const float STEP = 0.25f;
            for (float length = STEP; length < path.Length; length += STEP) {
                path.Advance(path.PointAt(length), STEP * 2f);
                float speed = path.AllowedSpeed();
                Assert.LessOrEqual(lastSpeed * lastSpeed - speed * speed, 2f * BRAKING * STEP * 1.2f + 0.5f);
                lastSpeed = speed;
            }

            Assert.AreEqual(CREST_SPEED, lastSpeed, 0.01f);
        }
    }
}
