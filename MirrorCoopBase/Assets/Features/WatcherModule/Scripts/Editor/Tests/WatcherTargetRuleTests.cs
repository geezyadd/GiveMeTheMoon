using System.Collections.Generic;
using Features.WatcherModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherTargetRuleTests {
        private static readonly List<WatcherGnawSpot> _spots = new() {
            new WatcherGnawSpot(new Vector3(5f, 0f, 0f), Vector3.left),
            new WatcherGnawSpot(new Vector3(-5f, 0f, 0f), Vector3.right),
            new WatcherGnawSpot(new Vector3(0f, 0f, 8f), Vector3.back)
        };

        private WatcherTargetRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherTargetRule();

        [Test]
        public void PickGnawSpot_TakesTheNearestFreeSpot() =>
            Assert.That(_rule.PickGnawSpot(new Vector3(4f, 0f, 1f), _spots, new List<bool> { false, false, false }), Is.EqualTo(0));

        [Test]
        public void PickGnawSpot_SkipsASpotAnotherWatcherGnaws() =>
            Assert.That(_rule.PickGnawSpot(new Vector3(4f, 0f, 1f), _spots, new List<bool> { true, false, false }), Is.EqualTo(2));

        [Test]
        public void PickGnawSpot_SharesTheNearestWhenAllAreTaken() =>
            Assert.That(_rule.PickGnawSpot(new Vector3(-4f, 0f, 0f), _spots, new List<bool> { true, true, true }), Is.EqualTo(1));

        [Test]
        public void PickGnawSpot_NoSpots_IsNone() =>
            Assert.That(_rule.PickGnawSpot(Vector3.zero, new List<WatcherGnawSpot>(), new List<bool>()), Is.EqualTo(-1));

        [Test]
        public void CanSteal_AFreeParcelOnTheDeck() =>
            Assert.That(_rule.CanSteal(Situation()), Is.True);

        [Test]
        public void CanSteal_NotBeforeTheDelay() =>
            Assert.That(_rule.CanSteal(Situation(secondsSinceSwarm: 2f)), Is.False);

        [Test]
        public void CanSteal_NotAParcelInAHand() =>
            Assert.That(_rule.CanSteal(Situation(isParcelFree: false)), Is.False);

        [Test]
        public void CanSteal_NotAParcelAnotherWatcherGoesFor() =>
            Assert.That(_rule.CanSteal(Situation(isClaimedByOther: true)), Is.False);

        [Test]
        public void CanSteal_NotAParcelOffTheDeck() =>
            Assert.That(_rule.CanSteal(Situation(isParcelOnDeck: false)), Is.False);

        [Test]
        public void CanSteal_NotAParcelThatIsNotOnBoard() =>
            Assert.That(_rule.CanSteal(Situation(isParcelOnBoard: false)), Is.False);

        private static WatcherStealSituation Situation(bool isParcelOnBoard = true, bool isParcelFree = true, bool isParcelOnDeck = true,
                                                       bool isClaimedByOther = false, float secondsSinceSwarm = 10f) =>
            new(isParcelOnBoard, isParcelFree, isParcelOnDeck, isClaimedByOther, secondsSinceSwarm, 6f);
    }
}
