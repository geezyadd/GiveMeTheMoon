using System.Collections.Generic;
using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Server;
using Features.ContractModule.Scripts.Systems;
using Features.FlightFieldModule.Contracts;
using Features.ShipModule.Scripts;
using Mirror;
using NUnit.Framework;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // The server side of the board through its real services and systems, over fake synced models: taking and
    // declining, the lock in flight, what landing, a wreck and a run reset do, and the contract's points: planned on
    // take, asked of the field, placed and opened when the field is published.
    public sealed class ContractLifecycleTests {
        private const int OBSERVATORIES = 2;

        private ContractTestAssets _assets;
        private FakeShipRunModel _shipRun;
        private FakeContractBoard _board;
        private FakeActiveContract _active;
        private ContractWritersBindingModel _writers;
        private PoiVariantDefinition _variant;
        private FieldPoiRequestModel _fieldRequests;
        private FakeConstellations _sky;
        private ContractStateService _stateService;
        private ContractDefinition[] _contracts;
        private RecordingPoiPlatforms _platforms;
        private PoiVariantDefinition _observatoryVariant;
        private ContractCards _cards;
        private FakeCourse _course;
        private ContractObservatoryService _observatory;
        private ContractPoiFieldListener _fieldListener;
        private ContractPoiProgress _progress;
        private ContractRunSystem _runSystem;
        private ContractBoardSystem _boardSystem;
        private GameObject _player;
        private GameObject _boardObject;
        private ContractBoardRequester _requester;
        private FakeCrewCount _crew;
        private ContractPoiReplanSystem _replanSystem;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            _variant = _assets.CreateVariant("poi");
            PoiVariantDefinition variant = _variant;
            _contracts = new[] {
                _assets.CreateContract("one", 100, variant),
                _assets.CreateContract("two", 200, variant),
                _assets.CreateContract("three", 300, variant)
            };
            ContractTierCatalog catalog = _assets.CreateCatalog(new ContractTierSpec(0, 2, 3, 1f, _contracts));
            ContractBoardConfiguration configuration = _assets.Create<ContractBoardConfiguration>("board");
            _shipRun = new FakeShipRunModel();
            _board = new FakeContractBoard();
            _active = new FakeActiveContract();
            _writers = new ContractWritersBindingModel();
            _fieldRequests = new FieldPoiRequestModel();
            _sky = new FakeConstellations();
            PoiVariantLookup variants = new(catalog);
            _crew = new FakeCrewCount();
            ContractStateService state = new(_writers, new ContractOfferService(new ContractTierSelector(catalog), new ContractWeightedPicker()),
                new ContractDefinitionLookup(catalog), new ContractPoiPlanner(new PoiVariantMixer(new ContractWeightedPicker(), new PoiVariantAvailabilityRule()), _sky),
                new ContractFieldRequestWriter(_fieldRequests, variants, _sky), _crew);
            _replanSystem = new ContractPoiReplanSystem(_writers, _crew, new ContractPoiReplanner(_shipRun, _active, state));
            _platforms = new RecordingPoiPlatforms();
            _stateService = state;
            _observatoryVariant = _assets.CreateVariant("observatory");
            _cards = new ContractCards(_active, state);
            ContractWeightedPicker picker = new();
            ContractPoiOpener opener = new(_active, state, variants, _platforms, new PoiSlotFiller(picker), new PoiHintChooser(picker),
                new ContractDefinitionLookup(catalog), new RecordingParcelService(), _cards);
            ContractDefinitionLookup contracts = new(catalog);
            _fieldListener = new ContractPoiFieldListener(_active, state, _platforms, opener, contracts, _sky);
            _progress = new ContractPoiProgress(_active, state, opener, variants, contracts, _sky, _sky);
            _course = new FakeCourse();
            _observatory = new ContractObservatoryService(_active, state, contracts, opener, _course);
            _observatory.Initialize();
            _runSystem = new ContractRunSystem(_shipRun, _board, _writers, state, new ContractArrivalHandler(state, _active), new FixedRunSeedSource());
            ContractBoardAccessService access = new(configuration, new ContractBoardAccessRule());
            _boardSystem = new ContractBoardSystem(_shipRun, _board, _active, new ContractBoardVisitModel(), access, new ContractRequestRule(), state);
            _player = new GameObject("player", typeof(NetworkIdentity));
            _boardObject = new GameObject("board");
            _boardObject.transform.position = new Vector3(2f, 0f, 0f);
            _requester = new ContractBoardRequester(_player.GetComponent<NetworkIdentity>(), Vector3.zero, true);
            _runSystem.Initialize();
            _writers.BindBoard(_board);
            _writers.BindActiveContract(_active);
            _shipRun.Set(ShipRunPhase.Build, 0);
        }

        [TearDown]
        public void TearDown() {
            _observatory.Dispose();
            _runSystem.Dispose();
            _platforms.DestroyCreated();
            Object.DestroyImmediate(_player);
            Object.DestroyImmediate(_boardObject);
            _assets.DestroyAll();
        }

        [Test]
        public void TheRunStartsWithOffersForItsLoopFromANewRunSeed() {
            Assert.That(_board.Offers.Count, Is.InRange(2, 3));
            Assert.AreEqual(0, _board.LoopIndex);
            Assert.AreEqual(1, _board.RunSeed);
            Assert.IsFalse(_active.HasContract);
        }

        [Test]
        public void ATakenOfferBecomesTheActiveContract() {
            ContractOffer offer = _board.Offers[1];

            Assert.AreEqual(ContractRequestStatus.Allowed, Take(1));
            Assert.AreEqual(offer.ContractId, _active.ContractId);
            Assert.AreEqual(offer.Reward, _active.Reward);
            Assert.AreEqual(offer.Seed, _active.Seed);
            Assert.AreEqual(3, _active.RegularPoiCount);
            Assert.AreEqual(ContractParcelState.NotTaken, _active.ParcelState);
        }

        [Test]
        public void OnlyOneContractIsActiveAtATime() {
            Take(0);

            Assert.AreEqual(ContractRequestStatus.AlreadyActive, Take(1));
            Assert.AreEqual(_board.Offers[0].ContractId, _active.ContractId);
        }

        [Test]
        public void DeclineClearsTheContractSoAnotherCanBeTaken() {
            Take(0);

            Assert.AreEqual(ContractRequestStatus.Allowed, _boardSystem.ServerDecline(_requester));
            Assert.IsFalse(_active.HasContract);
            Assert.AreEqual(ContractRequestStatus.Allowed, Take(1));
            Assert.AreEqual(_board.Offers[1].ContractId, _active.ContractId);
        }

        [Test]
        public void DeclineWithoutAContractIsRefused() {
            _boardSystem.ServerOpen(_requester, _boardObject.transform);

            Assert.AreEqual(ContractRequestStatus.NoActiveContract, _boardSystem.ServerDecline(_requester));
        }

        [Test]
        public void TakeIsRefusedForAnUnknownOfferAPlayerWhoNeverOpenedTheBoardOrIsTooFarOrDead() {
            Assert.AreEqual(ContractRequestStatus.NoBoardAccess, _boardSystem.ServerTake(_requester, 0));
            _boardSystem.ServerOpen(_requester, _boardObject.transform);
            Assert.AreEqual(ContractRequestStatus.UnknownOffer, _boardSystem.ServerTake(_requester, 7));
            ContractBoardRequester far = new(_requester.Identity, new Vector3(50f, 0f, 0f), true);
            Assert.AreEqual(ContractRequestStatus.NoBoardAccess, _boardSystem.ServerTake(far, 0));
            ContractBoardRequester dead = new(_requester.Identity, Vector3.zero, false);
            Assert.AreEqual(ContractRequestStatus.NoBoardAccess, _boardSystem.ServerTake(dead, 0));
            Assert.IsFalse(_active.HasContract);
        }

        [Test]
        public void TheBoardDoesNotOpenFromTooFarAway() {
            ContractBoardRequester far = new(_requester.Identity, new Vector3(50f, 0f, 0f), true);

            Assert.IsFalse(_boardSystem.ServerOpen(far, _boardObject.transform));
            Assert.IsTrue(_boardSystem.ServerOpen(_requester, _boardObject.transform));
        }

        [TestCase(ShipRunPhase.Takeoff)]
        [TestCase(ShipRunPhase.Cruise)]
        [TestCase(ShipRunPhase.Landing)]
        [TestCase(ShipRunPhase.Wreck)]
        public void TakeAndDeclineAreOnlyAllowedInBuild(ShipRunPhase phase) {
            _boardSystem.ServerOpen(_requester, _boardObject.transform);
            _shipRun.Set(phase, 0);

            Assert.AreEqual(ContractRequestStatus.NotBuildPhase, _boardSystem.ServerTake(_requester, 0));
            Assert.AreEqual(ContractRequestStatus.NotBuildPhase, _boardSystem.ServerDecline(_requester));
        }

        [Test]
        public void TheContractIsLockedInFlightAndKeptUntilLanding() {
            Take(0);
            string taken = _active.ContractId;
            _shipRun.Set(ShipRunPhase.Takeoff, 0);
            _shipRun.Set(ShipRunPhase.Cruise, 0);

            Assert.AreEqual(ContractRequestStatus.NotBuildPhase, _boardSystem.ServerDecline(_requester));
            Assert.AreEqual(taken, _active.ContractId);
        }

        [Test]
        public void LandingAtTheNextStationClearsTheContractAndMakesNewOffers() {
            Take(0);
            int makes = _board.MakeCount;
            Fly(1);

            Assert.IsFalse(_active.HasContract);
            Assert.AreEqual(1, _board.LoopIndex);
            Assert.AreEqual(makes + 1, _board.MakeCount);
            Assert.AreEqual(1, _board.RunSeed);
            Assert.That(_board.Offers.Count, Is.InRange(2, 3));
        }

        [Test]
        public void AWreckClearsTheBoardAndTheContractAndTheNextStationGetsNewOffers() {
            Take(0);
            _shipRun.Set(ShipRunPhase.Takeoff, 0);
            _shipRun.Set(ShipRunPhase.Wreck, 1);

            Assert.IsFalse(_active.HasContract);
            Assert.AreEqual(0, _board.Offers.Count);
            _shipRun.Set(ShipRunPhase.Build, 1);
            Assert.That(_board.Offers.Count, Is.InRange(2, 3));
            Assert.AreEqual(1, _board.LoopIndex);
        }

        [Test]
        public void ARunResetClearsEverythingAndDrawsANewRunSeed() {
            Fly(1);
            Take(0);
            _shipRun.Set(ShipRunPhase.Build, 0);

            Assert.IsFalse(_active.HasContract);
            Assert.AreEqual(0, _board.LoopIndex);
            Assert.AreEqual(2, _board.RunSeed);
        }

        [Test]
        public void TheSameStationVisitKeepsItsOffers() {
            ContractOffer first = _board.Offers[0];
            int makes = _board.MakeCount;
            _shipRun.Set(ShipRunPhase.Build, 0);

            Assert.AreEqual(makes, _board.MakeCount);
            Assert.AreEqual(first, _board.Offers[0]);
        }

        [Test]
        public void NothingIsWrittenWhileTheWritersAreNotBound() {
            _writers.ClearBoard(_board);
            int makes = _board.MakeCount;
            Fly(1);

            Assert.AreEqual(makes, _board.MakeCount);
            Assert.AreEqual(0, _board.LoopIndex);
        }

        [Test]
        public void ATakenContractPlansItsRegularPointsThenTheClosedParcelPointAndAsksTheFieldForThem() {
            Take(0);

            ContractOffer offer = _board.Offers[0];
            IReadOnlyList<ContractPoiState> points = _active.PoiStates;
            Assert.AreEqual(offer.RegularPoiCount + 1, points.Count);
            for (int i = 0; i < points.Count; i++) {
                ContractPoiRole role = i < points.Count - 1 ? ContractPoiRole.Regular : ContractPoiRole.Parcel;
                Assert.AreEqual(role, points[i].Role, $"Point {i}.");
                Assert.AreEqual(ContractPoiStatus.Closed, points[i].Status, $"Point {i}.");
                Assert.AreEqual("poi", points[i].VariantId, $"Point {i}.");
            }

            Assert.AreEqual(points.Count, _fieldRequests.Requests.Count);
            Assert.AreEqual(_variant.ClearRadius, _fieldRequests.Requests[0].ClearRadiusMeters);
        }

        [Test]
        public void DeclineAndLandingClearThePointsAndTheFieldRequest() {
            Take(0);
            _boardSystem.ServerDecline(_requester);

            Assert.AreEqual(0, _active.PoiStates.Count);
            Assert.AreEqual(0, _fieldRequests.Requests.Count);

            Take(0);
            Fly(1);
            Assert.AreEqual(0, _active.PoiStates.Count);
            Assert.AreEqual(0, _fieldRequests.Requests.Count);
        }

        [Test]
        public void ThePublishedFieldPlacesEveryPointOpensTheRegularOnesAndSpawnsOnlyTheirPlatforms() {
            WithoutChain();
            Take(0);
            int count = _active.PoiStates.Count;
            List<FieldPoiPlaced> placed = new();
            for (int i = 0; i < count; i++)
                placed.Add(new FieldPoiPlaced(i, new Vector3(100f * (i + 1), 50f, 7f)));

            _fieldListener.ServerOnPointsPlaced(placed);

            for (int i = 0; i < count; i++) {
                ContractPoiState point = _active.PoiStates[i];
                Assert.AreEqual(placed[i].Position, point.Position, $"Point {i}.");
                ContractPoiStatus status = point.Role == ContractPoiRole.Regular ? ContractPoiStatus.Open : ContractPoiStatus.Closed;
                Assert.AreEqual(status, point.Status, $"Point {i}.");
            }

            Assert.AreEqual(count - 1, _platforms.Spawned.Count);
            Assert.AreEqual(placed[0].Position, _platforms.Spawned[0]);
        }

        [Test]
        public void TheFieldTakenDownTakesThePlatformsDown() {
            Take(0);
            _fieldListener.ServerOnPointsPlaced(new List<FieldPoiPlaced> { new(0, Vector3.one) });
            _fieldListener.ServerOnFieldCleared();

            Assert.AreEqual(0, _platforms.Spawned.Count);
            Assert.That(_platforms.DespawnCount, Is.GreaterThan(0));
        }

        [Test]
        public void PickingAPointsHintFinishesItCountsItAndTellsEveryone() {
            WithoutChain();
            PlaceAll();

            _progress.ServerOnHintPicked(0, null);

            Assert.AreEqual(ContractPoiStatus.Done, _active.PoiStates[0].Status);
            Assert.AreEqual(1, _active.HintsFound);
            Assert.AreEqual(1, _active.Announcements.Count);
            StringAssert.StartsWith("Hint 1/", _active.Announcements[0]);
        }

        [Test]
        public void AHintOfADonePointOrOfTheClosedParcelPointChangesNothing() {
            WithoutChain();
            PlaceAll();
            _progress.ServerOnHintPicked(0, null);
            int parcel = _active.PoiStates.Count - 1;

            _progress.ServerOnHintPicked(0, null);
            _progress.ServerOnHintPicked(parcel, null);
            _progress.ServerOnHintPicked(99, null);

            Assert.AreEqual(1, _active.HintsFound);
            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[parcel].Status);
        }

        [Test]
        public void WhenEveryRegularPointIsDone_ThenTheParcelPointOpensWithItsPlatform() {
            WithoutChain();
            PlaceAll();
            int parcel = _active.PoiStates.Count - 1;
            int platformsBefore = _platforms.Spawned.Count;

            for (int i = 0; i < parcel; i++) {
                Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[parcel].Status, $"The parcel point opened after {i} points.");
                _progress.ServerOnHintPicked(i, null);
            }

            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[parcel].Status);
            Assert.AreEqual(platformsBefore + 1, _platforms.Spawned.Count);
            Assert.AreEqual(_active.PoiStates[parcel].Position, _platforms.Spawned[_platforms.Spawned.Count - 1]);
            Assert.AreEqual(parcel, _active.HintsFound);
        }

        [Test]
        public void AChainAsksTheFieldForAChainAndOpensOnlyItsFirstPoint() {
            PlaceAll();

            Assert.IsTrue(_fieldRequests.Chain.IsChain);
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
            for (int i = 1; i < _active.PoiStates.Count; i++) {
                Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[i].Status, $"Point {i}.");
                Assert.AreEqual(FakeConstellations.NORTH, _active.PoiStates[i].ConstellationId, $"Point {i}.");
            }

            Assert.AreEqual(1, _platforms.Spawned.Count);
        }

        [Test]
        public void AChainHintPutsTheNextPointInTheFieldHintedClearsTheOldLinesAndNamesTheConstellation() {
            PlaceAll();

            _progress.ServerOnHintPicked(0, null);

            Assert.AreEqual(ContractPoiStatus.Done, _active.PoiStates[0].Status);
            Assert.AreEqual(ContractPoiStatus.Hinted, _active.PoiStates[1].Status);
            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[2].Status);
            Assert.AreEqual(2, _platforms.Spawned.Count);
            Assert.AreEqual(0, _sky.Shown.Count, "The lines show only once a player has looked at the constellation.");
            Assert.AreEqual(1, _sky.HideCount);
            StringAssert.Contains("find north stars in the sky and fly toward it, about 100 m", _active.Announcements[0]);
        }

        [Test]
        public void AHintedPointsHintChangesNothingUntilItIsFound() {
            PlaceAll();
            _progress.ServerOnHintPicked(0, null);

            _progress.ServerOnHintPicked(1, null);

            Assert.AreEqual(ContractPoiStatus.Hinted, _active.PoiStates[1].Status);
            Assert.AreEqual(1, _active.HintsFound);
        }

        [Test]
        public void TheLastHintOfAChainLeadsToTheParcelPoint() {
            PlaceAll();
            int parcel = _active.PoiStates.Count - 1;
            for (int i = 0; i < parcel; i++) {
                _progress.ServerOnHintPicked(i, null);
                if (i + 1 < parcel)
                    Discover(i + 1);
            }

            Assert.AreEqual(ContractPoiStatus.Hinted, _active.PoiStates[parcel].Status);
            StringAssert.StartsWith("Every point is done: find north stars in the sky",_active.Announcements[_active.Announcements.Count - 1]);
        }

        [Test]
        public void TheFieldTakenDownClearsTheSky() {
            PlaceAll();
            _fieldListener.ServerOnFieldCleared();

            Assert.AreEqual(1, _sky.HideCount);
        }

        [Test]
        public void AContractWhoseParcelIsOnBoardWaitsAtTheNextStationAndEndsWhenTheShipLeavesWithoutDelivering() {
            Take(0);
            _active.ServerSetParcelState(ContractParcelState.OnBoard);
            Fly(1);

            Assert.IsTrue(_active.HasContract, "The contract ended on landing with its parcel on board.");
            StringAssert.StartsWith("Put the parcel", _active.Announcements[_active.Announcements.Count - 1]);

            _shipRun.Set(ShipRunPhase.Takeoff, 1);
            Assert.IsFalse(_active.HasContract);
        }

        [Test]
        public void AContractWhoseParcelWasNotTakenEndsOnLanding() {
            Take(0);
            Fly(1);

            Assert.IsFalse(_active.HasContract);
        }

        [Test]
        public void TakingOffWithTheContractTakenAtThisStationKeepsIt() {
            Take(0);
            _shipRun.Set(ShipRunPhase.Takeoff, 0);

            Assert.IsTrue(_active.HasContract);
        }

        [Test]
        public void ASightingOfTheHintedConstellationShowsItsLinesOnceAndOthersAreIgnored() {
            FakeSkyModel skyModel = new();
            ContractSightingService sighting = new(_active, skyModel, _sky, _stateService, _sky);
            PlaceAll();
            _progress.ServerOnHintPicked(0, null);

            sighting.ServerOnSighted(FakeConstellations.EAST);
            Assert.AreEqual(0, _sky.Shown.Count, "A constellation no point waits for was shown.");

            sighting.ServerOnSighted(FakeConstellations.NORTH);
            CollectionAssert.AreEqual(new[] { FakeConstellations.NORTH }, _sky.Shown);
            StringAssert.StartsWith("north stars is in the sky", _active.Announcements[_active.Announcements.Count - 1]);

            skyModel.ConstellationId = FakeConstellations.NORTH;
            sighting.ServerOnSighted(FakeConstellations.NORTH);
            Assert.AreEqual(1, _sky.Shown.Count, "A second player's sighting showed it again.");
        }

        [Test]
        public void WithObservatoriesEveryPointGetsAConstellationAndTheFieldSpreadsTheObservatories() {
            WithObservatories();
            Take(0);

            int regular = _active.RegularPoiCount;
            IReadOnlyList<ContractPoiState> points = _active.PoiStates;
            Assert.AreEqual(regular + OBSERVATORIES + 1, points.Count);
            Assert.IsFalse(_fieldRequests.Chain.IsChain);
            for (int i = 0; i < points.Count; i++) {
                ContractPoiRole role = i < regular ? ContractPoiRole.Regular : i < points.Count - 1 ? ContractPoiRole.Observatory : ContractPoiRole.Parcel;
                Assert.AreEqual(role, points[i].Role, $"Point {i}.");
                Assert.AreEqual(role == ContractPoiRole.Regular, string.IsNullOrEmpty(points[i].ConstellationId) == false, $"Point {i}.");
                Assert.AreEqual(role == ContractPoiRole.Observatory, _fieldRequests.Requests[i].IsSpread, $"Point {i}.");
            }

            Assert.AreNotEqual(points[0].ConstellationId, points[1].ConstellationId);
        }

        [Test]
        public void WithObservatoriesEverythingButTheParcelPointIsOpenAtOnceAndKeepsItsConstellation() {
            WithObservatories();
            Take(0);
            string constellation = _active.PoiStates[0].ConstellationId;
            PlaceAll();

            int parcel = _active.PoiStates.Count - 1;
            for (int i = 0; i < parcel; i++)
                Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[i].Status, $"Point {i}.");

            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[parcel].Status);
            Assert.AreEqual(constellation, _active.PoiStates[0].ConstellationId);
        }

        [Test]
        public void EveryFoundCardLoadedStartsTheSearchForTheirConstellationsAndItsEndOpensTheParcelPoint() {
            WithObservatories();
            PlaceAll();
            int regular = _active.RegularPoiCount;
            int parcel = _active.PoiStates.Count - 1;
            List<string> expected = new();
            Assert.IsFalse(_observatory.ServerTryLoadCard(0), "A card nobody found was loaded.");
            Assert.IsFalse(_observatory.ServerTryLoadCard(regular), "An observatory was loaded as a card.");
            for (int i = 0; i < regular; i++) {
                Assert.IsFalse(_course.IsRunning, $"The search started with {i} cards.");
                expected.Add(_active.PoiStates[i].ConstellationId);
                _progress.ServerOnHintPicked(i, null);
                Assert.IsTrue(_observatory.ServerTryLoadCard(i));
                Assert.IsFalse(_observatory.ServerTryLoadCard(i), "A card was loaded twice.");
            }

            Assert.IsTrue(_course.IsRunning);
            CollectionAssert.AreEqual(expected, _course.Started);
            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[parcel].Status);

            _course.Complete();
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[parcel].Status);
            for (int i = regular; i < parcel; i++)
                Assert.AreEqual(ContractPoiStatus.Done, _active.PoiStates[i].Status, $"Observatory {i}.");
        }

        [Test]
        public void FindingEveryCardSendsTheCrewToAnObservatoryAndLeavesTheParcelPointClosed() {
            WithObservatories();
            PlaceAll();
            for (int i = 0; i < _active.RegularPoiCount; i++)
                _progress.ServerOnHintPicked(i, null);

            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[_active.PoiStates.Count - 1].Status);
            StringAssert.Contains("observatory", _active.Announcements[_active.Announcements.Count - 1]);
        }

        [Test]
        public void TheEndOfTheFieldStopsTheSearchAndACourseOfSomethingElseOpensNothing() {
            WithObservatories();
            PlaceAll();
            int parcel = _active.PoiStates.Count - 1;
            for (int i = 0; i < _active.RegularPoiCount; i++) {
                _progress.ServerOnHintPicked(i, null);
                _observatory.ServerTryLoadCard(i);
            }

            _observatory.ServerOnFieldCleared();
            Assert.IsFalse(_course.IsRunning);

            _course.Complete();
            Assert.AreEqual(ContractPoiStatus.Closed, _active.PoiStates[parcel].Status);
        }

        [Test]
        public void ALostCardIsLaidOutAgainAndItsPointOpensAgainButALoadedOneIsNot() {
            WithObservatories();
            PlaceAll();
            GameObject first = new("card");
            GameObject again = new("card again");
            _cards.ServerAdd(0, first, () => again);
            _progress.ServerOnHintPicked(0, null);

            _cards.ServerRestoreLost();
            Assert.AreEqual(ContractPoiStatus.Done, _active.PoiStates[0].Status, "A card that is there was laid out again.");

            Object.DestroyImmediate(first);
            _cards.ServerRestoreLost();
            Assert.AreEqual(ContractPoiStatus.Open, _active.PoiStates[0].Status);
            Assert.AreEqual(0, _active.HintsFound);

            _progress.ServerOnHintPicked(0, null);
            _observatory.ServerTryLoadCard(0);
            Object.DestroyImmediate(again);
            _cards.ServerRestoreLost();
            Assert.AreEqual(ContractPoiStatus.Loaded, _active.PoiStates[0].Status);
        }

        [Test]
        public void MorePlayersInBuildPlanThePointsAndTheFieldRequestAgain() {
            PoiVariantDefinition duo = WithDuoVariant();
            Take(0);
            _replanSystem.Tick();
            Assert.IsFalse(HasVariant(duo));

            _crew.ServerAlivePlayers = 2;
            _replanSystem.Tick();

            Assert.IsTrue(HasVariant(duo));
            Assert.AreEqual(_active.PoiStates.Count, _fieldRequests.Requests.Count);
            Assert.IsTrue(HasRequestFor(duo));
            Assert.AreEqual(3, _active.RegularPoiCount);
        }

        [Test]
        public void FewerPlayersInBuildDropAVariantTheyCannotPlay() {
            PoiVariantDefinition duo = WithDuoVariant();
            _crew.ServerAlivePlayers = 2;
            Take(0);
            Assert.IsTrue(HasVariant(duo));

            _crew.ServerAlivePlayers = 1;
            _replanSystem.Tick();

            Assert.IsFalse(HasVariant(duo));
            Assert.IsFalse(HasRequestFor(duo));
            Assert.AreEqual(4, _active.PoiStates.Count);
        }

        [Test]
        public void NothingIsPlannedAgainAfterTakeoff() {
            PoiVariantDefinition duo = WithDuoVariant();
            Take(0);
            _replanSystem.Tick();
            _shipRun.Set(ShipRunPhase.Takeoff, 0);

            _crew.ServerAlivePlayers = 2;
            _replanSystem.Tick();

            Assert.IsFalse(HasVariant(duo));
            Assert.IsFalse(HasRequestFor(duo));
        }

        [Test]
        public void AContractWhoseParcelIsBeingDeliveredIsNotPlannedAgain() {
            PoiVariantDefinition duo = WithDuoVariant();
            Take(0);
            _active.ServerSetParcelState(ContractParcelState.OnBoard);
            Fly(1);
            _replanSystem.Tick();
            Assert.IsTrue(_active.HasContract);
            List<ContractPoiState> before = new(_active.PoiStates);

            _crew.ServerAlivePlayers = 2;
            _replanSystem.Tick();

            CollectionAssert.AreEqual(before, _active.PoiStates);
            Assert.IsFalse(HasVariant(duo));
        }

        [Test]
        public void TheSameContractAndCrewPlanTheSamePoints() {
            WithDuoVariant();
            _crew.ServerAlivePlayers = 2;
            Take(0);
            List<ContractPoiState> first = new(_active.PoiStates);

            _crew.ServerAlivePlayers = 1;
            _replanSystem.Tick();
            _crew.ServerAlivePlayers = 2;
            _replanSystem.Tick();

            CollectionAssert.AreEqual(first, _active.PoiStates);
        }

        // A variant for two players at least, with its own zone, so its field request can be told apart; weighted so
        // it always comes up when it may.
        private PoiVariantDefinition WithDuoVariant() {
            PoiVariantDefinition duo = _assets.CreateVariant("duo");
            ContractTestAssets.SetInt(duo, "_minPlayers", 2);
            ContractTestAssets.SetFloat(duo, "_zoneRadius", 99f);
            foreach (ContractDefinition contract in _contracts)
                ContractTestAssets.SetWeightedList(contract, "_poiVariants", new Object[] { _variant, duo }, new[] { 1f, 1000f });

            return duo;
        }

        private bool HasVariant(PoiVariantDefinition variant) {
            foreach (ContractPoiState point in _active.PoiStates) {
                if (point.Role == ContractPoiRole.Regular && point.VariantId == variant.Id)
                    return true;
            }

            return false;
        }

        private bool HasRequestFor(PoiVariantDefinition variant) {
            foreach (FieldPoiRequest request in _fieldRequests.Requests) {
                if (Mathf.Approximately(request.ClearRadiusMeters, variant.ClearRadius))
                    return true;
            }

            return false;
        }

        private void WithObservatories() {
            WithoutChain();
            foreach (ContractDefinition contract in _contracts) {
                ContractTestAssets.SetReference(contract, "_observatoryVariant", _observatoryVariant);
                ContractTestAssets.SetInt(contract, "_observatoryCount", OBSERVATORIES);
            }
        }

        private void WithoutChain() {
            foreach (ContractDefinition contract in _contracts)
                ContractTestAssets.SetBool(contract, "_isConstellationChain", false);
        }

        // What the discovery system does when the ship comes near.
        private void Discover(int index) {
            ContractPoiState state = _active.PoiStates[index];
            state.Status = ContractPoiStatus.Open;
            _active.ServerSetPoiStates(index, state);
        }

        private void PlaceAll() {
            Take(0);
            List<FieldPoiPlaced> placed = new();
            for (int i = 0; i < _active.PoiStates.Count; i++)
                placed.Add(new FieldPoiPlaced(i, new Vector3(100f * (i + 1), 50f, 7f), i == 0 ? null : FakeConstellations.NORTH));

            _fieldListener.ServerOnPointsPlaced(placed);
        }

        private ContractRequestStatus Take(int offerIndex) {
            _boardSystem.ServerOpen(_requester, _boardObject.transform);
            return _boardSystem.ServerTake(_requester, offerIndex);
        }

        private void Fly(int nextLoopIndex) {
            int loopIndex = nextLoopIndex - 1;
            _shipRun.Set(ShipRunPhase.Takeoff, loopIndex);
            _shipRun.Set(ShipRunPhase.Cruise, loopIndex);
            _shipRun.Set(ShipRunPhase.Landing, loopIndex);
            _shipRun.Set(ShipRunPhase.Build, nextLoopIndex);
        }
    }
}
