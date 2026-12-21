using System;
using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Death {
    // The crystals left in space now, as this peer knows them; empty with no dive on. Filled by DiveDroppedCrystals.
    public sealed class DiveCrystalDropsModel {
        private IReadOnlyList<DiveCrystalDrop> _drops = Array.Empty<DiveCrystalDrop>();

        public void Set(IReadOnlyList<DiveCrystalDrop> drops) =>
            _drops = drops;

        public void Clear() =>
            _drops = Array.Empty<DiveCrystalDrop>();

        public bool HasNear(Vector3 point, float metres) {
            for (int i = 0; i < _drops.Count; i++)
                if (_drops[i].Count > 0 && (_drops[i].Point - point).sqrMagnitude <= metres * metres)
                    return true;

            return false;
        }
    }
}
