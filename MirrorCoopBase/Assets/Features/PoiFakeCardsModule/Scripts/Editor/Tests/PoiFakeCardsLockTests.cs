using System.Collections.Generic;
using Features.PoiFakeCardsModule.Core;
using NUnit.Framework;

namespace Features.PoiFakeCardsModule.Editor.Tests {
    public sealed class PoiFakeCardsLockTests {
        private const uint NOBODY = PoiFakeCardsLock.NOBODY;
        private const uint HOST = 5;
        private const uint FRIEND = 9;
        private const int SET = 1;
        private const int NEXT_SET = 2;
        private const int NO_SET = 0;
        private const int PLATES = 6;
        private const double GIVE_UP_TIME = 10d;

        private static readonly PoiFakeCardsTimes _times = new(2f, 4f);
        private static readonly string[] _none = new string[0];

        private PoiFakeCardsLock _lock;

        [SetUp]
        public void SetUp() =>
            _lock = new PoiFakeCardsLock();

        [Test]
        public void WhenAPlayerSitsDownWhileASetRuns_ThenTheyAreLockedInAndTheDomeCloses() {
            Assert.AreEqual(PoiFakeCardsLockChange.None, _lock.Step(NOBODY, SET));

            Assert.AreEqual(PoiFakeCardsLockChange.Closed, _lock.Step(HOST, SET));
            Assert.AreEqual(HOST, _lock.LockedPlayer);
            Assert.AreEqual(PoiFakeCardsLockChange.None, _lock.Step(HOST, SET));
        }

        [Test]
        public void WhenNoSetRuns_ThenASitterIsNotLockedIn() {
            Assert.AreEqual(PoiFakeCardsLockChange.None, _lock.Step(HOST, NO_SET));

            Assert.IsFalse(_lock.IsLocked);
            Assert.IsTrue(_lock.CanLeave(HOST));
        }

        [Test]
        public void WhenTheLockedPlayerPressesEShort_ThenTheyMayNotLeave() {
            _lock.Step(HOST, SET);

            Assert.IsFalse(_lock.CanLeave(HOST));
            Assert.AreEqual(PoiFakeCardsLockChange.None, _lock.Step(HOST, SET));
        }

        [Test]
        public void WhenTheSetChangesAfterAWrongCard_ThenTheSitterStaysLockedIn() {
            _lock.Step(HOST, SET);

            Assert.AreEqual(PoiFakeCardsLockChange.None, _lock.Step(HOST, NEXT_SET));
            Assert.AreEqual(HOST, _lock.LockedPlayer);
        }

        [Test]
        public void WhenTheLockedPlayerGivesUp_ThenTheyAreLetGoAndTheRiddleMakesANewSet() {
            List<string> catalog = new();
            for (int i = 0; i < PLATES * 2; i++)
                catalog.Add("c" + i);
            PoiFakeCardsRiddle riddle = new(_times, PLATES, new System.Random(3));
            riddle.TryMakeSet(catalog, _none);
            string firstAnswer = riddle.AnswerId;
            _lock.Step(HOST, riddle.SetNumber);

            Assert.IsTrue(_lock.TryGiveUp(HOST));
            Assert.IsTrue(riddle.TryGiveUp(GIVE_UP_TIME));
            Assert.IsFalse(riddle.IsShown(GIVE_UP_TIME));
            Assert.IsTrue(riddle.TryMakeSet(catalog, _none));

            Assert.IsFalse(_lock.IsLocked);
            Assert.AreNotEqual(firstAnswer, riddle.AnswerId);
            Assert.IsFalse(riddle.IsShown(GIVE_UP_TIME + _times.NewSetDelaySeconds - 0.1d));
            Assert.IsTrue(riddle.IsShown(GIVE_UP_TIME + _times.NewSetDelaySeconds));
        }

        [Test]
        public void WhenAnyoneButTheLockedPlayerAsksToGiveUp_ThenItIsRefused() {
            _lock.Step(HOST, SET);

            Assert.IsFalse(_lock.TryGiveUp(FRIEND));
            Assert.AreEqual(HOST, _lock.LockedPlayer);
        }

        [Test]
        public void WhenTheRiddleIsSolved_ThenTheDomeOpens() {
            _lock.Step(HOST, SET);

            Assert.AreEqual(PoiFakeCardsLockChange.Opened, _lock.Step(HOST, NO_SET));
            Assert.IsTrue(_lock.CanLeave(HOST));
        }

        [Test]
        public void WhenTheLockedPlayerIsGoneFromTheSeat_ThenTheDomeOpens() {
            _lock.Step(HOST, SET);

            Assert.AreEqual(PoiFakeCardsLockChange.Opened, _lock.Step(NOBODY, SET));
            Assert.IsFalse(_lock.IsLocked);
        }

        [Test]
        public void WhenTheDomeOpenedAndSomeoneSitsDown_ThenTheNextSitterIsLockedInAgain() {
            _lock.Step(HOST, SET);
            _lock.TryGiveUp(HOST);
            _lock.Step(NOBODY, NEXT_SET);

            Assert.AreEqual(PoiFakeCardsLockChange.Closed, _lock.Step(FRIEND, NEXT_SET));
            Assert.AreEqual(FRIEND, _lock.LockedPlayer);
        }

        [Test]
        public void WhenNoSetRuns_ThenGivingUpChangesNothingInTheRiddle() {
            PoiFakeCardsRiddle riddle = new(_times, PLATES, new System.Random(3));

            Assert.IsFalse(riddle.TryGiveUp(GIVE_UP_TIME));
        }
    }
}
