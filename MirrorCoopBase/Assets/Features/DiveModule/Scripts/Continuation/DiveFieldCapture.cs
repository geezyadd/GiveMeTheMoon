using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using UnityEngine;

namespace Features.DiveModule.Continuation {
    // Reads the field as it is now on the server: the far rocks and the rocks that are objects. The path's rocks are left
    // out, every run throws them out of the planet anew, and so are the debug window's extra rocks.
    public sealed class DiveFieldCapture {
        private readonly DiveFarRockModel _farRocks;
        private readonly DiveRockRegistry _rocks;
        private readonly DiveExtraRocksModel _extraRocks;

        public DiveFieldCapture(DiveFarRockModel farRocks, DiveRockRegistry rocks, DiveExtraRocksModel extraRocks) {
            _extraRocks = extraRocks;
            _farRocks = farRocks;
            _rocks = rocks;
        }

        public DiveSavedField Capture(IReadOnlyList<Vector3> islands) {
            var field = new DiveSavedField();
            field.Islands.AddRange(islands);
            for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                if (_farRocks.TryGet(slot, out DiveFarRock farRock) && _extraRocks.Contains(farRock.Size) == false)
                    field.Rocks.Add(new DiveSavedRock(farRock));

            foreach (DiveAsteroidHealth rock in _rocks.Rocks)
                if (rock != null && rock.IsAlive && rock.Rest.IsKeptAsObject == false
                    && _extraRocks.Contains(rock.transform.localScale.x) == false)
                    field.Rocks.Add(new DiveSavedRock(DiveFarRocks.DataOf(rock),
                        rock.Health < rock.MaxHealth ? rock.Health : DiveSavedRock.WHOLE));

            return field;
        }
    }
}
