using System;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // Where the players have to be for the yellow plane to come. The experience it waits for is in the dive's sectors
    // (DiveSectorsConfiguration.CartridgeExperience).
    [Serializable]
    public sealed class YellowPlaneCallSettings {
        [Tooltip("The island appears only while no living player is this near to it, metres: nobody sees it come.")]
        [SerializeField, Min(0f)] private float _islandClearWithin = 200f;
        [Tooltip("It comes only while a living player is this near to the shop's platform, metres: somebody has to see it.")]
        [SerializeField, Min(0f)] private float _seenWithin = 60f;

        public float IslandClearWithin => _islandClearWithin;
        public float SeenWithin => _seenWithin;
    }
}
