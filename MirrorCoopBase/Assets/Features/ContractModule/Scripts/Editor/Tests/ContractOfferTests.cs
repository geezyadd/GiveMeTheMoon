using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using NUnit.Framework;

namespace Features.ContractModule.Editor.Tests {
    public sealed class ContractOfferTests {
        private ContractTestAssets _assets;
        private ContractDefinition _cheap;
        private ContractDefinition _medium;
        private ContractDefinition _rich;
        private ContractDefinition _late;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            PoiVariantDefinition variant = _assets.CreateVariant("poi_a");
            _cheap = _assets.CreateContract("cheap", 100, variant);
            _medium = _assets.CreateContract("medium", 200, variant);
            _rich = _assets.CreateContract("rich", 300, variant);
            _late = _assets.CreateContract("late", 1000, variant);
        }

        [TearDown]
        public void TearDown() =>
            _assets.DestroyAll();

        [TestCase(0, 0)]
        [TestCase(1, 0)]
        [TestCase(2, 2)]
        [TestCase(4, 2)]
        [TestCase(5, 5)]
        [TestCase(40, 5)]
        public void TierIsTheLargestMinLoopIndexNotAboveTheLoop(int loopIndex, int expectedMinLoopIndex) {
            ContractTierCatalog catalog = _assets.CreateCatalog(
                new ContractTierSpec(5, 1, 1, 1f, _late),
                new ContractTierSpec(0, 1, 1, 1f, _cheap),
                new ContractTierSpec(2, 1, 1, 1f, _medium));
            ContractTierSelector selector = new(catalog);

            Assert.IsTrue(selector.TrySelectTier(loopIndex, out ContractTierDefinition tier));
            Assert.AreEqual(expectedMinLoopIndex, tier.MinLoopIndex);
        }

        [Test]
        public void NoTierBeforeTheFirstTierStarts() {
            ContractTierSelector selector = new(_assets.CreateCatalog(new ContractTierSpec(3, 1, 1, 1f, _cheap)));

            Assert.IsFalse(selector.TrySelectTier(2, out _));
        }

        [Test]
        public void TheSameRunSeedAndLoopAlwaysGiveTheSameOffers() {
            ContractOfferService service = CreateService(new ContractTierSpec(0, 2, 3, 1f, _cheap, _medium, _rich));

            for (int seed = 1; seed < 50; seed++) {
                List<ContractOffer> first = service.CreateOffers(seed, 3);
                List<ContractOffer> second = service.CreateOffers(seed, 3);
                CollectionAssert.AreEqual(first, second, $"seed {seed}");
            }
        }

        [Test]
        public void OtherSeedsOrLoopsGiveOtherBoards() {
            ContractOfferService service = CreateService(new ContractTierSpec(0, 2, 3, 1f, _cheap, _medium, _rich));
            List<ContractOffer> reference = service.CreateOffers(7, 0);
            int different = 0;
            for (int seed = 8; seed < 40; seed++) {
                if (AreSame(reference, service.CreateOffers(seed, 0)) == false)
                    different++;
            }

            Assert.Greater(different, 0);
            Assert.IsFalse(AreSame(service.CreateOffers(7, 0), service.CreateOffers(7, 1)) && AreSame(service.CreateOffers(7, 1), service.CreateOffers(7, 2)));
        }

        [Test]
        public void OffersStayInTheTierCountAndNeverRepeatAContract() {
            ContractOfferService service = CreateService(new ContractTierSpec(0, 2, 3, 1f, _cheap, _medium, _rich));
            HashSet<int> counts = new();
            for (int seed = 1; seed < 200; seed++) {
                List<ContractOffer> offers = service.CreateOffers(seed, 0);
                counts.Add(offers.Count);
                Assert.That(offers.Count, Is.InRange(2, 3));
                HashSet<string> ids = new();
                foreach (ContractOffer offer in offers) {
                    Assert.IsTrue(ids.Add(offer.ContractId), $"seed {seed} repeats {offer.ContractId}");
                    Assert.AreEqual(3, offer.RegularPoiCount);
                }
            }

            CollectionAssert.AreEquivalent(new[] { 2, 3 }, counts);
        }

        [Test]
        public void RewardsScaleWithTheTierMultiplier() {
            ContractOfferService service = CreateService(new ContractTierSpec(0, 1, 1, 1.5f, _medium));

            Assert.AreEqual(300, service.CreateOffers(1, 0)[0].Reward);
        }

        [Test]
        public void TheRunsTierDecidesWhichContractsAreOffered() {
            ContractOfferService service = CreateService(
                new ContractTierSpec(0, 1, 1, 1f, _cheap),
                new ContractTierSpec(3, 1, 1, 1f, _late));

            Assert.AreEqual(_cheap.Id, service.CreateOffers(5, 2)[0].ContractId);
            Assert.AreEqual(_late.Id, service.CreateOffers(5, 3)[0].ContractId);
        }

        private ContractOfferService CreateService(params ContractTierSpec[] tiers) =>
            new(new ContractTierSelector(_assets.CreateCatalog(tiers)), new ContractWeightedPicker());

        private static bool AreSame(List<ContractOffer> first, List<ContractOffer> second) {
            if (first.Count != second.Count)
                return false;

            for (int i = 0; i < first.Count; i++) {
                if (first[i].Equals(second[i]) == false)
                    return false;
            }

            return true;
        }
    }
}
