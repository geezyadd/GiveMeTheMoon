using System.Collections.Generic;
using Features.WatcherModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.WatcherModule.Editor.Tests {
    public sealed class WatcherHullRuleTests {
        private const float STAND_OFF = 0.6f;
        private const float HEIGHT_ABOVE_DECK = 1f;

        private static readonly WatcherHullObstacle _hull = new(new Vector3(0f, -1f, 0f), new Vector3(2f, 1f, 3.5f));

        private WatcherHullRule _rule;

        [SetUp]
        public void SetUp() =>
            _rule = new WatcherHullRule();

        [Test]
        public void FillGnawSpots_PutsEverySpotOutOfTheHullAtItsHeight() {
            List<WatcherGnawSpot> spots = new();

            _rule.FillGnawSpots(_hull, STAND_OFF, HEIGHT_ABOVE_DECK, spots);

            Assert.That(spots.Count, Is.EqualTo(8), "four corners and four sides");
            foreach (WatcherGnawSpot spot in spots) {
                bool isOutside = Mathf.Abs(spot.Position.x) > _hull.HalfExtents.x || Mathf.Abs(spot.Position.z) > _hull.HalfExtents.z;
                Assert.That(isOutside, Is.True, $"{spot.Position} is out of the hull");
                Assert.That(spot.Position.y, Is.EqualTo(_hull.Top + HEIGHT_ABOVE_DECK).Within(0.001f));
            }
        }

        [Test]
        public void FillGnawSpots_FacesEverySpotTowardTheHull() {
            List<WatcherGnawSpot> spots = new();

            _rule.FillGnawSpots(_hull, STAND_OFF, HEIGHT_ABOVE_DECK, spots);

            foreach (WatcherGnawSpot spot in spots) {
                Vector3 toMiddle = _hull.Center - spot.Position;
                toMiddle.y = 0f;
                Assert.That(Vector3.Dot(spot.Facing, toMiddle.normalized), Is.GreaterThan(0.5f));
            }
        }

        [TestCase(0.5f, 0.3f, 1f, true, TestName = "On the deck")]
        [TestCase(0.5f, 3.5f, 1f, false, TestName = "High over the deck")]
        [TestCase(3f, 0.3f, 1f, false, TestName = "Beside the hull")]
        [TestCase(0.5f, -1.5f, 1f, false, TestName = "Under the deck")]
        public void IsOnDeck(float x, float y, float z, bool isOnDeck) =>
            Assert.That(_rule.IsOnDeck(new Vector3(x, y, z), _hull, 2.5f), Is.EqualTo(isOnDeck));

        [Test]
        public void EscapePoint_IsFarOutAndAboveTheDeck() {
            Vector3 point = _rule.EscapePoint(new Vector3(1f, 0.5f, 0f), _hull, 90f, 10f);

            Assert.That(point.x, Is.EqualTo(90f).Within(0.01f), "out the side it is on");
            Assert.That(point.y, Is.EqualTo(_hull.Top + 10f).Within(0.01f));
        }

        [Test]
        public void ThrowVelocity_GoesAwayFromTheHullEvenForASlapTowardIt() {
            Vector3 position = new(2.6f, -0.4f, 0f);

            Vector3 velocity = _rule.ThrowVelocity(new Vector3(-10f, 0f, 0f), position, _hull, 14f);

            Assert.That(velocity.x, Is.GreaterThan(0f), "away from the hull");
            Assert.That(velocity.magnitude, Is.EqualTo(14f).Within(0.01f));
        }

        [Test]
        public void SpawnPoint_SpreadsTheSwarmAroundTheBowAtTheDistance() {
            Vector3 first = _rule.SpawnPoint(0, 4, _hull, 45f, 6f, 200f);
            Vector3 last = _rule.SpawnPoint(3, 4, _hull, 45f, 6f, 200f);

            Assert.That(new Vector2(first.x, first.z).magnitude, Is.EqualTo(45f).Within(0.01f));
            Assert.That(first.y, Is.EqualTo(_hull.Top + 6f).Within(0.01f));
            Assert.That(first.x, Is.LessThan(0f));
            Assert.That(last.x, Is.GreaterThan(0f));
        }
    }
}
