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
    // A point whose card waits behind a guess gate (the fake cards' plates): the real opener, cards, progress and
    // observatory over a fake contract, with a platform that has one card slot and a fake gate the test answers.
    public sealed class ContractPoiGuessTests {
        private const string PLANNED = "planned";
        private const string GUESSED = "guessed";
        private const string CONTRACT_ID = "guess_contract";
        private ContractTestAssets _assets;
        private FakeActiveContract _active;
        private RecordingPoiPlatforms _platforms;
        private ContractCards _cards;
        private ContractPoiOpener _opener;
        private ContractPoiProgress _progress;
        private GameObject _platform;
        private GameObject _cardPrefab;
        private FakeGuessRewardGate _gate;
        private ContractObservatoryService _observatory;
        private FakeCourse _course;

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
            _active.ServerAddPoiStates(new ContractPoiState(variant.Id, Vector3.zero, ContractPoiRole.Regular, ContractPoiStatus.Closed, PLANNED));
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
            _gate = new FakeGuessRewardGate();
            _course = new FakeCourse();
            _observatory = new ContractObservatoryService(_active, state, contracts, _opener, _course);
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
        public void BeforeTheGuessNoCardIsMadeWithThePlannedConstellation() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);

            Assert.AreEqual(0, _platforms.Objects.Count);
            Assert.AreEqual(PLANNED, _active.PoiStates[0].ConstellationId);
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
        }

        [Test]
        public void TheGuessBecomesThePointsConstellationBeforeTheCardIsMade() {
            string constellationAtSpawn = null;
            _platforms.OnSpawned = card => constellationAtSpawn = _active.PoiStates[0].ConstellationId;
            _opener.ServerOpen(0, ContractPoiStatus.Open);

            _gate.Guess(GUESSED);

            Assert.AreEqual(GUESSED, constellationAtSpawn);
            Assert.AreEqual(GUESSED, _active.PoiStates[0].ConstellationId);
            Assert.AreEqual(1, _platforms.Objects.Count);
        }

        [Test]
        public void TheCardLiesAtTheGuessedStandAndGoesToTheGuesser() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);

            _gate.Guess(GUESSED);

            Assert.AreEqual(_gate.RewardPose.position, _platforms.LastCreated.transform.position);
            Assert.AreEqual(1, _gate.HandedOver.Count);
            Assert.AreEqual(_platforms.LastCreated, _gate.HandedOver[0]);
        }

        [Test]
        public void ALostCardComesBackWithTheGuessedConstellation() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _gate.Guess(GUESSED);
            _progress.ServerOnHintPicked(0, null);
            string constellationAtSpawn = null;
            _platforms.OnSpawned = card => constellationAtSpawn = _active.PoiStates[0].ConstellationId;

            Object.DestroyImmediate(_platforms.LastCreated);
            _cards.ServerRestoreLost();

            Assert.AreEqual(2, _platforms.Objects.Count);
            Assert.AreEqual(_gate.RewardPose.position, _platforms.LastCreated.transform.position);
            Assert.AreEqual(GUESSED, constellationAtSpawn);
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
        }

        [Test]
        public void TheObservatorySearchesTheGuessedConstellation() {
            _opener.ServerOpen(0, ContractPoiStatus.Open);
            _gate.Guess(GUESSED);
            _progress.ServerOnHintPicked(0, null);

            Assert.IsTrue(_observatory.ServerTryLoadCard(0));

            CollectionAssert.AreEqual(new[] { GUESSED }, _course.Started);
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
