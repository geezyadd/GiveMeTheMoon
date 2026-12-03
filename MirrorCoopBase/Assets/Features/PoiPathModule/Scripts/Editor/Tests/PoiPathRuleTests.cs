using Features.PoiPathModule.Core;
using NUnit.Framework;
using UnityEngine;

namespace Features.PoiPathModule.Editor.Tests {
    // The walk check on a bridge of four 10 m strips between an 8 m start and an 8 m finish, 15 m wide.
    public sealed class PoiPathRuleTests {
        private const float STEP = 0.02f;
        private const int FINISH = 5;

        private static readonly PoiPathRuleSettings _settings = new(0.25f, 0.2f);

        private readonly IPoiPathShape _shape = new PoiStripPathShape(8f, 10f, 4, 8f, 15f, 7f, 1f);
        private readonly PoiPathRule _rule = new();

        [Test]
        public void TheStartGivesTheMark() {
            PoiPathWalkerState state = Stand(PoiPathWalkerState.Unmarked, Section(0));

            Assert.IsTrue(state.HasMark);
            Assert.AreEqual(PoiPathSections.START, state.Section);
        }

        [Test]
        public void WalkingEveryStripFromTheStartReachesTheFinishWithTheMark() {
            PoiPathWalkerState state = WalkTo(FINISH);

            Assert.IsTrue(state.HasMark);
            Assert.AreEqual(FINISH, state.Section);
            Assert.IsTrue(_rule.HasFinished(_shape, state));
        }

        [Test]
        public void SkippingAStripTakesTheMark() {
            PoiPathWalkerState state = WalkTo(1);

            state = Stand(state, Section(3));

            Assert.IsFalse(state.HasMark);
            Assert.IsFalse(_rule.HasFinished(_shape, Stand(state, Section(FINISH))));
        }

        [Test]
        public void TheStartLeadsOnlyToTheFirstStrip() =>
            Assert.IsFalse(Stand(Stand(PoiPathWalkerState.Unmarked, Section(0)), Section(2)).HasMark);

        [Test]
        public void TheFinishOnlyFromTheLastStrip() {
            PoiPathWalkerState state = Stand(WalkTo(3), Section(FINISH));

            Assert.IsFalse(state.HasMark);
        }

        [Test]
        public void GoingBackToAnyEarlierStripKeepsTheMark() {
            PoiPathWalkerState state = Stand(WalkTo(4), Section(1));

            Assert.IsTrue(state.HasMark);
            Assert.AreEqual(1, state.Section);
        }

        [Test]
        public void ArrivingInTheMiddleWithoutTheMarkGivesNone() {
            PoiPathWalkerState state = Stand(PoiPathWalkerState.Unmarked, Section(3));
            state = Stand(state, Section(4));
            state = Stand(state, Section(FINISH));

            Assert.IsFalse(state.HasMark);
            Assert.IsFalse(_rule.HasFinished(_shape, state));
        }

        [Test]
        public void StandingOnTheStartAgainStartsOver() {
            PoiPathWalkerState state = Stand(WalkTo(1), Section(3));
            Assert.IsFalse(state.HasMark);

            state = Stand(state, Section(0));

            Assert.IsTrue(state.HasMark);
            Assert.AreEqual(PoiPathSections.START, state.Section);
        }

        [Test]
        public void AFlightOverStripsInTheAirCountsNoSectionThenTheLandingSkippedThem() {
            PoiPathWalkerState state = WalkTo(1);
            state = Air(state, Section(2) + Vector3.up * 3f);
            Assert.IsTrue(state.HasMark, "The air takes nothing.");

            state = Stand(state, Section(3));

            Assert.IsFalse(state.HasMark);
        }

        [Test]
        public void ANormalJumpOverTheSameStripKeepsTheMark() {
            PoiPathWalkerState state = WalkTo(2);
            for (int i = 0; i < 40; i++)
                state = Air(state, Section(2) + Vector3.up * 5f);

            Assert.IsTrue(Stand(state, Section(2)).HasMark);
        }

        [Test]
        public void OutOfTheZoneOnlyBrieflyKeepsTheMark() {
            PoiPathWalkerState state = WalkTo(2);
            for (int i = 0; i < 10; i++)
                state = Air(state, Beside(2));

            Assert.IsTrue(Stand(state, Section(2)).HasMark);
        }

