using System;
using UnityEngine;

namespace Features.DirectorModule.Scripts.Configuration {
    // A reason to stop the pressure: while all its conditions hold, the director stays in relief and starts no threat
    // (the crew chases its stolen parcel, say). A hold without conditions never holds.
    [Serializable]
    public sealed class DirectorHold {
        [SerializeField] private string _id;
        [SerializeField] private string _displayName;
        [Tooltip("On: the director goes to relief and stays there. Off: only no new threat starts; the phase runs on.")]
        [SerializeField] private bool _isRelief = true;
        [SerializeField] private DirectorCondition[] _conditions = Array.Empty<DirectorCondition>();

        public string Id => _id;
        public string DisplayName => string.IsNullOrEmpty(_displayName) ? _id : _displayName;
        public bool IsRelief => _isRelief;
        public DirectorCondition[] Conditions => _conditions;
    }
}
