using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Features.RunLogModule {
    // Each player's counters: everything since the run's start and what was added since the last status line.
    public sealed class RunLogCounters {
        private readonly Dictionary<string, SortedDictionary<string, float>> _totals = new();
        private readonly Dictionary<string, SortedDictionary<string, float>> _recent = new();

        public void Add(string player, string what, float amount) {
            AddTo(_totals, player, what, amount);
            AddTo(_recent, player, what, amount);
        }

        public float Total(string player, string what) =>
            _totals.TryGetValue(player, out SortedDictionary<string, float> counters)
            && counters.TryGetValue(what, out float total)
                ? total
                : 0f;

        // Of all the players together, those who left too.
        public float Sum(string what) {
            float sum = 0f;
            foreach (string player in _totals.Keys)
                sum += Total(player, what);

            return sum;
        }

        // " hooks=12 misses=3"; empty when nothing was counted.
        public string FormatTotals(string player) =>
            Format(_totals, player);

        public string TakeRecent(string player) {
            string text = Format(_recent, player);
            _recent.Remove(player);
            return text;
        }

        public void Clear() {
            _totals.Clear();
            _recent.Clear();
        }

        private static void AddTo(Dictionary<string, SortedDictionary<string, float>> players, string player, string what,
            float amount) {
            if (players.TryGetValue(player, out SortedDictionary<string, float> counters) == false) {
                counters = new SortedDictionary<string, float>();
                players.Add(player, counters);
            }

            counters.TryGetValue(what, out float total);
            counters[what] = total + amount;
        }

        private static string Format(Dictionary<string, SortedDictionary<string, float>> players, string player) {
            if (players.TryGetValue(player, out SortedDictionary<string, float> counters) == false)
                return string.Empty;

            StringBuilder text = new();
            foreach (KeyValuePair<string, float> counter in counters)
                text.Append(' ').Append(counter.Key).Append('=').Append(counter.Value.ToString("0.#", CultureInfo.InvariantCulture));

            return text.ToString();
        }
    }
}
