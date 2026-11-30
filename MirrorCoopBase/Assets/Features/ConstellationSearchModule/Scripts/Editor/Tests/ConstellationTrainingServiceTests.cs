using Features.ConstellationModule.Scripts.Definitions;
using Features.ConstellationSearchModule.Data;
using Features.ConstellationSearchModule.Scripts.Course;
using Features.ConstellationSearchModule.Scripts.Training;
using NUnit.Framework;

namespace Features.ConstellationSearchModule.Editor.Tests {
    // The course goes through its order, a new one each start: the next search begins only after a find, its whole
    // reveal and the pause, and the course ends after the last constellation or with a stop.
    public sealed class ConstellationTrainingServiceTests {
        private const float A_MOMENT = 0.01f;

        private ConstellationSearchFixture _fixture;
        private FakeTrainingOrder _order;
        private ConstellationCourseService _course;
        private ConstellationTrainingService _training;

        [SetUp]
        public void SetUp() {
            _fixture = new ConstellationSearchFixture();
            _order = new FakeTrainingOrder();
            _course = new ConstellationCourseService(_fixture.Service, _fixture.Catalog, _fixture.Configuration, _fixture.TimelineFactory);
            _training = new ConstellationTrainingService(_course, _fixture.Catalog, _order);
            _course.Initialize();
        }

        [TearDown]
        public void TearDown() =>
            _course.Dispose();

        [Test]
        public void WhenStarted_ThenTheFirstConstellationIsSoughtUntilFound() {
            _training.ServerStart();
            _course.Advance(SecondsToNext(0) * 2f);

            AssertSearching(0);
        }

        [Test]
        public void WhenFound_ThenItsWholeRevealAndThePausePassBeforeTheNextIsSought() {
            _training.ServerStart();
            for (int i = 0; i < _fixture.Catalog.Constellations.Count - 1; i++) {
                Find(i);

                _course.Advance(SecondsToNext(i) - A_MOMENT);
                Assert.AreEqual(ConstellationSearchPhase.Found, _fixture.SearchWriter.State.Phase);
                Assert.AreEqual(IdOf(i), _fixture.SkyWriter.State.ConstellationId);

                _course.Advance(A_MOMENT * 2f);
                AssertSearching(i + 1);
                Assert.IsEmpty(_fixture.SkyWriter.State.ConstellationId);
            }
        }

        [Test]
        public void WhenStartedAgainWhileRunning_ThenTheCourseGoesOn() {
            _training.ServerStart();
            Find(0);
            _course.Advance(SecondsToNext(0) + A_MOMENT);

            _training.ServerStart();

            AssertSearching(1);
        }

        [Test]
        public void WhenTheLastIsFound_ThenTheCourseEndsAndCanStartAgain() {
            _training.ServerStart();
            for (int i = 0; i < _fixture.Catalog.Constellations.Count; i++) {
                AssertSearching(i);
                Find(i);
                _course.Advance(SecondsToNext(i) + A_MOMENT);
            }

            Assert.IsFalse(_training.IsRunning);
            Assert.AreEqual(ConstellationSearchPhase.None, _fixture.SearchWriter.State.Phase);

            _training.ServerStart();
            AssertSearching(0);
        }

        [Test]
        public void WhenToggledWhileSearching_ThenTheCourseStopsAndTheNextToggleStartsItOver() {
            _training.ServerToggle();
            Find(0);
            _course.Advance(SecondsToNext(0) + A_MOMENT);
            AssertSearching(1);

            _training.ServerToggle();
            AssertStopped();
            Assert.AreEqual(1, _order.Fills);

            _training.ServerToggle();
            AssertSearching(0);
            Assert.AreEqual(2, _order.Fills, "The new course did not get a new order.");
        }

        [Test]
        public void WhenToggledAfterAFind_ThenTheConstellationFadesOutAndNoSearchFollows() {
            _training.ServerToggle();
            Find(0);

            _training.ServerToggle();
            _course.Advance(SecondsToNext(0) * 2f);

            AssertStopped();
            Assert.IsEmpty(_fixture.SkyWriter.State.ConstellationId);
        }

        [Test]
        public void WhenTheMapIsLeft_ThenTheCourseStopsAndStartsOverInTheNextOne() {
            _training.ServerStart();
            Find(0);
            _fixture.UnbindBridges();

            _training.ServerStop();
            Assert.DoesNotThrow(() => _course.Advance(SecondsToNext(0) + A_MOMENT));
            _training.ServerStart();
            Assert.IsFalse(_training.IsRunning, "A course started with no bridges.");

            _fixture.BindBridges();
            _training.ServerStart();
            AssertSearching(0);
        }

        [Test]
        public void WhenAShortListIsFound_ThenTheCourseIsCompleteAfterTheLastRevealAndPause() {
            int completions = 0;
            _course.OnServerCompleted += () => completions++;
            Assert.IsTrue(_course.ServerStart(new[] { IdOf(0), IdOf(1) }));
            Assert.IsFalse(_course.ServerStart(new[] { IdOf(2) }), "A second course started over the first.");

            Find(0);
            _course.Advance(SecondsToNext(0) + A_MOMENT);
            AssertSearching(1);
            Find(1);
            _course.Advance(SecondsToNext(1) - A_MOMENT);
            Assert.AreEqual(0, completions);

            _course.Advance(A_MOMENT * 2f);
            Assert.AreEqual(1, completions);
            AssertStopped();
        }

        [Test]
        public void WhenStoppedOrTheMapIsGone_ThenTheCourseIsNotComplete() {
            int completions = 0;
            _course.OnServerCompleted += () => completions++;
            _course.ServerStart(new[] { IdOf(0) });
            Find(0);
            _course.ServerStop();
            _course.ServerStart(new[] { IdOf(0) });
            Find(0);
            _fixture.UnbindBridges();
            Assert.DoesNotThrow(() => _course.Advance(SecondsToNext(0) + A_MOMENT));

            Assert.IsFalse(_course.IsRunning);
            Assert.AreEqual(0, completions);
        }

        private void AssertStopped() {
            Assert.IsFalse(_training.IsRunning);
            Assert.AreEqual(ConstellationSearchPhase.None, _fixture.SearchWriter.State.Phase);
        }

        private void Find(int step) =>
            _fixture.Service.ServerReportFound(IdOf(step));

        private float SecondsToNext(int step) =>
            _fixture.Configuration.FoundRevealDelaySeconds + _fixture.TimelineFactory.Create(DefinitionOf(step)).DurationSeconds
            + _fixture.Configuration.AfterRevealSeconds;

        private string IdOf(int step) =>
            DefinitionOf(step).Id;

        // The fake order goes backwards through the catalog.
        private ConstellationDefinition DefinitionOf(int step) =>
            _fixture.Catalog.Constellations[_fixture.Catalog.Constellations.Count - 1 - step];

        private void AssertSearching(int step) {
            Assert.AreEqual(IdOf(step), _fixture.SearchWriter.State.ConstellationId);
            Assert.AreEqual(ConstellationSearchPhase.Searching, _fixture.SearchWriter.State.Phase);
        }
    }
}
