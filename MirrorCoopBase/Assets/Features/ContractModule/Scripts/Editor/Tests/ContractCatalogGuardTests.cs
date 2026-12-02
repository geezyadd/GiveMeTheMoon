using System;
using Features.AddressablesConstantGeneratorModule.EditorLoading;
using Features.AddressablesConstantsGenerator.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Network;
using NUnit.Framework;
using UnityEngine;
using Zenject;

namespace Features.ContractModule.Editor.Tests {
    // The data rules of the contracts: the shipped catalog and board configuration pass their startup checks, and
    // every rule of the check fails on data that breaks it.
    public sealed class ContractCatalogGuardTests {
        private ContractTestAssets _assets;
        private PoiVariantDefinition _variant;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            _variant = _assets.CreateVariant("poi");
        }

        [TearDown]
        public void TearDown() =>
            _assets.DestroyAll();

        [Test]
        public void TheShippedCatalogPassesItsCheck() {
            ContractTierCatalog catalog = AddressableConfigurationLoader.Load<ContractTierCatalog>(Address.Configurations.ContractTierCatalog_Default);

            Assert.DoesNotThrow(CreateValidator(catalog).Initialize);
        }

        [Test]
        public void TheShippedCatalogHasOneTierFromTheFirstRunWithThreeContractsAndTwoToThreeOffers() {
            ContractTierCatalog catalog = AddressableConfigurationLoader.Load<ContractTierCatalog>(Address.Configurations.ContractTierCatalog_Default);

            Assert.AreEqual(1, catalog.Tiers.Count);
            ContractTierDefinition tier = catalog.Tiers[0];
            Assert.AreEqual(0, tier.MinLoopIndex);
            Assert.AreEqual(2, tier.OfferCount.Min);
            Assert.AreEqual(3, tier.OfferCount.Max);
            Assert.AreEqual(3, tier.Contracts.Count);
            Assert.AreNotEqual(tier.Contracts[0].Item.Reward, tier.Contracts[1].Item.Reward);
            Assert.AreNotEqual(tier.Contracts[1].Item.DisplayName, tier.Contracts[2].Item.DisplayName);
            IHintPoolSource objective = (IHintPoolSource)tier.Contracts[0].Item.PoiVariants[0].Item.Objective;
            Assert.AreEqual(3, objective.HintPool.Hints.Count);
        }

        // Every shipped contract ends its search at two observatories, each with a place for the cards and a telescope
        // for each of the four players.
        [Test]
        public void EveryShippedContractHasTwoObservatoriesWithACardReceiverAndFourTelescopes() {
            ContractTierCatalog catalog = AddressableConfigurationLoader.Load<ContractTierCatalog>(Address.Configurations.ContractTierCatalog_Default);
            foreach (ContractWeightedEntry<ContractDefinition> entry in catalog.Tiers[0].Contracts) {
                ContractDefinition contract = entry.Item;
                Assert.IsTrue(contract.HasObservatories, contract.name);
                Assert.AreEqual(2, contract.ObservatoryCount, contract.name);
                PoiVariantDefinition observatory = contract.ObservatoryVariant;
                Assert.AreEqual(1, CountAlwaysFilled(observatory, prefab => prefab.GetComponent<ContractCardReceiver>() != null));
                Assert.AreEqual(4, CountAlwaysFilled(observatory, prefab => prefab.name.Contains("Telescope")));
            }
        }

        // A loose body could be knocked off its place (a pirate, a blast) or fall into the rock it starts on, where nobody
        // sees or reaches it: what lies on a point stays there until a hand takes it, just over its slot.
        [Test]
        public void EveryShippedBodyOnAPointStaysWhereItLies() {
            ContractTierCatalog catalog = AddressableConfigurationLoader.Load<ContractTierCatalog>(Address.Configurations.ContractTierCatalog_Default);
            int bodies = 0;
            foreach (PoiVariantDefinition variant in new PoiVariantLookup(catalog).AllVariants) {
                foreach (PoiSlotFillRule rule in variant.SlotFillRules) {
                    foreach (PoiEntityDefinition entity in rule.Entities) {
                        if (entity.Prefab.TryGetComponent(out Rigidbody body) == false)
                            continue;

                        bodies++;
                        Assert.IsTrue(body.isKinematic, entity.name);
                        Assert.GreaterOrEqual(entity.LayOutHeight, entity.Prefab.GetComponent<BoxCollider>().size.y * 0.5f, entity.name);
                    }
                }
            }

            Assert.Greater(bodies, 0);
        }

