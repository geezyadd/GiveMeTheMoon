using System;
using UnityEngine;

namespace Features.DiveModule.Sale {
    // One player's pocket sold crystal by crystal: how many crystals go in one
    // flight, so who stops halfway keeps a true count, and how strongly each flight lands.
    public readonly struct CrystalSaleSplit {
        private const float FIRST_STRENGTH = 0.8f;
        private const float LATE_STRENGTH = 1.3f;

        private readonly long _total;

        public int CrystalsPerFlight { get; }

        public CrystalSaleSplit(long total, int carried, int maxFlights) {
            _total = total;
            CrystalsPerFlight = Math.Max((carried + maxFlights - 1) / maxFlights, 1);
        }

        // Every next crystal lands a little stronger; the last one, with nothing left after it, the strongest.
        public float Strength(long left, float lastStrength) =>
            left <= 0 ? lastStrength : Mathf.Lerp(FIRST_STRENGTH, LATE_STRENGTH, 1f - (float)left / _total);
    }
}
