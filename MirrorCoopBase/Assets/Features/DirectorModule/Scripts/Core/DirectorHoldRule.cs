using System.Collections.Generic;
using Features.DirectorModule.Scripts.Configuration;

namespace Features.DirectorModule.Scripts.Core {
    // The first configured hold whose conditions all hold now, if any.
    public static class DirectorHoldRule {
        public static bool TryFindActive(IReadOnlyList<DirectorHold> holds, DirectorSignals signals, out DirectorHold active) {
            for (int i = 0; i < holds.Count; i++) {
                DirectorHold hold = holds[i];
                if (hold.Conditions.Length > 0 && DirectorConditionRule.AreAllMet(hold.Conditions, signals)) {
                    active = hold;
                    return true;
                }
            }

            active = null;
            return false;
        }
    }
}
