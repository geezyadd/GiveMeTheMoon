using System;
using System.Collections.Generic;

namespace Features.PoiDanceModule.Core {
    // The next round's dance: never the one just danced (after a failure too) and none of the passed rounds' while
    // others are left; then any but the last one.
    public sealed class PoiDanceChooser {
        private readonly List<int> _candidates = new();

        public int Choose(IReadOnlyList<int> dances, int last, IReadOnlyCollection<int> passed, Random random) {
            Collect(dances, last, passed);
            if (_candidates.Count == 0)
                Collect(dances, last, Array.Empty<int>());

            if (_candidates.Count == 0)
                return dances[0];

            return _candidates[random.Next(_candidates.Count)];
        }

        private void Collect(IReadOnlyList<int> dances, int last, IReadOnlyCollection<int> passed) {
            _candidates.Clear();
            for (int i = 0; i < dances.Count; i++) {
                int dance = dances[i];
                if (dance != last && Contains(passed, dance) == false)
                    _candidates.Add(dance);
            }
        }

        private static bool Contains(IReadOnlyCollection<int> passed, int dance) {
            foreach (int item in passed) {
                if (item == dance)
                    return true;
            }

            return false;
        }
    }
}
