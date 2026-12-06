using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Features.HandHoldModule.Editor.Tests {
    public sealed class HandHoldPairingTests {
        private const float PAIR_RANGE = 1.5f;
        private const float BREAK_DISTANCE = 3f;

        private readonly List<uint> _breaks = new();
        private readonly List<HandHoldPair> _pairs = new();
        private HandHoldPairing _pairing;

        [SetUp]
        public void SetUp() =>
            _pairing = new HandHoldPairing();

        [Test]
        public void WhenTwoHoldingPlayersAreInRange_ThenTheyPair() {
            Resolve(Free(1, 0f), Free(2, 1f));

            Assert.That(_pairs, Has.Count.EqualTo(1));
            Assert.That(_pairs[0].FirstId, Is.EqualTo(1u));
            Assert.That(_pairs[0].SecondId, Is.EqualTo(2u));
        }

        [Test]
        public void WhenTheOtherIsOutOfRange_ThenNoPair() {
            Resolve(Free(1, 0f), Free(2, 1.6f));

            Assert.That(_pairs, Is.Empty);
        }

        [Test]
        public void WhenTheOtherDoesNotHold_ThenNoPair() {
            Resolve(Free(1, 0f), new HandHoldCandidate(2, At(1f), canHold: false, HandHoldPairing.NO_PARTNER));

            Assert.That(_pairs, Is.Empty);
        }

        [Test]
        public void WhenSeveralAreInRange_ThenTheNearestIsPicked() {
            Resolve(Free(1, 0f), Free(2, 1.4f), Free(3, 0.8f));

            Assert.That(_pairs, Has.Count.EqualTo(1));
            Assert.That(_pairs[0].SecondId, Is.EqualTo(3u));
        }

        [Test]
        public void WhenTheNearestIsAlreadyPaired_ThenTheNextFreeIsPicked() {
            Resolve(Free(1, 0f), Paired(2, 0.5f, 3), Paired(3, 0.9f, 2), Free(4, 1.2f));

            Assert.That(_pairs, Has.Count.EqualTo(1));
            Assert.That(_pairs[0].FirstId, Is.EqualTo(1u));
            Assert.That(_pairs[0].SecondId, Is.EqualTo(4u));
        }

        [Test]
        public void WhenThreeAreInRange_ThenOnlyOnePairForms() {
            Resolve(Free(1, 0f), Free(2, 0.5f), Free(3, 1f));

            Assert.That(_pairs, Has.Count.EqualTo(1));
        }

        [Test]
        public void WhenAPairedPlayerStopsHolding_ThenBothBreak() {
            Resolve(new HandHoldCandidate(1, At(0f), canHold: false, partnerId: 2), Paired(2, 1f, 1));

            Assert.That(_breaks, Is.EquivalentTo(new uint[] { 1, 2 }));
        }

        [Test]
        public void WhenThePairIsTooFarApart_ThenBothBreak() {
            Resolve(Paired(1, 0f, 2), Paired(2, 3.1f, 1));

            Assert.That(_breaks, Is.EquivalentTo(new uint[] { 1, 2 }));
        }

        [Test]
        public void WhenThePairStaysClose_ThenNothingChanges() {
            Resolve(Paired(1, 0f, 2), Paired(2, 2.9f, 1));

            Assert.That(_breaks, Is.Empty);
            Assert.That(_pairs, Is.Empty);
        }

        [Test]
        public void WhenThePartnerIsGone_ThenThePlayerBreaks() {
            Resolve(Paired(1, 0f, 2));

            Assert.That(_breaks, Is.EquivalentTo(new uint[] { 1 }));
        }

        [Test]
        public void WhenAPairBreaks_ThenItsHoldingPlayerMayPairWithAnotherInTheSameStep() {
            Resolve(Paired(1, 0f, 2), new HandHoldCandidate(2, At(1f), canHold: false, partnerId: 1), Free(3, 1f));

            Assert.That(_breaks, Is.EquivalentTo(new uint[] { 1, 2 }));
            Assert.That(_pairs, Has.Count.EqualTo(1));
            Assert.That(_pairs[0].FirstId, Is.EqualTo(1u));
            Assert.That(_pairs[0].SecondId, Is.EqualTo(3u));
        }

        private void Resolve(params HandHoldCandidate[] candidates) =>
            _pairing.Resolve(candidates, PAIR_RANGE, BREAK_DISTANCE, _breaks, _pairs);

        private static HandHoldCandidate Free(uint id, float x) =>
            new HandHoldCandidate(id, At(x), canHold: true, HandHoldPairing.NO_PARTNER);

        private static HandHoldCandidate Paired(uint id, float x, uint partnerId) =>
            new HandHoldCandidate(id, At(x), canHold: true, partnerId);

        private static Vector3 At(float x) =>
            new Vector3(x, 0f, 0f);
    }
}