        // A client's copy of what stands at an observatory gets its services from its own injecter and follows a world
        // shift by its mark.
        private static int CountAlwaysFilled(PoiVariantDefinition variant, Predicate<GameObject> isSought) {
            int count = 0;
            foreach (PoiSlotFillRule rule in variant.SlotFillRules) {
                GameObject prefab = rule.Entities[0].Prefab;
                if (rule.Entities.Count != 1 || rule.EmptyChance > 0f || isSought(prefab) == false)
                    continue;

                Assert.IsNotNull(prefab.GetComponent<ZenAutoInjecter>(), prefab.name);
                Assert.IsNotNull(prefab.GetComponent<ContractPoiObject>(), prefab.name);
                int slots = 0;
                foreach (PoiSlot slot in variant.PlatformPrefab.GetComponent<ContractPoiPlatform>().Slots)
                    slots += slot.Tag == rule.SlotTag ? 1 : 0;

                count += Mathf.Min(rule.Count.Min, slots);
            }

            return count;
        }

        [Test]
        public void ObservatoriesWithoutTheirVariantFail() {
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetInt(contract, "_observatoryCount", 2);

            AssertFails(Catalog(contract, Contract("two")));
        }

        [Test]
        public void TheShippedBoardConfigurationPassesItsCheck() {
            ContractBoardConfiguration configuration = AddressableConfigurationLoader.Load<ContractBoardConfiguration>(Address.Configurations.ContractBoardConfiguration_Default);

            Assert.DoesNotThrow(new ContractBoardConfigurationValidator(configuration, new ContractBoardAccessRule()).Initialize);
        }

        [Test]
        public void ValidDataWithTheLaterStageFieldsEmptyPasses() {
            Assert.IsNotNull(_variant.PlatformPrefab);

            Assert.DoesNotThrow(CreateValidator(Catalog(Contract("one"), Contract("two"))).Initialize);
        }

        [Test]
        public void TwoContractsWithOneIdFail() =>
            AssertFails(Catalog(Contract("same"), Contract("same")));

        [Test]
        public void TwoVariantsWithOneIdFail() {
            ContractDefinition first = Contract("one");
            ContractDefinition second = Contract("two");
            PoiVariantDefinition twin = _assets.CreateVariant("poi_twin");
            ContractTestAssets.SetReference(twin, "_objective", _variant.Objective);
            SetId(twin, "poi");
            ContractTestAssets.SetWeightedList(second, "_poiVariants", new UnityEngine.Object[] { twin }, new[] { 1f });

            AssertFails(Catalog(first, second));
        }

        [Test]
        public void AZeroWeightFails() {
            ContractTierCatalog catalog = Catalog(Contract("one"), Contract("two"));
            ContractTestAssets.SetFloat(catalog, "_tiers.Array.data[0]._contracts.Array.data[1]._weight", 0f);

            AssertFails(catalog);
        }

        [Test]
        public void AZeroVariantWeightFails() {
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetWeightedList(contract, "_poiVariants", new UnityEngine.Object[] { _variant }, new[] { 0f });

            AssertFails(Catalog(contract, Contract("two")));
        }

        [TestCase("_parcel")]
        [TestCase("_deliveryTarget")]
        [TestCase("_parcelPointVariant")]
        public void AContractWithoutItsParcelTargetOrParcelPointFails(string field) {
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetReference(contract, field, null);

            AssertFails(Catalog(contract, Contract("two")));
        }

