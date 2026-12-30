using System.Collections.Generic;
using UnityEngine;

namespace Features.DiveModule.Places {
    // A laid out field: its rocks, where its islands go, and what found no room.
    public sealed class DivePlacesResult {
        public readonly List<DiveAsteroidPlacement> Rocks;
        public readonly List<Vector3> Islands = new();
        public int PlaceCount;
        public int PlacesWithNoRoom;
        // What the rocks that found room are worth, by sector.
        public readonly int[] SectorMoney;
        public readonly int[] SectorExperience;
        public readonly int[] SectorRocks;

        public DivePlacesResult(List<DiveAsteroidPlacement> rocks, int sectorCount) {
            Rocks = rocks;
            SectorMoney = new int[sectorCount];
            SectorExperience = new int[sectorCount];
            SectorRocks = new int[sectorCount];
        }
    }
}
