using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // A laid out field: its rocks, where its islands go, and what found no room.
    public sealed class DivePlacesResult {
        public readonly List<DiveAsteroidPlacement> Rocks;
        public readonly List<Vector3> Islands = new();
        public int PlaceCount;
        public int PlacesWithNoRoom;

        public DivePlacesResult(List<DiveAsteroidPlacement> rocks) =>
            Rocks = rocks;
    }
}
