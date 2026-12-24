using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Progress {
    // Which shop tier an amount of experience opens: totals[i] is the whole experience of a run that opens the tier
    // startTier + 1 + i.
    public static class DiveExperienceRule {
        public static int TierAt(IReadOnlyList<int> totals, int startTier, int experience) {
            int tier = startTier;
            for (int i = 0; i < totals.Count && experience >= totals[i]; i++)
                tier++;

            return tier;
        }

        // How far it is from the tier's own beginning to the next one; false at the last tier.
        public static bool TryGetNext(IReadOnlyList<int> totals, int startTier, int tier, int experience, out int gained,
            out int needed) {
            int next = tier - startTier;
            gained = 0;
            needed = 0;
            if (next < 0 || next >= totals.Count)
                return false;

            int from = next > 0 ? totals[next - 1] : 0;
            needed = totals[next] - from;
            gained = Mathf.Clamp(experience - from, 0, needed);
            return true;
        }
    }
}
