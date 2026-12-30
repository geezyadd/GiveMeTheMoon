using System;
using UnityEngine;

namespace Features.BackpackModule {
    // One level of the player's backpack: what the shop calls it, what it costs and how much harder the rope pulls
    // with it.
    [Serializable]
    public struct BackpackTier {
        [SerializeField] private string _displayName;
        [SerializeField, TextArea] private string _description;
        [SerializeField, Min(0)] private long _price;
        [Tooltip("The rope's pull with this backpack, times the base pull: 1 is the base, 2 pulls twice as hard.")]
        [SerializeField, Min(0.1f)] private float _pullMultiplier;
        [SerializeField] private Sprite _icon;

        public string DisplayName => _displayName;
        public string Description => _description;
        public long Price => _price;
        public float PullMultiplier => _pullMultiplier;
        public Sprite Icon => _icon;
    }
}
