using System;
using UnityEngine;

namespace Features.MenuSkitModule {
    // A skit the television can play and how often it comes.
    [Serializable]
    public sealed class MenuSkitSlot {
        [SerializeField] private MenuSkit _prefab;
        [Tooltip("How often it is picked against the others; 0 = only by its key.")]
        [SerializeField, Min(0f)] private float _weight = 1f;

        public MenuSkit Prefab => _prefab;
        public float Weight => _weight;
    }
}
