using System.Collections.Generic;
using System.Text;

namespace Features.RunLogModule {
    // How many problems of each kind the run has had, whoever had them.
    public sealed class RunLogProblemTally {
        private readonly SortedDictionary<string, int> _counts = new();

        public int Total { get; private set; }

        public void Add(string kind) {
            _counts.TryGetValue(kind, out int count);
            _counts[kind] = count + 1;
            Total++;
        }

        // " body_split=2 use_refused=5"; empty when there was none.
        public string Format() {
            StringBuilder text = new();
            foreach (KeyValuePair<string, int> count in _counts)
                text.Append(' ').Append(count.Key).Append('=').Append(count.Value);

            return text.ToString();
        }

        public void Clear() {
            _counts.Clear();
            Total = 0;
        }
    }
}
