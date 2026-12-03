using System.Collections.Generic;
using Features.PoiDanceModule.Core;
using NUnit.Framework;

namespace Features.PoiDanceModule.Editor.Tests {
    // The dance's server rules over fake dancers: three rounds of 12, 9 and 7 s, a 0.3 s grace, 2 s after a pass,
    // 4 s after a failure, 5 s of chorus and a 0.5 s lead.
    public sealed class PoiDanceGameTests {
        private const double LEAD = 0.5d;
        private const double GRACE = 0.31d;
        private const string HOST = "host";
        private const string CLIENT = "client";

        private static readonly int[] _dances = { 10, 11, 12, 13, 14, 15 };

        private PoiDanceGame _game;
        private double _now;

        [SetUp]
        public void SetUp() {
            _game = new PoiDanceGame(new PoiDanceSettings(new List<float> { 12f, 9f, 7f }, 2f, 4f, 5f, 0.3f, 0.5f), _dances, new System.Random(7));
            _now = 100d;
        }

        [Test]
        public void ItStartsOnlyWhenEveryLivePlayerIsOnTheFloor() {
            Assert.IsFalse(_game.TryStart(_now, Crew(OnFloor(HOST, 0), OffFloor(CLIENT))));
            Assert.IsTrue(_game.TryStart(_now, Crew(OnFloor(HOST, 0), Dead(CLIENT))), "A dead player is not waited for.");
            Assert.AreEqual(PoiDancePhase.Round, _game.Phase);
            Assert.AreEqual(_now + LEAD, _game.RoundStartsAt, 1e-6);
            Assert.AreEqual(_now + LEAD + 12d, _game.RoundEndsAt, 1e-6);
        }

        [Test]
        public void NobodyAliveCannotStart() =>
            Assert.IsFalse(_game.TryStart(_now, Crew(Dead(HOST))));

