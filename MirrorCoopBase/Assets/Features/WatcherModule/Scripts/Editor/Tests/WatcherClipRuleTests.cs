using Features.WatcherModule.Core;
using NUnit.Framework;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherClipRuleTests {
        private const float WALK = 1f;
        private const float RUN = 7f;

        private WatcherClipRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherClipRule();

        [TestCase(0.2f, WatcherClip.Idle)]
        [TestCase(3f, WatcherClip.Walk)]
        [TestCase(10f, WatcherClip.Run)]
        public void PickLoop_FlyingBySpeed(float speed, WatcherClip clip) =>
            Assert.That(_rule.PickLoop(WatcherActivity.Fly, speed, WatcherClip.None, WALK, RUN), Is.EqualTo(clip));

        [Test]
        public void PickLoop_KeepsRunningJustBelowTheRunSpeed() =>
            Assert.That(_rule.PickLoop(WatcherActivity.Fly, RUN * 0.9f, WatcherClip.Run, WALK, RUN), Is.EqualTo(WatcherClip.Run));

        [TestCase(WatcherActivity.Gnaw, WatcherClip.BattleIdle)]
        [TestCase(WatcherActivity.Stunned, WatcherClip.Stun)]
        [TestCase(WatcherActivity.Dead, WatcherClip.Die)]
        public void PickLoop_ByActivity(WatcherActivity activity, WatcherClip clip) =>
            Assert.That(_rule.PickLoop(activity, 10f, WatcherClip.Run, WALK, RUN), Is.EqualTo(clip));
    }
}
