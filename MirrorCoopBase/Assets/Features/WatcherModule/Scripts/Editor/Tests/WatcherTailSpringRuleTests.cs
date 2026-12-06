using Features.WatcherModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherTailSpringRuleTests {
        private const float DELTA_TIME = 1f / 60f;
        private const float MAX_LAG = 0.45f;

        private static readonly WatcherTailSpringLimits _limits = new(60f, 7f, MAX_LAG);

        private WatcherTailSpringRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherTailSpringRule();

        [Test]
        public void Step_ARestThatMovesFast_NeverLeavesTheTipFartherThanTheMaxLag() {
            Vector3 tip = Vector3.zero;
            Vector3 velocity = Vector3.zero;
            Vector3 rest = Vector3.zero;
            for (int i = 0; i < 120; i++) {
                rest += Vector3.forward * 60f * DELTA_TIME;
                _rule.Step(ref tip, ref velocity, rest, _limits, DELTA_TIME);
                Assert.That((tip - rest).magnitude, Is.LessThanOrEqualTo(MAX_LAG + 0.0001f));
            }
        }

        [Test]
        public void Step_ARestThatStops_SettlesTheTipOnIt() {
            Vector3 tip = new(0.4f, 0f, 0f);
            Vector3 velocity = Vector3.zero;
            for (int i = 0; i < 60 * 3; i++)
                _rule.Step(ref tip, ref velocity, Vector3.zero, _limits, DELTA_TIME);

            Assert.That(tip.magnitude, Is.LessThan(0.01f));
        }

        [Test]
        public void Step_AfterADash_SwingsPastTheRest() {
            Vector3 tip = new(-0.3f, 0f, 0f);
            Vector3 velocity = Vector3.zero;
            float farthest = float.MinValue;
            for (int i = 0; i < 60; i++) {
                _rule.Step(ref tip, ref velocity, Vector3.zero, _limits, DELTA_TIME);
                farthest = Mathf.Max(farthest, tip.x);
            }

            Assert.That(farthest, Is.GreaterThan(0f), "a dangle, not a plain follow");
        }
    }
}
