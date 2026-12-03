using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // "signal <op> value", e.g. parcels_on_board >= 1 (ids in DirectorSignalIds).
    [Serializable]
    public sealed class DirectorCondition {
        [SerializeField] private string _signalId;
        [SerializeField] private DirectorComparison _comparison = DirectorComparison.GreaterOrEqual;
        [SerializeField] private float _value;

        public string SignalId => _signalId;
        public DirectorComparison Comparison => _comparison;
        public float Value => _value;
    }
}