        [Test]
        public void TheRightDanceOfEveryoneAtTheEndPassesTheRound() {
            Start(HOST, CLIENT);
            int dance = _game.DanceIndex;

            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.RoundEndsAt - 0.1d, Crew(Dancing(HOST, dance), Dancing(CLIENT, dance))));
            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, dance), Dancing(CLIENT, dance))));
            Assert.AreEqual(1, _game.RoundsPassed);
            Assert.AreEqual(PoiDancePhase.Passed, _game.Phase);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void AWrongEndedUnavailableOrMisplacedDanceFailsAfterTheGrace(int fault) {
            Start(HOST);
            int dance = _game.DanceIndex;
            PoiDancer host = fault switch {
                0 => Dancing(HOST, OtherThan(dance)),
                1 => new PoiDancer(HOST, true, true, true, true, false, dance),
                2 => new PoiDancer(HOST, true, true, true, false, true, dance),
                3 => new PoiDancer(HOST, true, false, true, true, true, dance),
                _ => new PoiDancer(HOST, true, true, false, true, true, dance)
            };

            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.RoundEndsAt + 0.1d, Crew(host)));
            Assert.AreEqual(PoiDanceTickResult.RoundFailed, _game.Tick(_game.RoundEndsAt + GRACE, Crew(host)));
            Assert.AreEqual(0, _game.RoundsPassed);
        }

        [Test]
        public void TheDanceCanBeFixedUntilTheEnd() {
            Start(HOST);
            int dance = _game.DanceIndex;
            _game.Tick(_game.RoundStartsAt + 1d, Crew(Dancing(HOST, OtherThan(dance))));

            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, dance))));
        }

        [Test]
        public void AClientsLateSignalWithinTheGraceStillPasses() {
            Start(HOST, CLIENT);
            int dance = _game.DanceIndex;
            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, dance), Dancing(CLIENT, OtherThan(dance)))));

            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt + 0.2d, Crew(Dancing(HOST, dance), Dancing(CLIENT, dance))));
        }

        [Test]
        public void AFailureKeepsThePassedRoundsAndRestartsByItselfWithAnotherDance() {
            Start(HOST);
            PassRound(HOST);
            _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0)));
            int failedDance = _game.DanceIndex;
            _game.Tick(_game.RoundEndsAt + GRACE, Crew(OnFloor(HOST, 0)));
            Assert.AreEqual(PoiDancePhase.Failed, _game.Phase);

            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.PhaseEndsAt - 0.1d, Crew(OnFloor(HOST, 0))));
            Assert.AreEqual(PoiDanceTickResult.RoundStarted, _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0))));
            Assert.AreEqual(1, _game.RoundsPassed);
            Assert.AreNotEqual(failedDance, _game.DanceIndex);
            Assert.AreEqual(_game.RoundStartsAt + 9d, _game.RoundEndsAt, 1e-6, "The second round again.");
        }

        [Test]
        public void AfterAFailureTheCrewNotBackUpWaitsForTheButton() {
            Start(HOST);
            _game.Tick(_game.RoundEndsAt + GRACE, Crew(OffFloor(HOST)));

            Assert.AreEqual(PoiDanceTickResult.Stopped, _game.Tick(_game.PhaseEndsAt, Crew(new PoiDancer(HOST, true, true, false, true, false, 0))));
            Assert.AreEqual(PoiDancePhase.Waiting, _game.Phase);
        }

        [Test]
        public void ADanceNeverRepeatsRightAwayAndPassedOnesNotWhileOthersAreLeft() {
            Start(HOST);
            List<int> passed = new();
            for (int round = 0; round < 3; round++) {
                int dance = _game.DanceIndex;
                CollectionAssert.DoesNotContain(passed, dance);
                passed.Add(dance);
                PassRound(HOST);
                if (round < 2)
                    _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0)));
            }
        }

        [Test]
        public void TheChooserTakesAPassedDanceButNotTheLastWhenNoNewOneIsLeft() {
            PoiDanceChooser chooser = new();
            int[] dances = { 1, 2, 3, 4 };
            for (int seed = 0; seed < 50; seed++) {
                int pick = chooser.Choose(dances, 4, new[] { 1, 2, 3 }, new System.Random(seed));
                Assert.AreNotEqual(4, pick);
            }
        }

        [Test]
        public void APlayerWhoDiedOrLeftIsNoLongerWaitedFor() {
            Start(HOST, CLIENT);
            int dance = _game.DanceIndex;

            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, dance), Dead(CLIENT))));
            Start2ndRound();
            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, _game.DanceIndex))));
        }

        [Test]
        public void ANewPlayerIsWaitedForFromTheNextRoundOn() {
            Start(HOST);
            int dance = _game.DanceIndex;
            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(HOST, dance), OffFloor(CLIENT))),
                "Not waited for in the round they joined.");

            _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0), OnFloor(CLIENT, 0)));
            int next = _game.DanceIndex;
            Assert.AreEqual(PoiDanceTickResult.RoundFailed,
                _game.Tick(_game.RoundEndsAt + GRACE, Crew(Dancing(HOST, next), OnFloor(CLIENT, 0))));
        }

        [Test]
        public void NobodyOfTheRoundAliveStopsItAndKeepsThePassedRounds() {
            Start(HOST);
            PassRound(HOST);
            _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0)));

            Assert.AreEqual(PoiDanceTickResult.Stopped, _game.Tick(_game.RoundStartsAt + 1d, Crew(Dead(HOST))));
            Assert.AreEqual(PoiDancePhase.Waiting, _game.Phase);
            Assert.AreEqual(1, _game.RoundsPassed);
        }

        [Test]
        public void TheThirdRoundLeadsToTheChorusThenTheChallengeIsCompletedOnce() {
            Start(HOST);
            for (int round = 0; round < 3; round++) {
                PassRound(HOST);
                if (round < 2)
                    _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0)));
            }

            Assert.AreEqual(PoiDancePhase.Chorus, _game.Phase);
            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.PhaseEndsAt - 0.1d, Crew(OffFloor(HOST))), "No checks in the chorus.");
            Assert.AreEqual(PoiDanceTickResult.Completed, _game.Tick(_game.PhaseEndsAt, Crew(OffFloor(HOST))));
            Assert.AreEqual(PoiDanceTickResult.None, _game.Tick(_game.PhaseEndsAt + 10d, Crew(OnFloor(HOST, 0))));
            Assert.IsFalse(_game.TryStart(_now + 100d, Crew(OnFloor(HOST, 0))), "A completed dance never starts again.");
        }

        private void Start(params string[] keys) {
            List<PoiDancer> crew = new();
            foreach (string key in keys)
                crew.Add(OnFloor(key, 0));

            Assert.IsTrue(_game.TryStart(_now, crew));
        }

        private void Start2ndRound() =>
            _game.Tick(_game.PhaseEndsAt, Crew(OnFloor(HOST, 0)));

        private void PassRound(string key) =>
            Assert.AreEqual(PoiDanceTickResult.RoundPassed, _game.Tick(_game.RoundEndsAt, Crew(Dancing(key, _game.DanceIndex))));

        private static int OtherThan(int dance) =>
            dance == _dances[0] ? _dances[1] : _dances[0];

        private static List<PoiDancer> Crew(params PoiDancer[] dancers) =>
            new(dancers);

        private static PoiDancer Dancing(string key, int dance) =>
            new(key, true, true, true, true, true, dance);

        private static PoiDancer OnFloor(string key, int lastEmote) =>
            new(key, true, true, true, true, false, lastEmote);

        private static PoiDancer OffFloor(string key) =>
            new(key, true, false, true, true, false, 0);

        private static PoiDancer Dead(string key) =>
            new(key, false, false, false, false, false, 0);
    }
}
