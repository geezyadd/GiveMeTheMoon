using System;
using UnityEngine;

namespace Features.ContractModule.Scripts.Configurations {
    // A whole-number range, both ends included.
    [Serializable]
    public struct ContractCountRange {
        [SerializeField, Min(0)] private int _min;
        [SerializeField, Min(0)] private int _max;

        public int Min =>
            _min;

        public int Max =>
            _max;

        public ContractCountRange(int min, int max) {
            _min = min;
            _max = max;
        }
    }
}
