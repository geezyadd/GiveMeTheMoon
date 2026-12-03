using System.Collections.Generic;
using Features.PoiFakeCardsModule.Core;
using NUnit.Framework;

namespace Features.PoiFakeCardsModule.Editor.Tests {
    // Six plates from a 17 constellation catalog, a 2 s fuse and a 4 s delay before the next set.
    public sealed class PoiFakeCardsRiddleTests {
        private const int PLATES = 6;
        private const int CATALOG_SIZE = 17;
        private const int RUNS = 200;

        private static readonly PoiFakeCardsTimes _times = new(2f, 4f);
        private static readonly string[] _none = new string[0];

        private readonly List<string> _catalog = new();
        private PoiFakeCardsRiddle _riddle;

        [SetUp]
        public void SetUp() {
            _catalog.Clear();
            for (int i = 0; i < CATALOG_SIZE; i++)
                _catalog.Add("c" + i);

            _riddle = new PoiFakeCardsRiddle(_times, PLATES, new System.Random(7));
        }

        [Test]
        public void ASetShowsSixDifferentConstellationsWithTheAnswerOnce() {
            for (int run = 0; run < RUNS; run++) {
                Assert.IsTrue(_riddle.TryMakeSet(_catalog, _none));

                HashSet<string> ids = new();
                int answers = 0;
                foreach (PoiFakeCardsPlate plate in _riddle.Plates) {
                    ids.Add(plate.ConstellationId);
                    if (plate.ConstellationId == _riddle.AnswerId)
                        answers++;
                }

                Assert.AreEqual(PLATES, _riddle.Plates.Count);
                Assert.AreEqual(PLATES, ids.Count);
                Assert.AreEqual(1, answers);
            }
        }

        [Test]
        public void TheAnswerNeverRepeatsTheLastOne() {
            _riddle.TryMakeSet(_catalog, _none);
            for (int run = 0; run < RUNS; run++) {
                string last = _riddle.AnswerId;
                _riddle.TryMakeSet(_catalog, _none);
                Assert.AreNotEqual(last, _riddle.AnswerId);
            }
        }

        [Test]
        public void TheAnswerIsNeverAnotherPointsConstellationButTheOtherPlatesMayBe() {
            string[] taken = { "c0", "c1", "c2", "c3", "c4", "c5", "c6", "c7", "c8", "c9", "c10", "c11", "c12", "c13" };
            bool takenOnAPlate = false;
            for (int run = 0; run < RUNS; run++) {
                Assert.IsTrue(_riddle.TryMakeSet(_catalog, taken));
                CollectionAssert.DoesNotContain(taken, _riddle.AnswerId);
                foreach (PoiFakeCardsPlate plate in _riddle.Plates)
                    takenOnAPlate |= System.Array.IndexOf(taken, plate.ConstellationId) >= 0;
            }

            Assert.IsTrue(takenOnAPlate);
        }

        [Test]
        public void WithNoAnswerLeftNoSetIsMade() {
            List<string> taken = new(_catalog);

            Assert.IsFalse(_riddle.TryMakeSet(_catalog, taken));
            Assert.AreEqual(0, _riddle.SetNumber);
            Assert.IsFalse(_riddle.IsShown(0));
        }

        [Test]
        public void TheOnlyAnswerLeftCannotComeTwiceInARow() {
            List<string> taken = new(_catalog);
            taken.Remove("c16");
            Assert.IsTrue(_riddle.TryMakeSet(_catalog, taken));

            Assert.IsFalse(_riddle.TryMakeSet(_catalog, taken));
        }

        [Test]
        public void TheRightCardSolvesTheRiddleAndLocksEveryStand() {
            _riddle.TryMakeSet(_catalog, _none);

            Assert.AreEqual(PoiFakeCardsPress.Right, _riddle.Press(Answer(), _riddle.SetNumber, 1));
            Assert.IsTrue(_riddle.IsSolved);
            for (int plate = 0; plate < PLATES; plate++)
                Assert.AreEqual(PoiFakeCardsPress.Refused, _riddle.Press(plate, _riddle.SetNumber, 1));
        }

        [Test]
        public void TheFirstWrongPressLocksEveryStandAndGivesOneFake() {
            _riddle.TryMakeSet(_catalog, _none);
            int set = _riddle.SetNumber;
            int fakes = _riddle.Press(Wrong(), set, 1) == PoiFakeCardsPress.Wrong ? 1 : 0;

            for (int plate = 0; plate < PLATES; plate++)
                Assert.AreEqual(PoiFakeCardsPress.Refused, _riddle.Press(plate, set, 1));

            Assert.AreEqual(1, fakes);
            Assert.IsFalse(_riddle.IsShown(1));
            Assert.IsFalse(_riddle.IsSolved);
        }

        [Test]
        public void AfterAWrongPressTheNextSetShowsAfterTheDelay() {
            _riddle.TryMakeSet(_catalog, _none);
            _riddle.Press(Wrong(), _riddle.SetNumber, 10);
            _riddle.TryMakeSet(_catalog, _none);

            Assert.IsFalse(_riddle.IsShown(13.9));
            Assert.AreEqual(PoiFakeCardsPress.Refused, _riddle.Press(Answer(), _riddle.SetNumber, 13.9));
            Assert.IsTrue(_riddle.IsShown(14));
        }

        [Test]
        public void TheNextSetNeverShowsBeforeTheBlast() {
            PoiFakeCardsRiddle riddle = new(new PoiFakeCardsTimes(5f, 4f), PLATES, new System.Random(3));
            riddle.TryMakeSet(_catalog, _none);
            riddle.Press(WrongOf(riddle), riddle.SetNumber, 10);
            riddle.TryMakeSet(_catalog, _none);

            Assert.IsFalse(riddle.IsShown(14.9));
            Assert.IsTrue(riddle.IsShown(15));
        }

        [Test]
        public void APressOnTheOldSetIsNotTakenInTheNewOne() {
            _riddle.TryMakeSet(_catalog, _none);
            int oldSet = _riddle.SetNumber;
            _riddle.Press(Wrong(), oldSet, 10);
            _riddle.TryMakeSet(_catalog, _none);

            for (int plate = 0; plate < PLATES; plate++)
                Assert.AreEqual(PoiFakeCardsPress.Refused, _riddle.Press(plate, oldSet, 20));
            Assert.AreEqual(PoiFakeCardsPress.Right, _riddle.Press(Answer(), _riddle.SetNumber, 20));
        }

        [Test]
        public void TheFirstSetShowsAtOnce() {
            _riddle.TryMakeSet(_catalog, _none);

            Assert.IsTrue(_riddle.IsShown(0));
        }

        private int Answer() {
            for (int plate = 0; plate < _riddle.Plates.Count; plate++) {
                if (_riddle.Plates[plate].ConstellationId == _riddle.AnswerId)
                    return plate;
            }

            return -1;
        }

        private int Wrong() =>
            WrongOf(_riddle);

        private static int WrongOf(PoiFakeCardsRiddle riddle) =>
            riddle.Plates[0].ConstellationId == riddle.AnswerId ? 1 : 0;
    }
}