        [Test]
        public void OutOfTheZoneLongerThanTheGraceTakesTheMark([Values(0, 1, 2)] int way) {
            Vector3 outside = way == 0 ? Beside(2) : way == 1 ? Section(2) + Vector3.down * 3f : Section(2) + Vector3.up * 9f;
            PoiPathWalkerState state = WalkTo(2);
            for (int i = 0; i < 15; i++)
                state = Air(state, outside);

            Assert.IsFalse(state.HasMark);
            Assert.IsFalse(Stand(state, Section(2)).HasMark, "Coming back to the same strip does not bring it back.");
        }

        [Test]
        public void DriftingWeightlessTakesTheMarkAtOnce() {
            PoiPathWalkerState state = _rule.Step(_shape, WalkTo(2), new PoiPathObservation(true, true, false, false, Section(2)), STEP, _settings);

            Assert.IsFalse(state.HasMark);
        }

        [Test]
        public void DeathTakesTheMarkAtOnce() {
            PoiPathWalkerState state = _rule.Step(_shape, WalkTo(2), new PoiPathObservation(false, false, false, false, Section(2)), STEP, _settings);

            Assert.IsFalse(state.HasMark);
        }

        [Test]
        public void AKnockedDownBodyLyingOnANewStripCountsItOnlyOnceUp() {
            PoiPathWalkerState state = WalkTo(1);
            for (int i = 0; i < 100; i++)
                state = Air(state, Section(2));

            Assert.AreEqual(1, state.Section, "Lying counts no section.");
            Assert.IsTrue(state.HasMark);
            state = Stand(state, Section(2));
            Assert.AreEqual(2, state.Section);
            Assert.IsTrue(state.HasMark);
        }

        [Test]
        public void LyingOnTheStartLongerThanTheGraceKeepsTheMark() {
            PoiPathWalkerState state = Stand(PoiPathWalkerState.Unmarked, Section(0));
            for (int i = 0; i < 100; i++)
                state = Air(state, Section(0));

            Assert.IsTrue(state.HasMark);
        }

        [Test]
        public void FeetJustOverABorderDoNotCountTheNextStripYet() {
            PoiPathWalkerState state = WalkTo(1);
            Vector3 justOver = new(0f, 0f, 18.1f);

            state = Stand(state, justOver);

            Assert.AreEqual(1, state.Section);
            Assert.AreEqual(2, Stand(state, new Vector3(0f, 0f, 18.3f)).Section);
        }

        [Test]
        public void JitterOnABorderNeitherSkipsAStripNorTakesTheMark() {
            PoiPathWalkerState state = WalkTo(1);
            for (int i = 0; i < 20; i++)
                state = Stand(state, new Vector3(0f, 0f, i % 2 == 0 ? 17.95f : 18.05f));

            Assert.IsTrue(state.HasMark);
            Assert.AreEqual(1, state.Section);
        }

        [Test]
        public void ThePathFrameReadsTheSameSectionAfterTheWorldShifts() {
            Quaternion turn = Quaternion.Euler(0f, 37f, 0f);
            Vector3 local = Section(3);
            PoiPathFrame before = new(new Vector3(10f, -14f, 5f), turn);
            PoiPathFrame after = new(new Vector3(10f, -14f, 5f) + new Vector3(-2000f, 0f, 750f), turn);

            Vector3 world = before.ToWorld(local);
            Vector3 shifted = world + new Vector3(-2000f, 0f, 750f);

            Assert.IsTrue(_shape.TryGetSection(after.ToLocal(shifted), out int section, out float _));
            Assert.AreEqual(3, section);
            Assert.AreEqual(0f, Vector3.Distance(local, after.ToLocal(shifted)), 1e-3f);
        }

        // Stands on the start and walks section by section to this one.
        private PoiPathWalkerState WalkTo(int section) {
            PoiPathWalkerState state = Stand(PoiPathWalkerState.Unmarked, Section(0));
            for (int next = 1; next <= section; next++)
                state = Stand(state, Section(next));

            return state;
        }

        private PoiPathWalkerState Stand(PoiPathWalkerState state, Vector3 local) =>
            _rule.Step(_shape, state, new PoiPathObservation(true, false, true, false, local), STEP, _settings);

        // In the air, lying or seated: alive and not drifting, but not on the feet.
        private PoiPathWalkerState Air(PoiPathWalkerState state, Vector3 local) =>
            _rule.Step(_shape, state, new PoiPathObservation(true, false, false, false, local), STEP, _settings);

        // The middle of a section: the start 0-8 m, the strips 10 m each, the finish 48-56 m.
        private static Vector3 Section(int section) {
            float along = section == 0 ? 4f : section == FINISH ? 52f : 8f + 10f * (section - 1) + 5f;
            return new Vector3(0f, 0f, along);
        }

        private static Vector3 Beside(int section) =>
            Section(section) + Vector3.right * 9f;
    }
}
