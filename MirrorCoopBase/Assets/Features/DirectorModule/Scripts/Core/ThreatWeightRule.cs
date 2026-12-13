using Features.DirectorModule.Contracts;
using Features.DirectorModule.Scripts.Configuration;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Core {
    // A card's weight now: its configured weight x every weight modifier's curve at its signal, never below 0.
    public static class ThreatWeightRule {
        public static float Calculate(ThreatDefinition threat, IDirectorSignalReader signals) {
            float weight = threat.Weight;
            ThreatWeightModifier[] modifiers = threat.WeightModifiers;
            for (int i = 0; i < modifiers.Length; i++) {
                if (signals.TryRead(modifiers[i].SignalId, out float value))
                    weight *= modifiers[i].Multiplier.Evaluate(value);
            }

            return Mathf.Max(0f, weight);
        }
    }
}
