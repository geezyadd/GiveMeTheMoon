using Features.VoiceModule.Distance;
using Features.VoiceModule.Passages;
using NUnit.Framework;
using UnityEngine;

namespace Features.VoiceModule.Editor.Tests {
    // A television at the origin, its level 1500 m away, seen from 90 m over it.
    public sealed class VoicePassageRuleTests {
        private static readonly Vector3 Glass = Vector3.zero;
        private static readonly Vector3 Level = new(1500f, 0f, 0f);
        private static readonly Vector3 View = new(1500f, 90f, 0f);
        private static readonly Vector3 Runner = new(1520f, 1f, 20f);
        private static readonly Vector3 Watcher = new(2f, 1f, 2f);
        private static readonly Vector3 FarFriend = new(60f, 1f, 0f);
        private static readonly VoicePassageRule Rule = new(Glass, 8f, View, Level, 150f);

        [Test]
        public void TheRunnerHearsTheWatcherFromTheView() =>
            AssertCarried(Watcher, Runner, View);

        [Test]
        public void TheWatcherHearsTheRunnerWhereTheyAre() =>
            AssertCarried(Runner, View, Runner);

        [Test]
        public void WhoStandsAtTheGlassHearsTheRunnerFromIt() =>
            AssertCarried(Runner, Watcher, Glass);

        [Test]
        public void TwoRunnersHearEachOther() =>
            AssertCarried(Runner, Level, Runner);

        [Test]
        public void WhoIsFarFromTheGlassIsNotCarried() {
            Assert.That(Rule.TryCarry(FarFriend, Runner, out _), Is.False);
            Assert.That(Rule.TryCarry(Runner, FarFriend, out _), Is.False);
        }

        [Test]
        public void TwoOutsideAreNotCarried() {
            Assert.That(Rule.TryCarry(Watcher, FarFriend, out Vector3 heardFrom), Is.False);
            Assert.That(heardFrom, Is.EqualTo(Watcher));
        }

        [Test]
        public void ForTheWatcherTheRunnerIsSmall() =>
            Assert.That(Rule.GetSize(Runner, View, Watcher), Is.EqualTo(VoiceSize.Small));

        [Test]
        public void ForTheRunnerTheWatcherIsBig() =>
            Assert.That(Rule.GetSize(Watcher, Runner, Runner), Is.EqualTo(VoiceSize.Big));

        [Test]
        public void TwoRunnersSoundAsTheyAre() =>
            Assert.That(Rule.GetSize(Runner, Level, Level), Is.EqualTo(VoiceSize.Same));

        [Test]
        public void TwoWatchersSoundAsTheyAre() =>
            Assert.That(Rule.GetSize(Watcher, View, Glass), Is.EqualTo(VoiceSize.Same));

        [Test]
        public void WhoOnlyStandsAtTheGlassHearsTheRunnerAsTheyAre() =>
            Assert.That(Rule.GetSize(Runner, Watcher, Watcher), Is.EqualTo(VoiceSize.Same));

        [Test]
        public void SmallIsHigherAndBigIsLower() {
            var pitch = new VoicePassagePitch();
            Assert.That(pitch.Of(VoiceSize.Small), Is.GreaterThan(1f));
            Assert.That(pitch.Of(VoiceSize.Big), Is.LessThan(1f));
            Assert.That(pitch.Of(VoiceSize.Same), Is.EqualTo(1f));
        }

        [Test]
        public void AGiantsReverbOnlyAddsToTheDistances() {
            var near = new VoiceDistanceValues(0.8f, 0f, 0.1f, 0.5f);
            Assert.That(near.WithReverbFrom(0.9f), Is.EqualTo(new VoiceDistanceValues(0.8f, 0.9f, 0.1f, 0.5f)));
            Assert.That(new VoiceDistanceValues(0.8f, 1f, 0f).WithReverbFrom(0.9f).Reverb, Is.EqualTo(1f));
        }

        private static void AssertCarried(Vector3 mouth, Vector3 listener, Vector3 expected) {
            Assert.That(Rule.TryCarry(mouth, listener, out Vector3 heardFrom), Is.True);
            Assert.That(heardFrom, Is.EqualTo(expected));
        }
    }
}
