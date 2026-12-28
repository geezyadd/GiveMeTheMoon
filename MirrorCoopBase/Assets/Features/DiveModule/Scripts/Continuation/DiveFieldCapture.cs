using System.Collections.Generic;
using Features.DiveModule.FarRocks;
using UnityEngine;

namespace Features.DiveModule.Continuation {
    // Reads the field as it is now on the server: the far rocks and the rocks that are objects. The path's rocks are left
    // out, every run throws them out of the planet anew.
    public sealed class DiveFieldCapture {
        private readonly DiveFarRockModel _farRocks;
        private readonly DiveRockRegistry _rocks;

        public DiveFieldCapture(DiveFarRockModel farRocks, DiveRockRegistry rocks) {
            _farRocks = farRocks;
            _rocks = rocks;
        }

        public DiveSavedField Capture(IReadOnlyList<Vector3> islands) {
            var field = new DiveSavedField();
            field.Islands.AddRange(islands);
            for (int slot = 0; slot < _farRocks.SlotCount; slot++)
                if (_farRocks.TryGet(slot, out DiveFarRock farRock))
                    field.Rocks.Add(new DiveSavedRock(farRock));

            foreach (DiveAsteroidHealth rock in _rocks.Rocks)
                if (rock != null && rock.IsAlive && rock.Rest.IsKeptAsObject == false)
                    field.Rocks.Add(new DiveSavedRock(DiveFarRocks.DataOf(rock),
                        rock.Health < rock.MaxHealth ? rock.Health : DiveSavedRock.WHOLE));

            return field;
        }
    }
}
