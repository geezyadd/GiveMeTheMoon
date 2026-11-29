using Features.ContractModule.Data;
using Features.ContractModule.Scripts.Configurations;
using Features.ContractModule.Scripts.Core;
using Features.ContractModule.Scripts.Server;
using Features.ShipModule.Scripts;
using Mirror;
using NUnit.Framework;
using UnityEngine;

namespace Features.ContractModule.Editor.Tests {
    // The server side of the board through its real services and systems, over fake synced models: taking and
    // declining, the lock in flight, and what landing, a wreck and a run reset do.
    public sealed class ContractLifecycleTests {
        private ContractTestAssets _assets;
        private FakeShipRunModel _shipRun;
        private FakeContractBoard _board;
        private FakeActiveContract _active;
        private ContractWritersBindingModel _writers;
        private ContractRunSystem _runSystem;
        private ContractBoardSystem _boardSystem;
        private GameObject _player;
        private GameObject _boardObject;
        private ContractBoardRequester _requester;

        [SetUp]
        public void SetUp() {
            _assets = new ContractTestAssets();
            PoiVariantDefinition variant = _assets.CreateVariant("poi");
            ContractTierCatalog catalog = _assets.CreateCatalog(new ContractTierSpec(
                0,
                2,
                3,
                1f,
                _assets.CreateContract("one", 100, variant),
                _assets.CreateContract("two", 200, variant),
                _assets.CreateContract("three", 300, variant)));
            ContractBoardConfiguration configuration = _assets.Create<ContractBoardConfiguration>("board");
            _shipRun = new FakeShipRunModel();
            _board = new FakeContractBoard();
            _active = new FakeActiveContract();
            _writers = new ContractWritersBindingModel();
            ContractStateService state = new(_writers, new ContractOfferService(new ContractTierSelector(catalog), new ContractWeightedPicker()));
            _runSystem = new ContractRunSystem(_shipRun, _board, _writers, state, new ContractArrivalHandler(state), new FixedRunSeedSource());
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
            _runSystem.Dispose();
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
