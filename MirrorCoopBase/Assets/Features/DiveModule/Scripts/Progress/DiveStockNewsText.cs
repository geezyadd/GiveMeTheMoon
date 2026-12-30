using System.Collections.Generic;
using System.Linq;

namespace Features.DiveModule.Progress {
    // The new goods in one line: a few names, the rest as a number.
    public static class DiveStockNewsText {
        public static string Of(IReadOnlyList<string> names, int mostNames) {
            string listed = string.Join(", ", names.Take(mostNames));
            int more = names.Count - mostNames;
            return more > 0 ? $"{listed} and {more} more" : listed;
        }
    }
}
