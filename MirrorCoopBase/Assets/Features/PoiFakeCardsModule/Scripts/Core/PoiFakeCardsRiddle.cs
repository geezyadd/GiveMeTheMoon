using System;
using System.Collections.Generic;

namespace Features.PoiFakeCardsModule.Core {
    // The riddle's rules on the server (spec 07): a set is as many different catalog constellations as there are
    // plates, one of them the answer, each chart turned at random. The first accepted press on the shown set decides
    // it: the right card solves the riddle for good; a wrong one hides the set at once, and the next set (made by the
    // caller) shows only after the new set delay and never before the fake's blast. A press on any other set than the
    // shown one is refused, so one made for an old set never counts in a new one.
    public sealed class PoiFakeCardsRiddle {
        private const float FULL_TURN_DEGREES = 360f;

        private readonly PoiFakeCardsTimes _times;
        private readonly int _plateCount;
        private readonly Random _random;
        private readonly List<PoiFakeCardsPlate> _plates = new();
        private readonly List<string> _answers = new();
        private readonly List<string> _others = new();

        private double _nextShowAt;

        // 0: no set made yet.
        public int SetNumber { get; private set; }
        public IReadOnlyList<PoiFakeCardsPlate> Plates => _plates;
        // The current set's answer; it stays the last answer after a wrong press until the next set is made.
        public string AnswerId { get; private set; }
        // From this server time the set is shown and its cards can be taken.
        public double ShownAt { get; private set; } = double.PositiveInfinity;
        public bool IsSolved { get; private set; }

        public PoiFakeCardsRiddle(PoiFakeCardsTimes times, int plateCount, Random random) {
            _times = times;
            _plateCount = plateCount;
            _random = random;
        }

        public bool IsShown(double now) =>
            IsSolved == false && SetNumber > 0 && now >= ShownAt;

        // A new set from the catalog: its answer is never the last answer nor one of the excluded (the other points'
        // constellations); the other plates may show any. False when no such answer or too few constellations are
        // left: then nothing changes and the caller must not run the riddle.
        public bool TryMakeSet(IReadOnlyList<string> catalogIds, IReadOnlyCollection<string> excludedAnswers) {
            if (IsSolved || catalogIds.Count < _plateCount || TryPickAnswer(catalogIds, excludedAnswers, out string answer) == false)
                return false;

            _others.Clear();
            foreach (string id in catalogIds) {
                if (id != answer)
                    _others.Add(id);
            }

            Shuffle(_others);
            _others.RemoveRange(_plateCount - 1, _others.Count - (_plateCount - 1));
            _others.Insert(_random.Next(_plateCount), answer);
            _plates.Clear();
            foreach (string id in _others)
                _plates.Add(new PoiFakeCardsPlate(id, (float)(_random.NextDouble() * FULL_TURN_DEGREES)));

            AnswerId = answer;
            SetNumber++;
            ShownAt = _nextShowAt;
            return true;
        }

        public PoiFakeCardsPress Press(int plate, int setNumber, double now) {
            if (IsShown(now) == false || setNumber != SetNumber || plate < 0 || plate >= _plates.Count)
                return PoiFakeCardsPress.Refused;

            if (_plates[plate].ConstellationId == AnswerId) {
                IsSolved = true;
                return PoiFakeCardsPress.Right;
            }

            ShownAt = double.PositiveInfinity;
            _nextShowAt = now + Math.Max(_times.NewSetDelaySeconds, _times.FuseSeconds);
            return PoiFakeCardsPress.Wrong;
        }

        // The telescope player gave up: the set goes at once, as after a wrong press but with no fake, so the next set
        // (made by the caller) shows after the new set delay. False when no set runs.
        public bool TryGiveUp(double now) {
            if (IsSolved || SetNumber == 0)
                return false;

            ShownAt = double.PositiveInfinity;
            _nextShowAt = Math.Max(_nextShowAt, now + _times.NewSetDelaySeconds);
            return true;
        }

        private bool TryPickAnswer(IReadOnlyList<string> catalogIds, IReadOnlyCollection<string> excludedAnswers, out string answer) {
            _answers.Clear();
            foreach (string id in catalogIds) {
                if (id != AnswerId && Contains(excludedAnswers, id) == false)
                    _answers.Add(id);
            }

            answer = _answers.Count > 0 ? _answers[_random.Next(_answers.Count)] : null;
            return answer != null;
        }

        private static bool Contains(IReadOnlyCollection<string> ids, string id) {
            foreach (string excluded in ids) {
                if (excluded == id)
                    return true;
            }

            return false;
        }

        private void Shuffle(List<string> ids) {
            for (int i = ids.Count - 1; i > 0; i--) {
                int j = _random.Next(i + 1);
                (ids[i], ids[j]) = (ids[j], ids[i]);
            }
        }
    }
}
