using System;
using UnityEngine;

namespace Features.DiveModule.Sale {
    // One player's pocket sold crystal by crystal: how much each crystal is worth and how strongly it lands.
    public readonly struct CrystalSaleSplit {
        private const float FIRST_STRENGTH = 0.8f;
        private const float LATE_STRENGTH = 1.3f;

        private readonly long _total;

        public long Piece { get; }

        public CrystalSaleSplit(long total, int maxCrystals) {
            _total = total;
            Piece = Math.Max((total + maxCrystals - 1) / maxCrystals, 1);
        }

        // Every next crystal lands a little stronger; the last one, with nothing left after it, the strongest.
        public float Strength(long left, float lastStrength) =>
            left <= 0 ? lastStrength : Mathf.Lerp(FIRST_STRENGTH, LATE_STRENGTH, 1f - (float)left / _total);
    }
}
