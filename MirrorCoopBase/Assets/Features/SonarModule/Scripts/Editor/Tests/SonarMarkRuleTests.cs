using Features.SonarModule.Contracts;
using Features.SonarModule.Data;
using Features.SonarModule.Scripts.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.SonarModule.Editor.Tests {
    public sealed class SonarMarkRuleTests {
        private SonarTestConfiguration _configuration;
        private SonarMarkRule _rule;

        [SetUp]
        public void SetUp() {
            _configuration = new SonarTestConfiguration();
            _rule = new SonarMarkRule(_configuration.Configuration);
        }

        [TearDown]
        public void TearDown() =>
            _configuration.Dispose();

        [Test]
        public void WhenNavigatorMarksKnownContactBelowLimit_ThenItIsMarked() =>
            Assert.AreEqual(SonarMarkResult.Marked, _rule.Evaluate(new SonarMarkRequest(true, true, true, false, 0)));

        [Test]
        public void WhenNotTheNavigatorMarks_ThenTheMarkIsRefused() =>
            Assert.AreEqual(SonarMarkResult.NotNavigator, _rule.Evaluate(new SonarMarkRequest(false, true, true, false, 0)));

        [Test]
        public void WhenTheContactDoesNotExist_ThenTheMarkIsRefused() =>
            Assert.AreEqual(SonarMarkResult.UnknownContact, _rule.Evaluate(new SonarMarkRequest(true, false, false, false, 0)));

        [Test]
        public void WhenTheKindIsNotMarkable_ThenTheMarkIsRefused() =>
            Assert.AreEqual(SonarMarkResult.NotMarkable, _rule.Evaluate(new SonarMarkRequest(true, true, false, false, 0)));

        [Test]
        public void WhenTheLimitIsReached_ThenANewMarkReplacesTheOldest() =>
            Assert.AreEqual(SonarMarkResult.ReplacesOldest, _rule.Evaluate(new SonarMarkRequest(true, true, true, false, SonarTestConfiguration.MARK_LIMIT)));

        [Test]
        public void WhenAMarkedContactIsMarkedAgainAtTheLimit_ThenItsMarkIsRenewed() =>
            Assert.AreEqual(SonarMarkResult.Refreshed, _rule.Evaluate(new SonarMarkRequest(true, true, true, true, SonarTestConfiguration.MARK_LIMIT)));

        [Test]
        public void WhenAContactIsMarked_ThenTheMarkFloatsOverItAndLastsTheKindsTime() {
            _configuration.Set(_configuration.LargeRockKind, "_markSeconds", 20f);
            SonarContact rock = new("rock:c:4:0", _configuration.LargeRockKind, new Vector3(10f, 100f, 300f), 25f);

            SonarMark mark = _rule.CreateMark(rock, 50.0);

            Assert.AreEqual(rock.Id, mark.ContactId);
            Assert.AreEqual(_configuration.LargeRockKind.Id, mark.KindId);
            Assert.AreEqual(new Vector3(10f, 125f, 300f), mark.Position);
            Assert.AreEqual(50.0 + _configuration.LargeRockKind.MarkSeconds, mark.ExpiresAt, 0.0001);
        }

        [Test]
        public void WhenTheKindHasNoTime_ThenItsMarkNeverExpires() {
            SonarContact rock = new("rock:c:4:0", _configuration.LargeRockKind, Vector3.zero, 25f);

            SonarMark mark = _rule.CreateMark(rock, 50.0);

            Assert.IsFalse(_rule.IsExpired(mark.ExpiresAt, 100000.0));
        }

        // Radius 25 and the edge's reach; the height does not count.
        [TestCase(1f, false)]
        [TestCase(-1f, true)]
        public void WhenTheKindHasNoReach_ThenItsMarkIsReachedNearItsEdge(float beyond, bool isReached) {
            SonarContact rock = new("rock:c:4:0", _configuration.LargeRockKind, new Vector3(10f, 100f, 0f), 25f);
            float distance = 25f + _configuration.Configuration.MarkEdgeReachMeters + beyond;

            Assert.AreEqual(isReached, _rule.IsReached(rock, new Vector3(10f + distance, -60f, 0f)));
        }

        [TestCase(41f, false)]
        [TestCase(39f, true)]
        public void WhenTheKindHasItsReach_ThenItsMarkIsReachedThatCloseToItsMiddle(float distance, bool isReached) {
            _configuration.Set(_configuration.LargeRockKind, "_markReachMeters", 40f);
            SonarContact point = new("poi:0", _configuration.LargeRockKind, Vector3.zero, 75f);

            Assert.AreEqual(isReached, _rule.IsReached(point, new Vector3(0f, 14f, distance)));
        }

        [TestCase(9.99, false)]
        [TestCase(10.0, true)]
        [TestCase(12.0, true)]
        public void WhenTimePasses_ThenAMarkExpiresAtItsEnd(double now, bool isExpired) =>
            Assert.AreEqual(isExpired, _rule.IsExpired(10.0, now));
    }
}
