using System.Collections.Generic;
using Features.ShipModule.Scripts.Overboard;
using NUnit.Framework;
using UnityEngine;

namespace Features.ShipModule.Scripts.Editor.Tests {
    public sealed class FarDriftBodiesTests {
        private const uint NET_ID = 7;
        private const int TURNS = 5;

        private readonly HashSet<Rigidbody> _near = new();
        private FarDriftBodies _far;
        private Rigidbody _body;

        [SetUp]
        public void SetUp() {
            _near.Clear();
            _far = new FarDriftBodies();
            _body = new GameObject("Rock").AddComponent<Rigidbody>();
        }

        [TearDown]
        public void TearDown() {
            if (_body != null)
                Object.DestroyImmediate(_body.gameObject);
        }

        [Test]
        public void WhenABodyIsNotKnownAsFar_ThenItIsNeverSkipped() =>
            Assert.AreEqual(TURNS, CountChecksInARound());

        [Test]
        public void WhenABodyIsFar_ThenItIsCheckedOnceInARound() {
            _far.Set(NET_ID, _body, true);

            Assert.AreEqual(1, CountChecksInARound());
        }

        [Test]
        public void WhenAFarRockIsSwitchedOffForLater_ThenItIsForgotten() {
            _body.gameObject.AddComponent<OverboardDriftBody>();
            _far.Set(NET_ID, _body, true);
            _body.gameObject.SetActive(false);

            _far.NextTurn(TURNS);

            Assert.AreEqual(0, _far.Count);
        }

        [Test]
        public void WhenAFarBodyComesNearAZone_ThenItIsCheckedEveryTime() {
            _far.Set(NET_ID, _body, true);
            _near.Add(_body);

            Assert.AreEqual(TURNS, CountChecksInARound());
        }

        [Test]
        public void WhenABodyIsNoLongerFar_ThenItIsCheckedEveryTime() {
            _far.Set(NET_ID, _body, true);
            _far.Set(NET_ID, _body, false);

            Assert.AreEqual(TURNS, CountChecksInARound());
        }

        [Test]
        public void WhenAFarBodyIsDestroyed_ThenItIsForgotten() {
            _far.Set(NET_ID, _body, true);
            Object.DestroyImmediate(_body.gameObject);
            _far.NextTurn(TURNS);

            Assert.AreEqual(0, _far.Count);
        }

        private int CountChecksInARound() {
            int checks = 0;
            for (int i = 0; i < TURNS; i++) {
                _far.NextTurn(TURNS);
                if (_far.CanSkip(NET_ID, _near, TURNS) == false)
                    checks++;
            }

            return checks;
        }
    }
}
