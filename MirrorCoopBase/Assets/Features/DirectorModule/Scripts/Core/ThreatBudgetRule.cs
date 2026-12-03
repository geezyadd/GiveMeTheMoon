using System.Collections.Generic;
using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // budget = base(loop) x every modifier curve at its signal x difficulty; the parts are kept for the debug log.
    public sealed class ThreatBudgetRule {
        private readonly DirectorConfiguration _directorConfiguration;
        private readonly DirectorDifficultyModel _directorDifficultyModel;

        public ThreatBudgetRule(DirectorConfiguration directorConfiguration, DirectorDifficultyModel directorDifficultyModel) {
            _directorConfiguration = directorConfiguration;
            _directorDifficultyModel = directorDifficultyModel;
        }

        public float Difficulty =>
            _directorDifficultyModel.IsOverridden ? _directorDifficultyModel.Multiplier : _directorConfiguration.DifficultyMultiplier;

        public float Calculate(int loopIndex, DirectorSignals signals) {
            float budget = _directorConfiguration.BaseBudgetByLoop.Evaluate(loopIndex);
            IReadOnlyList<BudgetModifier> modifiers = _directorConfiguration.Modifiers;
            for (int i = 0; i < modifiers.Count; i++) {
                if (signals.TryRead(modifiers[i].SignalId, out float value))
                    budget *= modifiers[i].Multiplier.Evaluate(value);
            }

            return Mathf.Max(0f, budget * Difficulty);
        }
    }
}