        [Test]
        public void AVariantWithoutAnObjectiveFails() {
            ContractTestAssets.SetReference(_variant, "_objective", null);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void AVariantForNoPlayersOrBeforeTheFirstFlightFails([Values("_minPlayers", "_minLoopIndex")] string field) {
            ContractTestAssets.SetInt(_variant, field, field == "_minPlayers" ? 0 : -1);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void APoolWithNoVariantForOnePlayerOnTheFirstFlightFails([Values("_minPlayers", "_minLoopIndex")] string field) {
            ContractTestAssets.SetInt(_variant, field, 2);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void APoolWithOneVariantForOnePlayerOnTheFirstFlightPasses() {
            PoiVariantDefinition later = _assets.CreateVariant("later");
            ContractTestAssets.SetInt(later, "_minPlayers", 2);
            ContractTestAssets.SetInt(later, "_minLoopIndex", 1);
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetWeightedList(contract, "_poiVariants", new UnityEngine.Object[] { _variant, later }, new[] { 1f, 1f });

            Assert.DoesNotThrow(CreateValidator(Catalog(contract, Contract("two"))).Initialize);
        }

        [Test]
        public void AHintObjectiveWithoutAPoolFails() {
            ContractTestAssets.SetReference(_variant.Objective, "_hintPool", null);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void ACatalogWithoutATierForTheFirstRunFails() =>
            AssertFails(_assets.CreateCatalog(new ContractTierSpec(1, 1, 1, 1f, Contract("one"))));

        [Test]
        public void TooFewContractsForTheOfferCountFail() =>
            AssertFails(_assets.CreateCatalog(new ContractTierSpec(0, 2, 2, 1f, Contract("one"))));

        [Test]
        public void AGuaranteedVariantOutsideThePoolFails() {
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetReferenceList(contract, "_mixingRules._guaranteedVariants", new UnityEngine.Object[] { _assets.CreateVariant("other") });

            AssertFails(Catalog(contract, Contract("two")));
        }

        [Test]
        public void RulesThatCannotFillThePoiCountFail() {
            ContractDefinition contract = Contract("one");
            ContractTestAssets.SetBool(contract, "_mixingRules._isRepeatForbidden", true);

            AssertFails(Catalog(contract, Contract("two")));
        }

        [Test]
        public void AnEmptySlotRuleEntityFails() {
            SetSlotRule(null);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void AnEntityWithoutATagOrWeightFails() {
            PoiEntityDefinition entity = _assets.Create<PoiEntityDefinition>("mine", ("_id", "mine"));
            SetSlotRule(entity);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void ATaggedEntityWithoutAPrefabPasses() {
            PoiEntityDefinition entity = _assets.Create<PoiEntityDefinition>("mine", ("_id", "mine"));
            ContractTestAssets.SetReferenceList(entity, "_tags", new UnityEngine.Object[] { _assets.Create<PoiTag>("trap", ("_id", "trap")) });
            SetSlotRule(entity);

            Assert.DoesNotThrow(CreateValidator(Catalog(Contract("one"), Contract("two"))).Initialize);
        }

        [TestCase("_platformPrefab")]
        [TestCase("_sonarKind")]
        [TestCase("_doneSonarKind")]
        public void AVariantWithoutItsPlatformOrSonarKindsFails(string field) {
            ContractTestAssets.SetReference(_variant, field, null);

            AssertFails(Catalog(Contract("one"), Contract("two")));
        }

        [Test]
        public void APlatformWithoutItsPointRootFails() {
            GameObject bare = new("bare", typeof(Mirror.NetworkIdentity));
            ContractTestAssets.SetReference(_variant, "_platformPrefab", bare);

            try {
                AssertFails(Catalog(Contract("one"), Contract("two")));
            } finally {
                UnityEngine.Object.DestroyImmediate(bare);
            }
        }

        [Test]
        public void AParcelWithoutItsCrateRootFails() {
            ContractDefinition contract = Contract("one");
            GameObject bare = new("bare", typeof(Mirror.NetworkIdentity));
            ContractTestAssets.SetReference(contract.Parcel, "_prefab", bare);

            try {
                AssertFails(Catalog(contract, Contract("two")));
            } finally {
                UnityEngine.Object.DestroyImmediate(bare);
            }
        }

        private void SetSlotRule(PoiEntityDefinition entity) {
            UnityEditor.SerializedObject serialized = new(_variant);
            UnityEditor.SerializedProperty rules = serialized.FindProperty("_slotFillRules");
            rules.arraySize = 1;
            UnityEditor.SerializedProperty rule = rules.GetArrayElementAtIndex(0);
            rule.FindPropertyRelative("_slotTag").objectReferenceValue = _assets.Create<PoiTag>("slot_trap", ("_id", "slot_trap"));
            UnityEditor.SerializedProperty entities = rule.FindPropertyRelative("_entities");
            entities.arraySize = 1;
            entities.GetArrayElementAtIndex(0).objectReferenceValue = entity;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private ContractDefinition Contract(string id) =>
            _assets.CreateContract(id, 100, _variant);

        private ContractTierCatalog Catalog(params ContractDefinition[] contracts) =>
            _assets.CreateCatalog(new ContractTierSpec(0, 1, 2, 1f, contracts));

        private static void SetId(ScriptableObject asset, string id) {
            UnityEditor.SerializedObject serialized = new(asset);
            serialized.FindProperty("_id").stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ContractTierCatalogValidator CreateValidator(ContractTierCatalog catalog) =>
            new(catalog, new ContractPoiDataValidator());

        private static void AssertFails(ContractTierCatalog catalog) =>
            Assert.Throws<InvalidOperationException>(CreateValidator(catalog).Initialize);
    }
}
