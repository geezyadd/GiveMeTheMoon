using System;
using UnityEngine;

namespace Features.DiveModule.Sectors {
    // One moment in a sector when the shop gets new goods: the next tier opens, and the shop trees' nodes of that tier with it.
    [Serializable]
    public struct DiveStockStep {
        [Tooltip("A note for whoever sets the balance: what opens here. The goods themselves are the shop trees' nodes with this step's tier.")]
        [SerializeField] private string _note;
        [Tooltip("The experience since the run began that opens it, for a crew of one; a bigger crew needs as many times more as it gets rocks. " +
            "Always more than the step before it, over all the sectors.")]
        [SerializeField, Min(1)] private int _experience;

        public string Note => _note;
        public int Experience => _experience;

        public DiveStockStep(string note, int experience) {
            _note = note;
            _experience = experience;
        }
    }
}
