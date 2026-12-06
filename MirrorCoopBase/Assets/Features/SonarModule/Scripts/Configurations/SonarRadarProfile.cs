using System;
using Features.ShipModule.Scripts;
using Features.SonarModule.Contracts;
using UnityEngine;

namespace Features.SonarModule.Scripts.Configurations {
    // What one radar module's scope can do. A module without a profile of its own scopes like the default profile.
    [Serializable]
    public sealed class SonarRadarProfile {
        [Tooltip("The radar module this profile is for; empty on the default profile.")]
        [SerializeField] private ModuleDefinition _module;
        [Tooltip("Off: the module has no screen (the beeper), the console does not open.")]
        [SerializeField] private bool _hasScope = true;
        [Tooltip("Shown on the scope's status line.")]
        [SerializeField] private string _displayName = "RADAR";
        [Tooltip("Finds only landmarks (stations, contract points): no rocks, no balloons.")]
        [SerializeField] private bool _isLandmarksOnly;
        [Tooltip("Also finds moving threats (meteors).")]
        [SerializeField] private bool _showsThreats;
        [Tooltip("Pings on its own whenever the cooldown allows.")]
        [SerializeField] private bool _isAutoSweep;
        [Tooltip("Remembers what it found: an echo of a still contact fades down to the memory alpha, not out.")]
        [SerializeField] private bool _keepsEchoes;
        [Tooltip("Draws the ship's course ahead and the time to the station.")]
        [SerializeField] private bool _showsCourse;

        public ModuleDefinition Module => _module;
        public bool HasScope => _hasScope;
        public string DisplayName => _displayName;
        public bool IsLandmarksOnly => _isLandmarksOnly;
        public bool ShowsThreats => _showsThreats;
        public bool IsAutoSweep => _isAutoSweep;
        public bool KeepsEchoes => _keepsEchoes;
        public bool ShowsCourse => _showsCourse;

        public bool Shows(SonarContactKind kind) {
            if (kind == null)
                return false;

            if (kind.IsMovingThreat)
                return _showsThreats;

            return _isLandmarksOnly == false || kind.IsLandmark;
        }
    }
}
