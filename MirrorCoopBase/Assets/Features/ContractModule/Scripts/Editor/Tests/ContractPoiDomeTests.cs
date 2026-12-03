using Features.ContractModule.Data;
using Features.ContractModule.Data.Generated;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Network;
using Features.ContractModule.Scripts.Server;
using Features.FlightFieldModule.Contracts;
using Features.GrabModule.Scripts;
using Mirror;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // A point whose card lies under a dome: the real opener, cards and progress over a fake contract, with a platform
    // that has one card slot and a fake gate the test opens.
    public sealed class ContractPoiDomeTests {
        private const string CONTRACT_ID = "dome_contract";

        private ContractTestAssets _assets;
        private FakeActiveContract _active;
        private RecordingPoiPlatforms _platforms;
        private ContractCards _cards;
        private ContractPoiOpener _opener;
        private ContractPoiProgress _progress;
        private GameObject _platform;
        private GameObject _cardPrefab;
        private FakeRewardGate _gate;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            PoiTag cardTag = _assets.Create<PoiTag>("card_tag", ("_id", "card_tag"));
            _cardPrefab = new GameObject("card", typeof(NetworkIdentity), typeof(Grabbable), typeof(PoiHintItem));
            PoiVariantDefinition variant = _assets.CreateVariant("dome");
            SetCardRule(variant, cardTag, CreateCardEntity(cardTag));
            ContractDefinition contract = _assets.CreateContract(CONTRACT_ID, 100, variant);
            ContractTestAssets.SetReference(contract, "_observatoryVariant", _assets.CreateVariant("observatory"));
            ContractTestAssets.SetInt(contract, "_observatoryCount", 2);
            ContractTestAssets.SetBool(contract, "_isConstellationChain", false);
            ContractTierCatalog catalog = _assets.CreateCatalog(new ContractTierSpec(0, 1, 1, 1f, new[] { contract }));

            _active = new FakeActiveContract();
            _active.ServerSetState(new ActiveContractState { ContractId = CONTRACT_ID, Seed = 3, RegularPoiCount = 1 });
            _active.ServerAddPoiStates(new ContractPoiState(variant.Id, Vector3.zero, ContractPoiRole.Regular, ContractPoiStatus.Closed));
            ContractWritersBindingModel writers = new();
            writers.BindActiveContract(_active);
            FakeConstellations sky = new();
            PoiVariantLookup variants = new(catalog);
            ContractDefinitionLookup contracts = new(catalog);
            ContractWeightedPicker picker = new();
            ContractStateService state = new(writers, new ContractOfferService(new ContractTierSelector(catalog), picker), contracts,
                new ContractPoiPlanner(new PoiVariantMixer(picker, new PoiVariantAvailabilityRule()), sky),
                new ContractFieldRequestWriter(new FieldPoiRequestModel(), variants, sky), new FakeCrewCount());
            _cards = new ContractCards(_active, state);
            _platforms = new RecordingPoiPlatforms();
            _opener = new ContractPoiOpener(_active, state, variants, _platforms, new PoiSlotFiller(picker), new PoiHintChooser(picker), contracts,
                new RecordingParcelService(), _cards);
            _progress = new ContractPoiProgress(_active, state, _opener, variants, contracts, sky, sky);
            _platform = CreatePlatform(cardTag);
            _gate = new FakeRewardGate();
            _platforms.Platform = _platform.GetComponent<ContractPoiPlatform>();
            _platforms.Gate = _gate;
        }

        [TearDown]
        public void TearDown() {
            _opener.ServerReset();
            _platforms.DestroyCreated();
            Object.DestroyImmediate(_platform);
            Object.DestroyImmediate(_cardPrefab);
            _assets.DestroyAll();
        }

        [Test]
        public void BeforeTheChallengeIsDoneThereIsNoCardAndThePointIsNotDone() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);

            Assert.AreEqual(0, _platforms.Objects.Count);
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
        }

        [Test]
        public void TheOpenDomeLaysOutExactlyOneCard() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);

            _gate.Open();

            Assert.AreEqual(1, _platforms.Objects.Count);
            Assert.AreEqual(_cardPrefab, _platforms.Objects[0]);
        }

        [Test]
        public void OpeningAgainLaysOutNothingMore() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _gate.Open();

            _gate.Open();

            Assert.AreEqual(1, _platforms.Objects.Count);
        }

        [Test]
        public void TheCardFromTheDomeFinishesThePoint() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _gate.Open();

            _progress.ServerOnHintPicked(0, null);

            Assert.AreEqual(ContractPoiStatus.Done, _active.PoiStates[0].Status);
        }

        [Test]
        public void ALostCardComesBackWhileTheDomeStaysOpen() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _gate.Open();
            _progress.ServerOnHintPicked(0, null);

            Object.DestroyImmediate(_platforms.LastCreated);
            _cards.ServerRestoreLost();

            Assert.AreEqual(2, _platforms.Objects.Count);
            Assert.IsNotNull(_platforms.LastCreated);
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
            Assert.IsTrue(_gate.IsServerOpen);
        }

        [Test]
        public void AnAlreadyOpenDomeLaysTheCardOutAtOnce() {
            _gate.Open();

            _opener.ServerOpen(0, ContractPoiStatus.Open);

            Assert.AreEqual(1, _platforms.Objects.Count);
        }

        [Test]
        public void APointWithoutADomeLaysItsCardOutAtOnceAsBefore() {
            _platforms.Gate = null;

            _opener.ServerOpen(0, ContractPoiStatus.Open);

            Assert.AreEqual(1, _platforms.Objects.Count);
        }

        [Test]
        public void TheEndOfTheFieldForgetsTheWaitingCard() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _opener.ServerReset();

            _gate.Open();

            Assert.AreEqual(0, _platforms.Objects.Count);
        }

        private PoiEntityDefinition CreateCardEntity(PoiTag cardTag) {
            PoiEntityDefinition entity = _assets.Create<PoiEntityDefinition>("card_entity", ("_id", "card_entity"));
            ContractTestAssets.SetReference(entity, "_prefab", _cardPrefab);
            ContractTestAssets.SetReferenceList(entity, "_tags", new Object[] { cardTag });
            return entity;
        }

        private static void SetCardRule(PoiVariantDefinition variant, PoiTag cardTag, PoiEntityDefinition entity) {
            SerializedObject serialized = new(variant);
            SerializedProperty rules = serialized.FindProperty("_slotFillRules");
            rules.arraySize = 1;
            SerializedProperty rule = rules.GetArrayElementAtIndex(0);
            rule.FindPropertyRelative("_slotTag").objectReferenceValue = cardTag;
            rule.FindPropertyRelative("_count._min").intValue = 1;
            rule.FindPropertyRelative("_count._max").intValue = 1;
            rule.FindPropertyRelative("_emptyChance").floatValue = 0f;
            SerializedProperty entities = rule.FindPropertyRelative("_entities");
            entities.arraySize = 1;
            entities.GetArrayElementAtIndex(0).objectReferenceValue = entity;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        // The platform root with one card slot (under the dome when the platforms hand out a gate).
        private static GameObject CreatePlatform(PoiTag cardTag) {
            GameObject platform = new("dome_platform", typeof(ContractPoiPlatform));
            GameObject slotObject = new("card_slot", typeof(PoiSlot));
            slotObject.transform.SetParent(platform.transform, false);
            PoiSlot slot = slotObject.GetComponent<PoiSlot>();
            ContractTestAssets.SetReference(slot, "_tag", cardTag);
            ContractPoiPlatform poiPlatform = platform.GetComponent<ContractPoiPlatform>();
            ContractTestAssets.SetReferenceList(poiPlatform, "_slots", new Object[] { slot });
            return platform;
        }
    }
}
