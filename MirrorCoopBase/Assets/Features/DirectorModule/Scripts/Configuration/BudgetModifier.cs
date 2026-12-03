using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // The run's budget is multiplied by this curve read at the signal's value (a missing signal multiplies by 1).
    [Serializable]
    public sealed class BudgetModifier {
        [SerializeField] private string _signalId;
        [SerializeField] private AnimationCurve _multiplier = AnimationCurve.Constant(0f, 1f, 1f);

        public string SignalId => _signalId;
        public AnimationCurve Multiplier => _multiplier;
    }
}
