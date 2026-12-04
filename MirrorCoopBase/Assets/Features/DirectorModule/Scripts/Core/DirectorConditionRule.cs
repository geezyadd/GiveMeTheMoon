using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // A condition over a signal the sensors did not report is false.
    public static class DirectorConditionRule {
        public static bool IsMet(DirectorCondition condition, DirectorSignals signals) {
            if (signals.TryRead(condition.SignalId, out float value) == false)
                return false;

            return condition.Comparison switch {
                DirectorComparison.Less => value < condition.Value,
                DirectorComparison.LessOrEqual => value <= condition.Value,
                DirectorComparison.Equal => Mathf.Approximately(value, condition.Value),
                DirectorComparison.GreaterOrEqual => value >= condition.Value,
                DirectorComparison.Greater => value > condition.Value,
                _ => false
            };
        }

        public static bool AreAllMet(DirectorCondition[] conditions, DirectorSignals signals) {
            for (int i = 0; i < conditions.Length; i++) {
                if (IsMet(conditions[i], signals) == false)
                    return false;
            }

            return true;
        }
    }
}
