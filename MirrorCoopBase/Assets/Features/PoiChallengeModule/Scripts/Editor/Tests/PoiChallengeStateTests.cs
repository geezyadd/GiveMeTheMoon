using Features.NetworkModelModule.Scripts;
using NUnit.Framework;

namespace Features.PoiChallengeModule.Editor.Tests {
    public sealed class PoiChallengeStateTests {
        private static readonly PlayerKey _player = new("player");
        private static readonly PlayerKey _other = new("other");

        [Test]
        public void AChallengeWaitsWithNothingDone() {
            PoiChallengeState state = PoiChallengeState.CreateWaiting(3);

            Assert.AreEqual(PoiChallengePhase.Waiting, state.Phase);
            Assert.AreEqual(0, state.Done);
            Assert.AreEqual(3, state.Total);
            Assert.IsFalse(state.IsCompleted);
        }

        [Test]
        public void ProgressStaysWithinTheStepsAndSurvivesAStop() {
            PoiChallengeState state = PoiChallengeState.CreateWaiting(3).WithRunning().WithDone(2).WithStopped();

            Assert.AreEqual(PoiChallengePhase.Waiting, state.Phase);
            Assert.AreEqual(2, state.Done);
            Assert.AreEqual(3, state.WithDone(7).Done);
            Assert.AreEqual(0, state.WithDone(-1).Done);
        }

        [Test]
        public void CompletingDoesEveryStepAndRemembersWhoDidIt() {
            PoiChallengeState state = PoiChallengeState.CreateWaiting(3).WithRunning().WithCompleted(_player);

            Assert.IsTrue(state.IsCompleted);
            Assert.AreEqual(3, state.Done);
            Assert.AreEqual(_player, state.CompletedBy);
        }

        [Test]
        public void ACompletedChallengeNeverStartsOrChangesAgain() {
            PoiChallengeState state = PoiChallengeState.CreateWaiting(2).WithCompleted(_player);

            Assert.AreEqual(state, state.WithRunning());
            Assert.AreEqual(state, state.WithStopped());
            Assert.AreEqual(state, state.WithDone(0));
            Assert.AreEqual(_player, state.WithCompleted(_other).CompletedBy);
        }

        [Test]
        public void TheWholeCrewCompletesWithNoPlayer() =>
            Assert.IsTrue(PoiChallengeState.CreateWaiting(1).WithCompleted(default).CompletedBy.IsEmpty);
    }
}
