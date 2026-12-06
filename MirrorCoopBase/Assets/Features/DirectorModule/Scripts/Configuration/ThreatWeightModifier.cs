using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // A card's weight is multiplied by this curve read at the signal's value (a missing signal multiplies by 1), so a
    // card can come more often in the situations it fits (the parcel thieves while a parcel is on board).
    [Serializable]
    public sealed class ThreatWeightModifier {
        [SerializeField] private string _signalId;
        [SerializeField] private AnimationCurve _multiplier = AnimationCurve.Constant(0f, 1f, 1f);

        public string SignalId => _signalId;
        public AnimationCurve Multiplier => _multiplier;
    }
}
