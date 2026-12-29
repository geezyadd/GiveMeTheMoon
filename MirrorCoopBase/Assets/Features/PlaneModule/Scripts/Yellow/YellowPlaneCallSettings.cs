using System;
using System.Collections.Generic;
using Features.UpgradeModule;
using UnityEngine;

namespace Features.PlaneModule.Yellow {
    // When the yellow plane comes by itself.
    [Serializable]
    public sealed class YellowPlaneCallSettings {
        [Tooltip("It brings the next cartridge once the most upgraded player has this share of their own upgrade levels; one for each cartridge, rising.")]
        [SerializeField] private float[] _shares = { 0.3f, 0.55f, 0.8f };
        [Tooltip("Not counted: the plane's own upgrades, which wait for a blueprint. What the whole crew buys together never counts.")]
        [SerializeField] private UpgradeDefinition[] _notCounted = Array.Empty<UpgradeDefinition>();
        [Tooltip("While the cartridge is still on the island it comes past again this long after it was gone, seconds.")]
        [SerializeField, Min(1f)] private float _againSeconds = 60f;
        [Tooltip("After its first flight, which only leaves the note, it comes slowly to take the crew this long after it was gone, seconds.")]
        [SerializeField, Min(0f)] private float _afterIntroSeconds = 25f;
        [Tooltip("The island appears only while no living player is this near to it, metres: nobody sees it come.")]
        [SerializeField, Min(0f)] private float _islandClearWithin = 200f;
        [Tooltip("It comes only while a living player is this near to the shop's platform, metres: somebody has to see it.")]
        [SerializeField, Min(0f)] private float _seenWithin = 60f;

        public IReadOnlyList<float> Shares => _shares;
        public IReadOnlyList<UpgradeDefinition> NotCounted => _notCounted;
        public float AgainSeconds => _againSeconds;
        public float AfterIntroSeconds => _afterIntroSeconds;
        public float IslandClearWithin => _islandClearWithin;
        public float SeenWithin => _seenWithin;
    }
}
